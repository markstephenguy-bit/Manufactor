# ManuFactor Dev Plan — LTV Forms first

Execution outline for Claude Code sessions working in this repo. The architecture
substrate lives in `E:\projects\ManuFactor-arch` — this file tells a session what
to build next; the substrate tells it why and what's already settled.

**Read before any milestone work, in order:**
1. `ManuFactor-arch/.claude/COLLABORATION-RULES.md` — all 30 rules, in full.
2. `ManuFactor-arch/ManuFactor-Architecture-Workbook.xlsx` — the live architecture
   database (Ports, Wrappers, Technologies, Decisions, Data Gathering, Solution
   Structure tabs especially).
3. `ManuFactor-arch/drawings/build_order.json` + tail of
   `ManuFactor-arch/supplementals/addendum.jsonl` — current phase state and
   most recent history.

---

## Environments — dev vs. publish, stated plainly

- **Development happens on this workstation** (Mark's dev box): backing services
  run in **Docker Desktop**, the three ManuFactor deployables run from VS/Kestrel.
  Everything in this plan's milestones executes here.
- **Final publish is a server (EC2, domain-joined) that does NOT run Docker
  Desktop.** WebApp under IIS, workers as Windows Services. How the backing
  containers run there (Docker Engine, or another arrangement) is settled at
  publish time — nothing in dev may quietly assume Docker Desktop exists in
  production. The compose file is written to be runtime-agnostic.

## Standing principle — powerful but compact: adopt, don't build

Actively **seek out NuGet packages, libraries, and services while developing** —
tools that are already completed exist so we don't make them ourselves (rules
19/26). The wrapper structure is what makes this safe: adopt aggressively,
touch everything through a ManuFactor-owned wrapper, and the system stays
compact no matter how powerful the tool underneath is.

Concretely: use the **full MudBlazor suite** — navigation, layout, tables,
dialogs, forms, snackbars, the works — never hand-roll a UI mechanism MudBlazor
already ships. The same instinct applies at every layer: before writing any
mechanism, check whether an adopted tool (or one NuGet search away) already
does it. Big tool for a small job is fine.

## Standing protocol — architecture-as-we-go

This plan **will change**; that is designed in, not a failure. Every milestone
follows the same loop:

1. **Before building:** check the workbook/addendum for what's already settled.
   Never re-derive or re-ask what the substrate answers (Groundhog Day check).
2. **When a new fact is discovered** (a real system behaves unexpectedly, a
   payload shape becomes clear, a new need appears): append it to
   `supplementals/addendum.jsonl` and the matching workbook tab **immediately**,
   then continue. New category of fact → new workbook tab.
3. **When a decision is needed:**
   - Kernel-resolvable (derivable from settled facts) → resolve directly, log it.
   - Real business/domain fact → escalate to Mark, precisely, not as an open menu.
   - New technology need → toolbox test (rule 26): find the existing tool first;
     nothing is ever "rejected," only not-currently-in-use.
4. **Every external touch goes through a Wrapper** (rule 22) — if a new technology
   class appears, add one wrapper for the class, configure per system.
5. **Fitness tests stay green at every step.** `dotnet test` before considering
   any step done. A boundary change that breaks them is an architecture change —
   log it as one (addendum + workbook), don't silence the test.
6. **New VS projects are Mark's to create** (rule 30). If a milestone genuinely
   needs a new project, stop and ask — never `dotnet new`.
7. **State discretionary choices before executing them** (rule 29) — templates,
   packages, naming conventions, anything with more than one reasonable option.

### How the stub accommodates change

- New Port → folder + marker interface in `Contracts/`, handler folder in
  `Adapters/Handlers/`, wrapper only if a new technology class arrived.
- New Component → namespace folder in `Components/` + an `IComponentModule` —
  nav appears without touching any shared file.
- New backing service → uncomment/add in `docker/docker-compose.yml`.
- Payload shapes: markers become real Command/Query records the moment their
  phase needs them — shapes are deliberately *not* pre-invented (rule 5).

---

## Milestones

### M0 — Dev environment bring-up
- [ ] `docker/.env` from `.env.example`, real password.
- [ ] `docker compose up -d postgres`; verify healthcheck passes.
- [ ] `CREATE EXTENSION ltree;` on the `manufactor` database (needed by Catalog,
      ADR rev 72). Add `docker/initdb/` init script so a fresh volume gets it
      automatically.
- [ ] Connection strings via user-secrets (WebApp + both workers), never in
      appsettings committed to git.
- [ ] **DECISION to settle first (state it, per rule 29): database layout.**
      Proposed: one database `manufactor`, one Postgres schema per Component
      (`ltvforms`, …) plus shared schemas for Shared-Service-owned tables
      (`storage`, `catalog`). Settle before the first migration exists.
- [ ] **DECISION: where EF Core migrations live** (chosen stack is Npgsql + EF
      Core per the Wrappers tab). Proposed: DbContext + migrations inside
      `Adapters` (the wrapper owns the driver); Components never see EF.
- [ ] Housekeeping: `governance.json` still says `implementationGate: locked`
      while Phase 0.1 is done at Mark's direction — Mark to say the unlock
      phrase (or direct the edit) so the record matches reality. Gate flips are
      never the session's own call (seed rule).

