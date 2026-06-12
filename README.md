# TagRefiner

Automated IT candidate profiling system. Extracts skills from a resume using NER (SkillNER), then classifies each skill's level (Junior/Middle/Senior/Expert) using a local LLM (Gemma 3 1B). Results are surfaced as editable tags on the candidate's profile.

**Stack:** .NET 10 / ASP.NET Core · Angular · Python / Flask · RabbitMQ · SQL Server · Docker

---

## Prerequisites

- Docker + Docker Compose
- NVIDIA GPU with drivers installed (required for the LLM service)
- A Hugging Face account with access to [google/gemma-3-1b-it](https://huggingface.co/google/gemma-3-1b-it)

---

## Quick start (single machine)

**1. Create `.env` in the project root:**

```env
SA_PASSWORD=YourStrong!Passw0rd
JWT_SECRET=your-256-bit-secret-here
RABBITMQ_USER=tagrefiner
RABBITMQ_PASS=tagrefiner
HF_TOKEN=hf_...
```

**2. Start all services:**

```bash
docker compose up -d --build
```

This brings up six containers: `sqlserver`, `rabbitmq`, `backend`, `ner`, `llm`, and `ui`.

> The LLM service downloads the model on first run and loads it onto the GPU before it reports healthy. The first startup can take several minutes. `backend` waits for `llm` to be healthy before starting.

**3. Open the app:**

| Service | URL |
|---|---|
| UI | http://localhost |
| Backend API | http://localhost:5000 |
| RabbitMQ management | http://localhost:15672 |

---

## Running the LLM service on a separate machine

If you want to run the GPU-heavy LLM service on a different machine (e.g. a remote VM with a GPU), use the dedicated `docker-compose.llm.yml`.

**On the GPU machine:**

**1. Create `.env` in the project root:**

```env
RABBITMQ_HOST=<ip-of-main-machine>
RABBITMQ_USER=tagrefiner
RABBITMQ_PASS=tagrefiner
HF_TOKEN=hf_...
```

**2. Start only the LLM service:**

```bash
docker compose -f docker-compose.llm.yml up -d --build
```

The LLM service connects to RabbitMQ on the main machine over the network and processes `llm.requests` queue messages from there. No changes to the main machine's compose file are needed — just make sure port `5672` on the main machine is reachable from the GPU machine.

---

## Project structure

```
src/
  TagRefiner/        .NET solution (Api, Application, Domain, Infrastructure)
  skillRecognizer/   NER service (Python / Flask / SkillNER)
  skillLeveler/      LLM service (Python / Flask / Gemma 3 1B / Outlines)
  ui/                Angular SPA
docker-compose.yml          All services, single machine
docker-compose.llm.yml      LLM service only, for GPU offload to separate machine
```
