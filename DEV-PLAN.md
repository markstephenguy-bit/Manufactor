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
- [x] `Microsoft.AspNetCore.Authentication.Negotiate` in WebApp — Windows Auth
      works on Kestrel on a domain-joined dev box; IIS comes at EC2 publish time.
      Done: `GuestFallbackMiddleware` (WebApp/Identity/) explicitly authenticates
      against the Negotiate scheme and substitutes Guest when it can't resolve
      an identity.
- [x] Guest Profile fallback (ADR-003): unauthenticated → Guest identity, real
      starting capabilities (LtvForms + Afal, rev 122 — not empty, see M7),
      not a block page. **Anonymous access is allowed outright, nowhere in the
      app forces a login challenge** (Mark direct, session 026) — this is
      simpler than the framework's own documented "require auth everywhere,
      re-execute as anonymous on failure" pattern, and deliberately so.
      Consequence, confirmed acceptable: nothing currently forces the browser
      to attempt Windows Auth, so no request resolves a real identity
      automatically today — that path (an explicit sign-in trigger, matching
      the "validate via Windows login to switch" trust model) is separate,
      later work, not part of M1.
- [ ] **Trust model (Mark direct, session 026):** Windows Auth's answer is
      trusted outright, every visit — no re-verification per request. Once
      trusted, the Windows username is the lookup key for the Profile row
      created at M3 (that row *is* their identity in the app). No in-app
      "switch user" feature exists or is needed — the only way to load a
      different profile is logging into Windows as that person. Safe because
      the Profile holds no secrets, just role/basic info.
- [x] Done-when: unauthenticated request loads Guest, with real (if limited)
      capabilities, never a block page — verified in-browser and via a real
      Windows-credentialed request. Nav currently shows all 13 Components for
      Guest since per-Component grant-gating doesn't exist yet — expected at
      this stage, enforced starting M7, not a defect.

### M2 — Dispatch pipeline behaviors (build_order 0.3) — DONE (rev 124, dispatch library swapped rev 125)
- [x] FreeMediator (was MediatR — see flag below, resolved rev 125) `IPipelineBehavior`s: validation (FluentValidation via
      ValidationWrapper) and logging — the cross-cutting seam rev 49 adopted
      the pattern for. `LoggingBehavior` registered outermost (Adapters/Pipeline,
      no Wrapper - Observability is platform-ambient), `ValidationWrapper`
      (Adapters/Wrappers/InProcessEngine) closest to the handler. Both register
      inside `AddManuFactorAdapters()` (Adapters), never referenced by name from
      a deployable's `Program.cs` — caught and fixed a real
      `WebApp_is_binding_only` fitness-test violation from the first attempt,
      which wired them directly in WebApp.
- [x] Done-when: a Command with a failing validator short-circuits with a clean
      error; every dispatch logs. Verified via a temporary runtime dispatch
      test (removed after confirming) — an invalid `StoreDocumentCommand`
      threw a clean FluentValidation error before reaching the handler; a
      valid one passed through to the Phase-0.4 handler stub. Both logged.
- [x] **Resolved (rev 125):** MediatR (Lucky Penny Software) required a paid
      license in production. Swapped for FreeMediator (steffenskov/FreeMediator,
      FOSS) across Contracts/Adapters/all three deployables — Mark's pick from
      a shortlist (Wolverine, Mediator by martinothamar, FreeMediator, LiteBus).
      Not a perfect drop-in as claimed: `AddMediatR` → `AddMediator`,
      `IPipelineBehavior<TRequest,TResponse>` needs `TRequest : FreeMediator.
      Internals.IBaseRequest` (stricter than MediatR's bare `notnull`), no
      split contracts-only package, `Microsoft.Extensions.Logging.Abstractions`
      needed an explicit reference in Adapters (was transitive via MediatR).
      Re-verified identical runtime behavior after the swap.

### M3 — Data + Storage go real (build_order 0.4) — DONE (rev 126)
- [x] NpgsqlWrapper becomes real, as `ManuFactorDbContext` (Adapters/Wrappers/
      RelationalData) — the DbContext itself is the wrapper, no separate class
      needed around it. Single normalized schema (rev 110), not per-Component.
- [x] First migration (`InitialCreate`) enables extensions itself:
      `migrationBuilder.Sql("CREATE EXTENSION IF NOT EXISTS ltree;")` and the
      same for `vector`, in `Up()` — verified applying cleanly against the
      real dev database, not just the Docker init script.
- [x] `documents` table (bytea + filename + content-type + timestamps + a
      normalized `CreatedByProfileId` FK, added per Mark's "normalize where
      possible" — not in the original spec, avoids a duplicated identity
      string); `StoreDocumentHandler`/`GetDocumentHandler` have real bodies.
      **Known gap, flagged end of session 026 (rev 128), not yet built:**
      the Documents mechanism also needs to support reference links (a URL/
      path to content living elsewhere) as first-class alongside a physically
      stored document — "a linked document is as good as a stored document."
      `Content` is currently required/non-nullable with no link field; this
      table/contract needs a follow-up migration before that's real. See M4.
- [x] Data root: `data_port_proof` table + `CreateDataProofNoteCommand`/
      `ListDataProofNotesQuery` (deliberately throwaway, real shapes arrive
      per-Component starting M5) — also FK'd to `profiles`.
- [x] **Profile table** — `profiles` (WindowsUsername unique, Role enum
      defaulting Guest, DisplayName/Email/Department nullable pending LDAP
      enrichment). `ProfileResolutionMiddleware` (WebApp/Identity/) wires this
      to M1: only a real (non-Guest) resolved identity triggers
      `ResolveProfileCommand` — Guest never gets a row, stays purely in-memory.
- [x] **LDAP enrichment on first sight only, via a service account.**
      `DirectoryServicesWrapper` is real — binds with `LdapOptions` (config
      section `Ldap`), best-effort (failure returns nulls, never blocks
      Profile creation). Real service-account credential now in user-secrets
      for all three deployables (appsettings.json holds only stub placeholders
      — a real credential briefly landed there mid-session via a direct file
      edit, caught before any commit, moved to user-secrets, reverted). Real
      bind attempt failed with "server unavailable" — network-reachability
      from this session's sandboxed environment to `dcbpict02.bpnet.gapac.com`,
      not a code or credential defect; the failure path itself (catch, log,
      continue with nulls) worked exactly as designed.
- [x] Done-when: both roots callable end-to-end in-process via FreeMediator, identity
      flowing from M1.

### M4 — End-to-end proof (build_order 0.5)
- [ ] **Before building the round-trip page: resolve the linked-document
      gap flagged at session 026 close (rev 128).** Documents must support
      reference links (URL/path to content living elsewhere) as first-class
      alongside a physically stored document, not just bytea. Needs a real,
      narrow answer for what a "reference link" concretely points at
      (network share path? URL to another system? SharePoint link?) - ask
      Mark, don't guess - then a follow-up migration: `Content` becomes
      nullable, a link field is added, something distinguishes the two.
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
- [ ] Identity.Permissions is app-owned, not AD-group-based (rev 116/117 —
      corrected mid-M1 discussion, session 026). A person's role/tier
      (Guest/Normal User/Power User/Admin) lives in ManuFactor's own profile
      record (created at M3, see M3 note) and is admin-assigned inside the
      app. No external system consulted, nothing blocked on Mark.
- [ ] **Guest's real starting capability set (rev 122, Mark direct): LtvForms
      and Afal** — not an empty grant set. This is what module-page gating
      enforces below; more Components may be added to Guest's set later,
      Mark's call each time.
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
