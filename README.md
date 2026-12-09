# ARMS

**A recruitment pipeline, its funnel and GDPR retention, in C#.** Jobs, candidates and applications go in; out come the allowed stage moves, conversion per stage, time to fill, and the list of candidate records that have to be forgotten.

[![Live demo](https://img.shields.io/badge/live_demo-hebasheikh.github.io%2FARMS-0090ff?style=flat-square&logo=githubpages&logoColor=white)](https://hebasheikh.github.io/ARMS/) [![CI](https://github.com/HebaSheikh/ARMS/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/HebaSheikh/ARMS/actions/workflows/ci.yml) [![Deploy demo](https://github.com/HebaSheikh/ARMS/actions/workflows/deploy-demo.yml/badge.svg?branch=main)](https://github.com/HebaSheikh/ARMS/actions/workflows/deploy-demo.yml)
![.NET 8](https://img.shields.io/badge/.NET-8-512BD4?style=flat-square&logo=dotnet&logoColor=white) ![C#](https://img.shields.io/badge/C%23-239120?style=flat-square&logo=csharp&logoColor=white) ![License: MIT](https://img.shields.io/badge/license-MIT-0090ff?style=flat-square)

[![The overview page](docs/screenshot-overview.png)](https://hebasheikh.github.io/ARMS/)

The demo opens an Angular client with five screens: overview, pipeline, funnel, time to fill, retention. Every number on it was worked out by the ARMS C# API; GitHub Pages can only serve static files, so the page reads the responses that API returned for the sample agency, and points at a live API when you give it one. The Blazor WebAssembly version of the same five screens is still in the repo and still runs at [/ARMS/blazor/](https://hebasheikh.github.io/ARMS/blazor/).

## Both halves, in one repo

- **UI — `frontend/`**: Angular 17 client (standalone components, hash routing) with five screens: overview, pipeline, funnel, time to fill, retention. It calls the API; open the demo with `?api=http://localhost:5099` and every screen reads a running API instead of the recorded responses. On Pages the same client reads `frontend/src/assets/api/*.json`, the responses the API produced for the sample agency, so the site is a working client over real API output rather than a mock-up of one.
- **UI, second version — `src/ARMS.Demo`**: Blazor WebAssembly app with the same five screens, running the C# services in the browser. Published at `/ARMS/blazor/`.
- **API — `src/ARMS.Api`**: Minimal-API endpoints over the same services: `GET /api/agency`, `GET /api/jobs`, `GET /api/jobs/{id}`, `GET /api/candidates`, `GET /api/applications`, `POST /api/applications/{id}/move`, `GET /api/funnel`, `GET /api/time-to-fill`, `GET /api/retention/due`, `POST /api/retention/anonymise`, `GET /api/dashboard`, `GET /api/health`.
- **Data — `src/ARMS.Data`**: EF Core over SQLite by default, with a SQL Server provider and migration set alongside it (`Migrations/SqlServer`): `Job`, `Candidate`, `Application`, `Interview`, `Placement`, seeded with an invented agency.
- **Core — `src/ARMS.Core`**: `PipelineRules`, `FunnelService`, `TimeToFillService`, `RetentionService` and the models they return.
- **Tests — `tests/ARMS.Tests`**: xUnit over the pipeline rules, the funnel, time to fill and retention.

### What runs where

- **On Pages**: the Angular client at `/ARMS/` and the Blazor client at `/ARMS/blazor/`. Both are static builds. The Angular one reads recorded API responses; the Blazor one computes in the browser from the same C# services. Neither calls a server, because GitHub Pages cannot host one.
- **On your machine**: `dotnet run --project src/ARMS.Api` starts the API on `http://localhost:5099`, and `npm start` in `frontend/` serves the Angular client against it. That is the same client the demo serves, with `?api=` pointed at the API.

### Running it on SQL Server

SQLite is the default so the API runs with nothing installed. To run the same model on SQL Server, set `Database__Provider=SqlServer` and give it a connection string:

```bash
Database__Provider=SqlServer \
ConnectionStrings__Default='Server=localhost;Database=ARMS;User Id=sa;Password=***;TrustServerCertificate=True' \
dotnet run --project src/ARMS.Api
```

That path applies `src/ARMS.Data/Migrations/SqlServer` on startup (`dotnet ef database update` does the same by hand); SQLite keeps using `EnsureCreated`.

On a phone the wide tables turn into stacked cards, so nothing has to be scrolled sideways:

<img src="docs/screenshot-phone.png" alt="The pipeline page on a phone, each application as a card" width="320">

```
jobs + candidates + applications  ->  PipelineRules          ->  allowed stage moves
                                  ->  FunnelService          ->  conversion per stage
                                  ->  TimeToFillService      ->  days to first hire
                                  ->  RetentionService       ->  who has to be anonymised
```

## What it does

| Part | What it answers |
| --- | --- |
| Pipeline | Which stage an application is in, what it is allowed to move to next, and how long it has been sitting there |
| Funnel | How many applications reached each stage and what share moved on, per job or across the agency |
| Time to fill | Days from opening a job to its first hire, per job and per department, with the median next to the average |
| Retention | Which candidate records are past the retention window or never gave consent, and what anonymising them does |
| API | The same calculations behind HTTP endpoints, including the only endpoint that can change a stage |

## The rules, not just the numbers

`PipelineRules` is the single place that decides what an application may do. Applied → screening →
interview → offer → hired, with rejected and withdrawn as side exits. A move the rules do not allow
throws instead of quietly corrupting the pipeline; rejecting without a written reason is refused.
Every application also remembers the furthest stage it reached, so a rejection does not erase the
stages the candidate had already passed and the funnel stays honest.

`RetentionService` holds two numbers: a 730-day retention window counted from the last activity, and
a 30-day grace period for candidates who never gave consent. Anonymising strips the name and email
and keeps the row, so the counts do not change when a person is forgotten. Running it twice changes
nothing the second time.

`ScoringService` turns interview scores into an offer verdict: two interviews, an average of 3.5 or
better, and no single score below 2. `FeeService` applies the agency's own placement-fee bands.

## Quick start

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
git clone https://github.com/HebaSheikh/ARMS.git
cd ARMS

dotnet test                                        # 65 tests, one per rule
dotnet run --project src/ARMS.Api                  # http://localhost:5080
```

```bash
curl -s http://localhost:5080/api/dashboard
curl -s http://localhost:5080/api/funnel
curl -s http://localhost:5080/api/time-to-fill
curl -s http://localhost:5080/api/retention/due

# the only way a stage changes; it answers 400 with the allowed next steps when the move is refused
curl -s -X POST http://localhost:5080/api/applications/A-04/move \
  -H 'content-type: application/json' \
  -d '{"stage":"Offer"}'
```

## Size and speed

The demo is a Blazor WebAssembly app, so the browser downloads the .NET runtime before the first
page paints. It builds with `InvariantGlobalization` (every format call is invariant), which drops
the ICU data a default build ships. While the download runs, the page shows the app mark and a
progress bar instead of a blank screen.

## Layout

```
src/ARMS.Core                  the rules: entities, pipeline, funnel, time to fill, retention, scoring, fees, sample agency
src/ARMS.Data                  EF Core context and seeding (SQLite)
src/ARMS.Api                   minimal ASP.NET Core API over the same engine
src/ARMS.Demo                  Blazor WebAssembly demo (the live link above)
tests/ARMS.Tests               xUnit tests, one per rule
```

`ARMS.Core` has no dependencies at all: no database, no framework, no clock. That is what makes each
rule cheap to test, and it lets the same code run in the API and in the browser.

The API stores its data in SQLite so it runs with nothing installed. The model is provider-agnostic:
change `UseSqlite` to `UseSqlServer` in `Program.cs` and add the provider package, and nothing else
changes.

## Data in this repository is fictional

Nile Talent Partners is an invented agency. Every candidate, email address, job, salary, date and
figure in `SampleAgency` and in the demo is made up for this project, and the snapshot date is
fixed at 8 December 2026 so the numbers never drift. Nothing here comes from a real employer,
client or person. The fee bands are the agency's own policy rather than an industry standard, the
retention window is this project's choice rather than legal advice, and none of this is a
recruitment service. This repository is a personal portfolio project, not a product.

## Tests

```bash
dotnet test
```

The suite covers the pipeline rules (allowed moves, refusals, rejection reasons, terminal stages),
the funnel (reached counts, conversion, weakest step, stalled applications), time to fill (per job,
average, median, by department), retention (both rules, the anonymise step, idempotence), scoring
and fee bands, plus consistency checks on the sample data: every placement belongs to a hired
application, every rejection carries a reason, and the funnel never goes up.

## Next steps

- Interview scheduling with calendar conflicts, which needs a real clock rather than the fixed
  snapshot date.
- A per-candidate audit trail of stage changes, so the history is queryable rather than derived.
- Auth on the API: every endpoint is open today because this is a demo.
