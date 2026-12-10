# JobRadar: context for Claude Code

## Goal
Learning project for the Microsoft AI-200 exam (Azure AI Cloud Developer Associate, successor of AZ-204),
built as a tool I actually use: a personal radar for job offers.

Exam domains to cover over time: containers (ACR, Container Apps, AKS, KEDA), data (Cosmos DB with vector search,
PostgreSQL + pgvector, Managed Redis, change feed), integration (Functions, Service Bus, Event Grid),
security and monitoring (Key Vault, App Configuration, OpenTelemetry, KQL). The exam expects Python, so later
services (the evaluator) are in Python; the core stays in .NET.

## Product idea (agreed)
- Job portals (JustJoinIT, No Fluff Jobs, the:protocol) send alert e-mails with coarse filters:
  .NET, mid/senior, remote or hybrid in Wrocław. These are necessary conditions, not sufficient ones.
- JobRadar decides whether an offer is worth applying to. Example: .NET, mid, remote, but the description requires
  Angular -> reject. Requirements vs nice-to-have must be told apart, so the evaluator uses an LLM, not keyword search.
- Pipeline: alert e-mail -> parser (.NET) -> hard rules (blacklist, salary floor, cross-portal dedup)
  -> LLM evaluator (Python) with verdict apply / maybe / reject + reason + quote -> notification.
- Later: application tracker (statuses Queued -> Captured -> Evaluated -> Applied -> Interview/Rejected),
  follow-up reminders, feedback on wrong verdicts used as prompt examples.

## Open decision: where full offer descriptions come from
- Alert e-mails may not contain full descriptions. First check what each portal's alert e-mail actually contains.
- Portal terms restrict automated extraction (JustJoinIT terms 11.3: no automatic extraction without written consent;
  the:protocol and No Fluff Jobs terms restrict copying / systematic downloading).
- Options to consider: evaluate from e-mail content only; semi-automatic capture (browser extension button on a page I open
  myself, posts page text to the API); ask portals for consent. Keep the source behind `IJobSource`.

Status: not decided yet. I will set up alerts on the portals and look at real e-mails first; decide after that.
Until then the fetcher uses sample data.

## Current state
- Skeleton done and working locally: Fetcher -> Api -> Evaluator (stub verdict), in-memory store, Dockerfiles
  (build context = repo root, port 8080). Details and local run in README.md.
- Not done yet: GitHub repo, Azure infra script, deployment. Discuss design before adding new parts.

## Stage 1 (agreed): container infrastructure
Goal: put the infrastructure up, not business logic. Must give hands-on practice for the completed learning paths:
- **ACR:** `az acr build` (cloud build, amd64), ACR Tasks triggered by push to GitHub, tags, pull via managed identity.
- **Container Apps:** environment, external and internal ingress, revisions and traffic split, scaling (KEDA),
  Jobs (cron), secrets, probes, logs in Log Analytics (KQL).
- **AKS:** same images as Deployment + Service + CronJob, `--attach-acr`, Container Insights. Short-lived cluster.

Services (3 deployable units, all .NET):
| Service | Role | Hosting |
| --- | --- | --- |
| `JobRadar.Api` | accepts and returns offers (in-memory store for now) | Container App, external ingress |
| `JobRadar.Fetcher` | run-once, reads offers from `IJobSource` (sample data), posts to API | Container Apps Job, cron |
| `JobRadar.Evaluator` | stub behind an interface, returns a fixed verdict; called by the API | Container App, internal ingress |

Plus a shared contracts project. The Evaluator stub is the place where the Python LLM evaluator lands later,
without changing the architecture.

Out of scope for stage 1: LLM (abstraction/stub only), databases, messaging.

## Repository and CI
- Git + GitHub (personal project, portfolio). GitHub Actions with OIDC federated credentials to Azure (no secrets).

## Conventions
- .NET 10, nullable enabled. Dev machine: MacBook Air M4 -> build images with `az acr build` (amd64), not locally.
- Keep Azure costs low: smallest SKUs, delete `rg-jobradar` after each session.
- Infra as `az` commands for now; Bicep can come later.
- I prefer concise, practical answers. Answer in Polish.
