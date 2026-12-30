# Discord Thread Drafts — FFT Story Recruits

> Working drafts only. Nothing in this document has been posted to Discord.
> Add a dated update after each approved milestone, and keep requirements,
> research findings, implementation, and in-game validation clearly separated.

## Thread 1 — Three-character project scope and current status

**Suggested channel:** `#mod-development` (confirm before posting)

**Status:** Draft — updated 2026-12-29

### Opening message

We’re organizing the FFT Story Recruits project around three recruitable story
characters: **Gaffgarion, Delita, and Ovelia**. The repository is currently a
code-free architecture template, so this is planning and evidence work—not a
playable mod or an implementation announcement.

The goal is to keep each character’s story content separate, preserve the
original campaign where possible, and avoid guessing game IDs, event hooks,
formats, or compatibility. Milleuda and Wiegraf remain historical context in
older research, but they are not part of this implementation scope.

### Suggested replies

**Current evidence**

- Delita’s recruitment, Gaffgarion’s three-confrontation arc, and Ovelia’s
  optional post-Lionel escort are requirements—not verified game behavior.
- Ovelia’s approved skill concepts are Royal Radiance, Crown’s Grace, and
  Regal Rebirth. Their technical implementation and shorter cast times remain
  unverified.
- The target game build, compatible runtime, loader integration, and supported
  event mechanisms still need an approved evidence baseline.

**What happens next**

The implementation-facing documentation, requirements/evidence matrix, and
runtime/integration decision record are now in place. The compatibility
baseline is explicitly deferred, so project scaffolding, dependencies, hooks,
and gameplay content remain blocked until target evidence is approved.

**Important boundary**

We have not validated anything in-game, and no Discord post has been made from
this workspace. Any later update will distinguish documentation, automated
checks, package inspection, and in-game results.

## Update log

Append approved milestone updates here as work progresses. Each entry should
include a date, a short English message suitable for a Discord reply, and
evidence status. Do not describe a proposal or test plan as a completed
feature.

## Unit checklist

- [x] **Task 1.1 — Reconcile the three-character scope in
  implementation-facing docs.** Complete: added the scoped implementation
  design and aligned the overview, architecture, and character responsibility
  READMEs. Validation: documentation/link review and `git diff --check`.
- [x] **Task 1.2 — Build the requirements/evidence/unknowns matrix.**
  Complete: added a per-character matrix covering unit data, jobs, events,
  battles, flags/rumors, dialogue, visuals, integrations, and packaging.
  Validation: documentation/link review and `git diff --check`; no game or
  external-data access.
- [x] **Task 1.3 — Approve the runtime and integration decision record.**
  Complete as an explicit deferral: no target game/build or integration is
  promoted from candidate evidence, and no dependencies are approved.

### Task 1.1 — Suggested Discord update

The implementation-facing docs now name **Gaffgarion, Delita, and Ovelia** as
the only in-scope recruits. Gaffgarion's three-fight sequence and Ovelia's
escort/skill requirements are recorded, while unsupported triggers, runtime
compatibility, and other technical details remain explicitly unresolved.
Milleuda and Wiegraf references are retained as historical context, not
implementation scope. This is documentation work only; no playable features
or in-game validation are claimed.

### Task 1.2 — Suggested Discord update

The requirements/evidence matrix is now documented for Gaffgarion, Delita, and
Ovelia. It separates user requirements from locally documented context,
missing repository content, and items still **to be confirmed**. Open gates
include event triggers, guest-versus-recruited checks, runtime compatibility,
ability ownership, and asset formats. This was a documentation-only pass using
local project material; no game files or external sources were inspected, and
no gameplay has been validated.

### Task 1.3 — Suggested Discord update

The runtime/integration decision is recorded as **deferred**. Local notes
contain candidate versions and historical observations, but they do not prove
compatibility with an approved target build, so no SDK, loader integration, or
package dependency was selected. This keeps project scaffolding blocked while
allowing independent documentation work to continue. PR 1's three units are
now recorded as complete; implementation and in-game validation remain
unstarted.
