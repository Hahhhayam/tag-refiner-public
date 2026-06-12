import json
import logging
import os
import threading

import pika
import requests
from flask import Flask, jsonify, request
from model import init_model, generate
from directive import classifyDirective

log = logging.getLogger(__name__)

MODEL_ID = "google/gemma-3-1b-it"

# init_model() blocks (downloads/loads weights onto the GPU) and runs at import
# time, before the Flask app even exists — so nothing can be listening on PORT
# until it returns. _model_ready is still tracked explicitly (rather than just
# trusting that ordering) so /health stays correct even if model loading is
# ever moved to a background thread.
_model_ready = False
log.info("Loading LLM model '%s'…", MODEL_ID)
model, tokenizer = init_model(MODEL_ID)
_model_ready = True
log.info("Model '%s' loaded — LLM service ready", MODEL_ID)

app = Flask(__name__)

# ---------------------------------------------------------------------------
# RabbitMQ configuration (override via environment variables)
# ---------------------------------------------------------------------------
RABBITMQ_HOST = os.environ.get("RABBITMQ_HOST", "localhost")
RABBITMQ_PORT = int(os.environ.get("RABBITMQ_PORT", 5672))
RABBITMQ_USER = os.environ.get("RABBITMQ_USER", "guest")
RABBITMQ_PASS = os.environ.get("RABBITMQ_PASS", "guest")
RABBITMQ_VHOST = os.environ.get("RABBITMQ_VHOST", "/")
LLM_QUEUE = os.environ.get("LLM_QUEUE", "llm.requests")

# Map model output names to the Level enum values expected by TagRefiner
_SENIORITY_MAP = {
    "Junior": "Junior",
    "Middle": "Middle",
    "Senior": "Senior",
    "Expert": "Expert",
}


# ---------------------------------------------------------------------------
# Core classification logic
# ---------------------------------------------------------------------------
def _classify(skill: str, context: list[str]) -> tuple[str, float]:
    msg = classifyDirective(skill, context)
    result = generate(model, tokenizer, msg)
    return _SENIORITY_MAP[result.seniority.name.capitalize()], result.confidence


# ---------------------------------------------------------------------------
# RabbitMQ consumer (runs in a background thread)
# Message schema:
#   {
#     "llmAnalysisId":      "<guid>",
#     "analysisId":         "<guid>",
#     "skillName":          "Python",
#     "context":            ["sentence 1", "sentence 2"],
#     "callbackUrl":        "http://tagrefiner/api/internal/analyses/<id>/llm/<id>/complete",
#     "failureCallbackUrl": "http://tagrefiner/api/internal/analyses/<id>/llm/<id>/fail"
#   }
# ---------------------------------------------------------------------------
def _report_llm_failure(msg: dict, exc: Exception) -> None:
    """Best-effort notification to the backend that LLM classification failed, so the
    analysis can be marked Failed instead of hanging in Processing forever."""
    failure_callback_url = msg.get("failureCallbackUrl")
    llm_analysis_id = msg.get("llmAnalysisId")
    if not failure_callback_url or not llm_analysis_id:
        return

    try:
        payload = {"reason": str(exc)}
        resp = requests.post(failure_callback_url, json=payload, timeout=30)
        resp.raise_for_status()
    except Exception:
        log.exception("Failed to report LLM failure for llmAnalysisId=%s", llm_analysis_id)


def _on_llm_message(ch, method, properties, body):
    msg: dict = {}
    try:
        msg = json.loads(body)
        llm_analysis_id: str = msg["llmAnalysisId"]
        callback_url: str = msg["callbackUrl"]
        skill_name: str = msg["skillName"]
        context: list[str] = msg["context"]

        log.info("Classifying skill '%s' for llmAnalysisId=%s", skill_name, llm_analysis_id)
        level, confidence = _classify(skill_name, context)

        payload = {"predictedLevel": level, "confidence": confidence}
        resp = requests.post(callback_url, json=payload, timeout=30)
        resp.raise_for_status()

        ch.basic_ack(delivery_tag=method.delivery_tag)
        log.info("LLM complete for llmAnalysisId=%s → %s (%.2f)", llm_analysis_id, level, confidence)
    except Exception as exc:
        log.exception("Failed to process LLM message: %s", exc)
        if isinstance(msg, dict):
            _report_llm_failure(msg, exc)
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
            channel.queue_declare(queue=LLM_QUEUE, durable=True)
            channel.basic_qos(prefetch_count=1)
            channel.basic_consume(queue=LLM_QUEUE, on_message_callback=_on_llm_message)
            log.info("LLM consumer started on queue '%s'", LLM_QUEUE)
            retry_delay = 5  # reset on successful connect
            channel.start_consuming()
        except Exception as exc:
            log.error("RabbitMQ connection lost: %s — retrying in %ds", exc, retry_delay)
            time.sleep(retry_delay)
            retry_delay = min(retry_delay * 2, max_delay)


# ---------------------------------------------------------------------------
# Legacy HTTP endpoint (kept for local testing / backward compat)
# POST /classify  { "skill": "...", "context": [...] }
# ---------------------------------------------------------------------------
@app.post("/classify")
def classify():
    body = request.get_json(force=True)
    skill: str = body["skill"]
    context: list[str] = body["context"]

    seniority, confidence = _classify(skill, context)
    return jsonify({"seniority": seniority, "confidence": confidence})


@app.route("/health", methods=["GET"])
def health():
    # Used by Docker Compose's `service_healthy` condition to gate dependent
    # services — only report 200 once the model is loaded onto the GPU *and*
    # Flask is serving requests. Until then, callers should keep waiting.
    if not _model_ready:
        return jsonify({"status": "loading", "model": MODEL_ID}), 503

    return jsonify({"status": "ok", "model": MODEL_ID}), 200


# ---------------------------------------------------------------------------
# Entry point
# ---------------------------------------------------------------------------
if __name__ == "__main__":
    port = int(os.environ.get("PORT", 5001))

    mq_thread = threading.Thread(target=_start_mq_consumer, daemon=True)
    mq_thread.start()

    log.info("Starting SkillLeveler API on port %d", port)
    app.run(host="0.0.0.0", port=port)
