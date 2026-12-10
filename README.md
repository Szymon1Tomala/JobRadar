# JobRadar

Personal job-offer radar and learning project for AI-200 (Azure AI Cloud Developer Associate).

Job portals send alert e-mails with coarse filters (.NET, mid/senior, remote or hybrid in Wrocław).
JobRadar collects those offers, decides which ones are really worth applying to, and tracks applications.

## Services

```
Fetcher ──POST /offers──▶ Api ──POST /evaluate──▶ Evaluator
                           │
                     GET /offers
```

| Project | What it is | Azure (stage 1) |
| --- | --- | --- |
| `JobRadar.Api` | Minimal API: `GET /health`, `GET /offers`, `POST /offers` (in-memory, dedup by source + id, calls Evaluator) | Container App, external ingress |
| `JobRadar.Evaluator` | Minimal API: `GET /health`, `POST /evaluate`. Stub verdict now, Python + LLM later | Container App, internal ingress |
| `JobRadar.Fetcher` | Run-once console app: reads offers from `IJobSource`, posts them to the API | Container Apps Job, cron |
| `JobRadar.Contracts` | Shared `JobOffer`, `Evaluation`, `Verdict` | - |

Source today: `SampleJobSource` (`src/JobRadar.Fetcher/samples/offers.json`).

### Configuration

| Service | Setting | Local default |
| --- | --- | --- |
| Api | `Evaluator__BaseUrl` | `http://localhost:5172` (appsettings.Development.json) |
| Fetcher | `API_BASE_URL` | `http://localhost:5050` |
| Api, Evaluator | `APP_VERSION` (shown in `/health`) | `dev` |

### Run locally

Three terminals:

```bash
dotnet run --project src/JobRadar.Evaluator     # http://localhost:5172
dotnet run --project src/JobRadar.Api           # http://localhost:5050
dotnet run --project src/JobRadar.Fetcher       # posts sample offers, exits
```

```bash
curl localhost:5050/offers
```

Containers listen on port 8080. Images are built with `az acr build` (amd64), build context is the repo root:

```bash
az acr build -r <acr> -t jobradar-api:v1 -f src/JobRadar.Api/Dockerfile .
```

## Stage 1 checklist: container infrastructure

- [ ] Repo on GitHub
- [ ] Infra script: resource group, ACR, managed identity with AcrPull, Log Analytics, Container Apps environment
- [ ] Deploy Api (external ingress), Evaluator (internal ingress), Fetcher (scheduled job); run the job, see offers with verdicts
- [ ] Find the job's console output in Log Analytics (KQL)
- [ ] Revisions: multiple-revision mode, deploy `v2`, split traffic 80/20, check `/health` versions
- [ ] Probes: liveness/readiness on `/health`
- [ ] Scaling: HTTP scale rule, scale to zero
- [ ] ACR Task: rebuild images on push to GitHub
- [ ] Break things on purpose: wrong image tag, wrong target port, AcrPull removed
- [ ] AKS: Deployments + Services, CronJob for the fetcher, `--attach-acr`. Delete the cluster right after.

Clean up after each session: `az group delete -n rg-jobradar --yes --no-wait`.
