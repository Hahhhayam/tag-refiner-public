from enum import Enum
import os

from pydantic import BaseModel
os.environ["TORCHDYNAMO_DISABLE"] = "1"

import outlines
from transformers import AutoModelForCausalLM, AutoTokenizer

SENIORITY_PATTERN = r"(Junior|Middle|Senior|Expert):(0\.\d{2}|1\.00)"

class Seniority(str, Enum):
    junior = "Junior"
    middle = "Middle"
    senior = "Senior"
    expert = "Expert"
    
class Result(BaseModel):
    seniority: Seniority
    confidence: float
    

def init_model(model_id: str) -> tuple[outlines.Transformers | outlines.TransformersMultiModal, AutoTokenizer]:
    tokenizer = AutoTokenizer.from_pretrained(model_id)
    hf_model = AutoModelForCausalLM.from_pretrained(
        model_id,
        device_map="auto",
        offload_folder="offload",
    )

    # Some models (e.g. gemma-3) ship a tokenizer whose vocabulary is larger than
    # the model's embedding/lm_head size. outlines builds its token-acceptance
    # bitmask from len(tokenizer), so a smaller logits tensor makes it write past
    # the buffer ("Invalid buffer size: got N elements, expected N+1 elements").
    # Growing the embeddings to match the tokenizer keeps both sides consistent.
    if len(tokenizer) > hf_model.config.vocab_size:
        hf_model.resize_token_embeddings(len(tokenizer))

    return outlines.from_transformers(hf_model, tokenizer), tokenizer


def generate(model: outlines.Transformers | outlines.TransformersMultiModal,
        tokenizer: AutoTokenizer, prompt: str) -> Result:
    messages = [{"role": "user", "content": prompt}]
    formatted = tokenizer.apply_chat_template(messages, tokenize=False, add_generation_prompt=True)
    raw = model(formatted, Result)
    return Result.model_validate_json(raw)
