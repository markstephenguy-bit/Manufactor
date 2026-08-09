# ManuFactor — Claude Code Instructions (code repo)

This is the **implementation repo**. The architecture substrate lives in the
sibling repo `E:\projects\ManuFactor-arch` — it is the why-store and the live
architecture database; this repo is where code gets built against it.

## Read first, every session, in this order

1. `E:\projects\ManuFactor-arch\.claude\COLLABORATION-RULES.md` — all 31 rules,
   in full, not skimmed. Apply proactively from message one (rule 24).
2. `DEV-PLAN.md` (this repo, root) — the milestone outline (M0-M8, LTV Forms
   first) and the standing architecture-as-we-go protocol. This is what to do next.
3. `ManuFactor-arch\ManuFactor-Architecture-Workbook.xlsx` — the live
   architecture database: Ports, Wrappers, Technologies, Decisions (ADRs),
   Data Gathering, Solution Structure tabs especially.
4. Tail of `ManuFactor-arch\supplementals\addendum.jsonl` — most recent history.

## Hard boundaries

- **Never create or remove VS projects/solutions** (rule 30) — Mark creates them
  in Visual Studio; sessions work inside them. If a milestone needs a new
  project, stop and ask.
- **State discretionary choices before executing** (rule 29) — package picks,
  templates, naming conventions, anything with more than one reasonable option.
- **Every external touch goes through a ManuFactor-owned Wrapper** (rule 22,
  permanent). Wrappers organize by technology class, one per class, configured
  per system — never per Component or per Port.
- **Components reference Contracts only** — never Adapters. The fitness tests
  (`dotnet test` → ManuFactor.ArchitectureTests) enforce this and the other
  boundaries; they stay green at every step. A red fitness test is an
  architecture change: log it in the substrate, don't silence it.
- **No technology is ever "rejected"** (rule 25) — only not-currently-in-use.

## Standing principle — powerful but compact

Adopt, don't build: actively seek NuGet packages, libraries, and services that
already do the job (rules 19/26); the wrapper layer keeps adoption safe and the
system compact. Use the **full MudBlazor suite** for UI — navigation, tables,
dialogs, forms — never hand-roll what it ships.

## Environments

- **Dev = this workstation**: backing services in Docker Desktop
  (`docker/docker-compose.yml`, copy `.env.example` → `.env`), deployables from
  VS/Kestrel.
- **Publish = EC2 server, no Docker Desktop**: WebApp under IIS, workers as
  Windows Services. Container runtime there is settled at publish time — never
  assume Docker Desktop in anything production-facing.

## Solution shape (settled, session 025)

7 active projects: WebApp (MudBlazor Blazor Server), CronEtl + CronJobs
(Windows-Service workers), Contracts (driver-free; Commands/Queries + Port
markers + IComponentModule), Adapters (wrappers by technology class + Port
handlers), Components (single project, namespace-per-Component, 13 active),
ArchitectureTests (NetArchTest fitness suite). AppHost/ServiceDefaults are
dormant Aspire projects — unused, leave them alone. FreeMediator (was MediatR
until session 026, rev 125 — MediatR's licensing went commercial) is the in-process
dispatch seam; there is no API Host and no HTTP boundary between deployables.

## Working discipline

Every new fact, decision, or correction discovered while building gets written
to the substrate **immediately** (addendum append + matching workbook tab —
rule 7: never batch, the session can end anytime). Escalate only genuine
business/domain facts to Mark; resolve Kernel-level questions directly and log
them. Commit only when Mark asks. Keep chat replies terse (rule 3).
