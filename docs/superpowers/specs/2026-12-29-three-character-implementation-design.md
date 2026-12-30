# Three-Character Implementation Design

- Date: 2026-12-29
- Status: Approved for scope and requirements documentation; technical implementation remains gated
- Scope: Recruitable story characters are exactly Gaffgarion, Delita, and Ovelia.

## Intent

Reconcile implementation-facing documentation around the user's three-character
scope while preserving older multi-character designs as historical research.
This document records requirements and open evidence gates; it does not claim
that a mod feature, runtime, integration, or gameplay behavior is implemented.

## Goals

- Keep Gaffgarion, Delita, and Ovelia as the only recruitable story characters
  in the future explicit module registry.
- Keep each character's content isolated behind the documented Core,
  Application, plugin, adapter, and host boundaries.
- Preserve confirmed story requirements and identify unresolved technical or
  narrative decisions as **a confirmar**.
- Retain older Milleuda/Wiegraf material as historical context without granting
  those characters implementation ownership in this scope.

## Non-goals

- Creating source code, projects, dependencies, hooks, build workflows, or
  runtime integrations.
- Selecting a target game build, loader, SDK/runtime, event mechanism, or
  ability allocation.
- Guessing IDs, offsets, event roles, formats, flags, assets, or persistence
  behavior.
- Copying third-party dialogue, scripts, assets, binaries, or source.
- Claiming gameplay, compatibility, or in-game validation.

## Approaches

1. **Keep a self-contained three-character implementation design (selected).**
   This makes the current scope and its evidence gates explicit without relying
   on outdated implementation-facing documents.
2. **Continue using older multi-character documents as implementation
   authority.** This would leave conflicting recruit ownership and stale
   Ovelia skill names in the current scope.
3. **Infer implementation behavior from reserved folders or prototypes.** This
   would turn placeholders and unverified data into unsupported compatibility
   claims.

## Character requirements

### Gaffgarion

- Recruitment is possible only through a separate optional event after the
  third and final confrontation at Lionel Castle Gate.
- At Zeirchele Falls, defeat ends with Gaffgarion fleeing; it does not recruit
  him.
- At Golgollada Gallows, defeat ends with Gaffgarion retreating; it does not
  recruit him.
- At Lionel Castle Gate, he traps Ramza inside the gates, fights to the death,
  and becomes a crystal immediately upon defeat. The battle defeat itself is
  not recruitment.
- The optional-event trigger and the story explanation for his return from
  crystal form are **a confirmar**. His exact dialogue, job handling, flags,
  assets, and supported event mechanism are also **a confirmar**.

### Delita

- Delita is in scope for recruitment and later story appearances; preserve
  native jobs and progression unless an approved requirement and verified
  integration need a change.
- The scoped plan proposes a Chapter 2 opening ambush and notes an existing
  Delita/Ovelia battle at Zeirchele Falls. A distinct insertion point that does
  not replace or duplicate that sequence remains unverified.
- The exact insertion, guest-to-roster transition, persistence, and handling
  of later guest appearances are **a confirmar**. No event ID or roster
  mechanism is selected.

### Ovelia

- The proposed event is an optional escort after Lionel, gated on Delita
  already being recruited and in the roster. Milleuda is not a prerequisite.
- Delita is the only player-controlled unit; Ovelia is AI-controlled. The
  objective is to keep her safe and escort her to the exit; her defeat fails
  the mission. After victory and dialogue, Ovelia joins.
- Ovelia retains her existing skills and receives three separate Ovelia-only
  variants: Royal Radiance (Holy damage), Crown's Grace (powerful healing),
  and Regal Rebirth (revive a KO'd unit at full HP).
- Each variant is intended to have a shorter casting time than its source
  skill. Original Holy, Curaga, and Arise remain unchanged.
- Event trigger, battle implementation, skill records, character-specific
  ownership/persistence, and exact casting-time values are **a confirmar**.
  No custom job is approved as a workaround.

## Architecture and scope

- Future story modules and explicit host registration contain only Gaffgarion,
  Delita, and Ovelia.
- Character modules do not depend on one another. Ovelia may depend on the
  shared fact that Delita is recruited, not on Delita module types.
- Core remains independent of game memory layouts, hooks, loader APIs,
  serialization, and filesystem operations.
- Milleuda and Wiegraf are not fourth/fifth modules or future registry entries
  for this implementation.
- Outdated multi-character documents are not required inputs to this design
  and are not restored by this PR.

## Compatibility and evidence gates

The target game/build, loader/runtime/SDK baseline, supported integrations,
event insertion points, guest-versus-recruited predicate, roster persistence,
ability mechanism, and required asset formats remain unresolved. Record
evidence and provenance before selecting any of these. No project scaffolding
or gameplay code is authorized by this document alone.

Keep code tests, configuration/package inspection, and in-game validation as
separate evidence categories. Never infer in-game success from documentation
or automated tests.

The per-character requirements and current evidence classifications are
tracked in the [three-character requirements/evidence matrix](../../research/three-character-requirements-evidence-matrix.md).
The runtime and integration decision is explicitly deferred in
[ADR 0002](../../adr/0002-runtime-and-integration-baseline.md).