### M1 — Identity at the boundary (build_order 0.2)
- [ ] `Microsoft.AspNetCore.Authentication.Negotiate` in WebApp — Windows Auth
      works on Kestrel on a domain-joined dev box; IIS comes at EC2 publish time.
- [ ] Guest Profile fallback (ADR-003): unauthenticated → Guest identity with
      effectively empty grant set, not a block page.
- [ ] Done-when: authenticated request carries the correct identity;
      unauthenticated request loads Guest.

### M2 — Dispatch pipeline behaviors (build_order 0.3)
- [ ] MediatR `IPipelineBehavior`s: validation (FluentValidation via
      ValidationWrapper) and logging — the cross-cutting seam rev 49 adopted
      the pattern for.
- [ ] Done-when: a Command with a failing validator short-circuits with a clean
      error; every dispatch logs.

### M3 — Data + Storage go real (build_order 0.4)
- [ ] NpgsqlWrapper becomes real: EF Core DbContext (or NpgsqlDataSource)
      inside it, per M0's decisions.
- [ ] `storage.documents` table (bytea + filename + content-type + timestamps);
      `StoreDocumentHandler`/`GetDocumentHandler` get real bodies.
- [ ] Data root: minimal proof table + Command/Query pair (real shapes replace
      the `IDataPort` marker).
- [ ] Done-when: both roots callable end-to-end in-process via MediatR, identity
      flowing from M1.

### M4 — End-to-end proof (build_order 0.5)
- [ ] One WebApp page: authenticated user stores a document, retrieves it,
      round-trip result rendered. Zero Component-specific code.
- [ ] Done-when: round-trip succeeds → Phase A can begin.

### M5 — LTV domain core + collection log (Phase A begins)
- [ ] Coarse domain in `Components/LtvForms/Domain` — LTV sheet reference +
      collection-log entry. Coarse and slice-level (rule 5); no deep lifecycle
      modeling.
- [ ] **Thing Status Catalog ADR is still Proposed** — LTV is its first real
      consumer (declared per-Component status subset). Accepting it (or not) is
      Mark's call when this milestone starts. Related unknown: LTV's real
      status-name subset.
- [ ] `ltvforms` schema + first real migration; LogCollection command +
      queries through the Data port.
- [ ] Done-when: a collection can be logged and listed from the LTV UI page.

### M6 — Compose, store, print an LTV sheet
- [ ] QuestPDF into DocumentComposeWrapper (package installs now — its phase
      arrived). Initial LTV sheet layout hardcoded as v0 — the 3-tier
      template merge/override design is **deliberately deferred** (Data
      Gathering #24); do not design it prematurely.
- [ ] Compose → store (M3's real Storage) → review → download/print from
      browser. Creation, storage, editing, printing are four distinct concerns
      (rev 46) — no create-and-print shortcut.
- [ ] Template-as-data vs Catalog.Forms tension (#27) stays open — v0 templates
      live as code; log whatever this milestone teaches about the tension.
- [ ] Done-when: Phase A's own done-when — a user can print an LTV sheet and
      log its collection.

### M7 — Permissions + notification
- [ ] Identity.Permissions via DirectoryServicesWrapper. **Blocked-input: real
      AD group name for Site Safety Manager (Data Gathering #4) — Mark supplies.**
      Until then: config-based grant mapping as a stated stopgap.
- [ ] `docker compose up -d ntfy` (uncomment service) — Notification port goes
      real: SSM approval-pending notification (mechanism already confirmed,
      #28 closed). Result semantic is "queued," not "delivered" (rev 49).
- [ ] Done-when: an approval-pending event reaches the SSM channel; module
      pages gated by grant.

### M8 — Pattern proof + retrospective
- [ ] Phase A's exit test: is the Platform + Shared Services + Component
      pattern actually reusable for Component #2? Honest write-up to the
      addendum, workbook statuses updated.
- [ ] Next slice decision (Mark): Phase B Shift Report (tests whether Data
      generalizes — "watch closely" condition) is the build_order default.

---

## Docker service activation schedule

| Service | Milestone | Why then |
|---|---|---|
| postgres | M0 | Data, Storage, Catalog, later Hangfire storage |
| ntfy | M7 | Notification port's first real consumer (LTV/SSM) |
| clickhouse, timescaledb, superset | Phase B+ | Analytics — not in LTV's path |
| moodle | Phase D | Training |
| tika, ollama | Phase A1 | OCR/Intelligence — correctly blocked today |

Everything stays commented in `docker-compose.yml` until its milestone.

## Known unknowns feeding discovery (LTV-relevant, from Data Gathering tab)

- #4 — AD group name, Site Safety Manager (blocks M7's real grant mapping)
- #19 — "editing" a stored document: regenerate vs direct manipulation
- #24 — LTV 3-tier template merge (deliberately deferred — resist designing it)
- #27 — Documents.Compose vs Catalog.Forms template-as-data tension
- LTV status-name subset (Thing Status Catalog's first consumer, M5)

New unknowns discovered while executing get added to the workbook's Data
Gathering tab — that tab is this list's live version; this section is a
snapshot for orientation.
