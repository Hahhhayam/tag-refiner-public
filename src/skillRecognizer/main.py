import json
import logging
import os
import threading

import pika
import requests
import spacy
from flask import Flask, jsonify, request
from spacy.matcher import PhraseMatcher
from skillNer.general_params import SKILL_DB
from skillNer.skill_extractor_class import SkillExtractor

logging.basicConfig(level=logging.INFO, format="%(asctime)s %(levelname)s %(message)s")
log = logging.getLogger(__name__)

log.info("Loading spaCy model…")
nlp = spacy.load("en_core_web_lg")

log.info("Initialising SkillExtractor…")
skill_extractor = SkillExtractor(nlp, SKILL_DB, PhraseMatcher)

app = Flask(__name__)

# ---------------------------------------------------------------------------
# RabbitMQ configuration (override via environment variables)
# ---------------------------------------------------------------------------
RABBITMQ_HOST = os.environ.get("RABBITMQ_HOST", "localhost")
RABBITMQ_PORT = int(os.environ.get("RABBITMQ_PORT", 5672))
RABBITMQ_USER = os.environ.get("RABBITMQ_USER", "guest")
RABBITMQ_PASS = os.environ.get("RABBITMQ_PASS", "guest")
RABBITMQ_VHOST = os.environ.get("RABBITMQ_VHOST", "/")
NER_QUEUE = os.environ.get("NER_QUEUE", "ner.requests")


# ---------------------------------------------------------------------------
# Core analysis logic (shared by both HTTP and MQ paths)
# ---------------------------------------------------------------------------
def _analyze_resume(resume_text: str) -> list[dict]:
    if not resume_text.strip():
        return []

    doc = nlp(resume_text)
    annotations = skill_extractor.annotate(resume_text)

    results: list[dict] = []
    seen: set[tuple[str, int]] = set()

    for bucket in ("full_matches", "ngram_scored"):
        for match in annotations.get("results", {}).get(bucket, []):
            skill_id = match.get("skill_id", "")
            skill_entry = SKILL_DB.get(skill_id)
            if skill_entry is None:
                continue

            skill_name: str = skill_entry.get("skill_name", skill_id)
            token_indices: list[int] = match.get("doc_node_id", [])
            if not token_indices:
                continue

            first_token_idx = token_indices[0]
            if first_token_idx >= len(doc):
                continue

            char_pos: int = doc[first_token_idx].idx
            key = (skill_name, char_pos)
            if key in seen:
                continue
            seen.add(key)

            results.append({"skillName": skill_name, "firstLetterPosition": char_pos})

    return results


# ---------------------------------------------------------------------------
# RabbitMQ consumer (runs in a background thread)
# Message schema:
#   {
#     "nerAnalysisId":      "<guid>",
#     "analysisId":         "<guid>",
#     "resumeText":         "<plain text>",
#     "callbackUrl":        "http://tagrefiner/api/internal/analyses/<id>/ner/complete",
#     "failureCallbackUrl": "http://tagrefiner/api/internal/analyses/<id>/ner/fail"
#   }
# ---------------------------------------------------------------------------
def _report_ner_failure(msg: dict, exc: Exception) -> None:
    """Best-effort notification to the backend that NER processing failed, so the
    analysis can be marked Failed instead of hanging in Processing forever."""
    failure_callback_url = msg.get("failureCallbackUrl")
    ner_analysis_id = msg.get("nerAnalysisId")
    if not failure_callback_url or not ner_analysis_id:
        return

    try:
        payload = {"nerAnalysisId": ner_analysis_id, "reason": str(exc)}
        resp = requests.post(failure_callback_url, json=payload, timeout=30)
        resp.raise_for_status()
    except Exception:
        log.exception("Failed to report NER failure for nerAnalysisId=%s", ner_analysis_id)


def _on_ner_message(ch, method, properties, body):
    msg: dict = {}
    try:
        msg = json.loads(body)
        ner_analysis_id: str = msg["nerAnalysisId"]
        callback_url: str = msg["callbackUrl"]
        resume_text: str = msg["resumeText"]

        log.info("Processing NER for nerAnalysisId=%s", ner_analysis_id)
        skills = _analyze_resume(resume_text)

        payload = {"nerAnalysisId": ner_analysis_id, "skills": skills}
        resp = requests.post(callback_url, json=payload, timeout=30)
        resp.raise_for_status()

        ch.basic_ack(delivery_tag=method.delivery_tag)
        log.info("NER complete for nerAnalysisId=%s (%d skills)", ner_analysis_id, len(skills))
    except Exception as exc:
        log.exception("Failed to process NER message: %s", exc)
        if isinstance(msg, dict):
            _report_ner_failure(msg, exc)
        # Nack without requeue to avoid poison-message loops; add DLQ in production.
        ch.basic_nack(delivery_tag=method.delivery_tag, requeue=False)


def _start_mq_consumer():
    import time

    credentials = pika.PlainCredentials(RABBITMQ_USER, RABBITMQ_PASS)
    params = pika.ConnectionParameters(
        host=RABBITMQ_HOST,
        port=RABBITMQ_PORT,
        virtual_host=RABBITMQ_VHOST,
        credentials=credentials,
    )

    retry_delay = 5
    max_delay = 60
    while True:
        try:
            connection = pika.BlockingConnection(params)
            channel = connection.channel()
            channel.queue_declare(queue=NER_QUEUE, durable=True)
            channel.basic_qos(prefetch_count=1)
            channel.basic_consume(queue=NER_QUEUE, on_message_callback=_on_ner_message)
            log.info("NER consumer started on queue '%s'", NER_QUEUE)
            retry_delay = 5  # reset on successful connect
            channel.start_consuming()
        except Exception as exc:
            log.error("RabbitMQ connection lost: %s — retrying in %ds", exc, retry_delay)
            time.sleep(retry_delay)
            retry_delay = min(retry_delay * 2, max_delay)


# ---------------------------------------------------------------------------
# Legacy HTTP endpoint (kept for local testing / backward compat)
# POST /analyze  { "resumeText": "..." }
# ---------------------------------------------------------------------------
@app.route("/analyze", methods=["POST"])
def analyze():
    body = request.get_json(silent=True)
    if not body or "resumeText" not in body:
        return jsonify({"error": "Request body must contain 'resumeText'."}), 400

    return jsonify(_analyze_resume(body["resumeText"]))


@app.route("/health", methods=["GET"])
def health():
    return jsonify({"status": "ok"}), 200


# ---------------------------------------------------------------------------
# Entry point
# ---------------------------------------------------------------------------
if __name__ == "__main__":
    port = int(os.environ.get("PORT", 5000))

    # Start RabbitMQ consumer in a daemon thread so Flask can still serve HTTP.
    mq_thread = threading.Thread(target=_start_mq_consumer, daemon=True)
    mq_thread.start()

    log.info("Starting SkillRecognizer API on port %d", port)
    app.run(host="0.0.0.0", port=port)
