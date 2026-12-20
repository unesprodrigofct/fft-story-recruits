# Story Recruitment Technical Discovery Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to execute this plan task-by-task after user approval. This plan is research-only; it does not authorize implementation.

**Goal:** Establish verified game/runtime evidence and split the approved five-character campaign design into feasible, independently reviewable implementation plans.

**Architecture:** Keep the repository code-free while inspecting supported FFT: The Ivalice Chronicles event, battle, roster, and asset mechanisms. Record requirements and evidence at the external boundary; do not generate C# projects, scripts, hooks, or copied game/mod files. If a requested behavior is unsupported, document alternatives and return for user approval.

**Tech Stack:** Read-only inspection and research against the user's installed FFT: The Ivalice Chronicles version and the documented Reloaded-II/FFTIVC ecosystem. The C# target, SDK, loader versions, event formats, and runtime dependencies are intentionally not selected until compatibility evidence is collected.

**Spec:** `docs/superpowers/specs/2026-12-19-story-recruitment-arcs-design.md`

## Global Constraints

- Keep this stage code-free; no C# source/projects, scripts, hooks, dependencies, build workflow, deployment, or copied game/mod assets.
- Keep `fft-job-expansion` and WotL Restoration read-only; do not modify their checkouts.
- Do not copy or adapt WotL Restoration files, dialogue, or assets without applicable permission.
- Record evidence, game/build version, source, uncertainty, and verification status separately from user-authored story requirements.
- Never invent event IDs, map coordinates, memory layouts, runtime targets, or integration support.
- No implementation branch or implementation code until the relevant design and plan are approved; future code changes use a feature branch and PR.
- Do not modify or deploy into the installed game.

## Review Focus

- Campaign sequence and trigger windows differ from assumed names/order — verify the exact battle/event chronology and note version.
- Optional quest prerequisites are implemented consistently — verify Milleuda roster prerequisite for Wiegraf and Delita roster prerequisite for Ovelia, with neither dependency accidentally cross-wired.
- Guest/playable roster identity causes duplicates or progression loss — verify guest-to-roster behavior and report unsupported persistence cases.
- WotL Restoration reference use exceeds permission — use only read-only evidence and no copied or derived files.
- Sprite/portrait recoloring is inconsistent or unsafe to distribute — verify both formats/workflow and provenance requirements before planning any asset changes.

---

### Task 1: Establish the compatibility and evidence baseline

**Files:**
- Create: `docs/research/story-recruitment-integration.md`
- Read: `docs/superpowers/specs/2026-12-19-repository-foundation-design.md`
- Read: `docs/research/wotl-restoration.md`

**Interfaces:**
- Consumes: Approved narrative requirements in the story recruitment spec.
- Produces: An evidence register with game edition/build, relevant loader/tool versions where observable, source URLs/files, observed facts, assumptions, confidence, and unresolved checks.

- [ ] **Step 1: Create an evidence register**

Create the research document with separate sections for user requirements, verified game facts, reference-only evidence, unknowns, and permissions. Do not include private installation paths, save data, or extracted game files.

- [ ] **Step 2: Record the compatibility context**

Record the game edition/build and relevant loader/tool versions only if they can be safely observed. If unavailable, mark the exact field as unverified and state what evidence is needed; do not infer a target framework from the reference project.

- [ ] **Step 3: Check the register against the code-free boundary**

Confirm the research document contains no copied scripts, dialogue transcripts, assets, binary dumps, credentials, or local installation paths.

Expected: a source-linked research log and no product-code files.

### Task 2: Verify campaign order and event insertion opportunities

**Files:**
- Modify: `docs/research/story-recruitment-integration.md`
- Read: `docs/superpowers/specs/2026-12-19-story-recruitment-arcs-design.md`
- Read: `docs/research/wotl-restoration.md`

**Interfaces:**
- Consumes: Evidence register from Task 1 and the approved chronology/prerequisites.
- Produces: A requirement-to-evidence matrix for the Delita, Milleuda, Ovelia, and Wiegraf events.

- [ ] **Step 1: Verify Delita's Chapter 2 opening window**

Record evidence for the insertion point after the Chapter 1 Argath conclusion, Delita/Ovelia presence, and whether the proposed ambush can occur without replacing original scenes. Explicitly mark any unverified event ID or script role.

- [ ] **Step 2: Verify Milleuda's optional return window**

Check the Balias Swale/Agrias sequence, Chapter 2 battle order, Lenalian Plateau return availability, and the end-of-Chapter-2 close condition. Distinguish a story fact from the user's requested mod behavior.

- [ ] **Step 3: Verify Ovelia and Wiegraf side-quest access**

Verify possible post-Lionel access for Ovelia and post-Belias access for Wiegraf. Record the exact progression gates separately: Delita must already be recruited for Ovelia; Milleuda must already be recruited for Wiegraf.

- [ ] **Step 4: Record unsupported or uncertain triggers**

For every unavailable or unverified trigger, state which evidence is missing and provide no guessed IDs, coordinates, or runtime patch details.

Expected: each story event has an evidence-backed timing statement or an explicit technical blocker.

### Task 3: Verify battles, guest roles, and roster persistence

**Files:**
- Modify: `docs/research/story-recruitment-integration.md`

**Interfaces:**
- Consumes: Campaign evidence from Task 2.
- Produces: A battle/roster behavior matrix for guest deployment, victory conditions, recruitment, retries, save/load, and duplicate prevention.

- [ ] **Step 1: Verify guest-unit behavior**

Research Delita as a guest in his ambush, Wiegraf as a guest with Ramza and Milleuda against five demons, and Ovelia as AI-controlled with Delita as the only player-controlled unit. Record whether each exact deployment can be expressed by supported mechanisms.

- [ ] **Step 2: Verify battle objectives**

Check support for the approved outcomes and units: defeat Delita's researched/balanced Northern Sky ambush force while keeping guest Delita alive; defeat Milleuda as the boss alongside 3 Knights, 2 Black Mages, and 1 Thief without requiring all six soldiers to fall; protect AI-controlled Ovelia and escort her to the exit with Delita as the only player-controlled unit; defeat Wiegraf's five demon attackers while keeping guest Wiegraf alive, with Ramza and Milleuda as the player-controlled units.

- [ ] **Step 3: Verify guest-to-roster transitions**

Research Delita, Milleuda, Ovelia, and Wiegraf identity/persistence, including existing story appearances, learned abilities/equipment, repeat event entry, loss/retry, and save/load. For any character already in the roster who is presented as a guest, verify that the existing entry is retained without a duplicate or reset. Document any risk of duplicate characters or erased progression.

- [ ] **Step 4: Record limitations**

Do not claim recruitment or persistence works unless observed in a testable prototype. List unsupported cases as blockers for the later implementation plan.

Expected: a supported/unsupported matrix with evidence and no code changes.

### Task 4: Verify visual and provenance workflow

**Files:**
- Modify: `docs/research/story-recruitment-integration.md`
- Read: `CREDITS.md`
- Read: `THIRD_PARTY_NOTICES.md`

**Interfaces:**
- Consumes: Permission constraints and battle/roster context from prior tasks.
- Produces: A provenance-safe recommendation for original game sprite/portrait recoloring and the Chapter 1 Wiegraf sprite.

- [ ] **Step 1: Identify sprite and dialogue-portrait formats**

Verify the supported representations and how the mod ecosystem can alter them. Include Milleuda's black sprite and matching dialogue portrait, the black-uniform enemy visual direction, and Wiegraf's Chapter 1 sprite.

- [ ] **Step 2: Separate source material from authored changes**

List what would require original game files, generated/edited assets, or third-party material. Do not extract or commit source assets during discovery.

- [ ] **Step 3: Record permissions and notices**

Confirm that WotL Restoration remains reference-only. If exact content reuse is proposed by any future design, stop and obtain applicable permission before adapting or bundling it.

Expected: a documented safe workflow or an explicit asset/permission blocker.

### Task 5: Synthesize feasibility and split implementation plans

**Files:**
- Modify: `docs/research/story-recruitment-integration.md`
- Create later, after this research is reviewed: one implementation plan per independently testable arc/subsystem

**Interfaces:**
- Consumes: Evidence from Tasks 1–4 and the approved story design.
- Produces: A go/no-go matrix and separate implementation-plan scopes; no code.

- [ ] **Step 1: Map every approved story requirement to evidence**

Cover event order, optional windows, prerequisites, dialogue conditions, battle party, guest roles, objectives, visual changes, recruitment outcomes, and Ovelia's three exclusive White Mage-derived skills with faster casting only for her variants.

- [ ] **Step 2: Identify required design revisions**

If evidence contradicts a requested behavior or exposes an unsupported integration, present the source and player-facing alternatives for approval before changing the design.

- [ ] **Step 3: Confirm the foundation/runtime gate**

Use the evidence to update the still-draft repository foundation design with a compatibility recommendation. Do not scaffold projects until the foundation design, exact runtime baseline, and implementation plan are separately approved.

- [ ] **Step 4: Split future implementation plans**

Prepare independently reviewable plans for: Delita recruitment; Milleuda recruitment and Wiegraf dialogue condition; Ovelia escort/recruitment plus her three exclusive, faster-casting magic variants; Wiegraf post-Belias side quest; and only the shared roster/event infrastructure that evidence shows is actually necessary. Each plan must specify tests for its exact trigger, battle outcome, roster state, and failure/retry behavior. Ovelia's skill plan must also verify separate skill records, effects, cast-time behavior, and preservation of the original White Mage skills.

Expected: a reviewed research report and a clear, evidence-based implementation path. No C# projects, build commands, or gameplay validation are claimed.

## Execution Boundary

This plan does not authorize code implementation. After its research report and the applicable runtime/foundation decisions are approved, create a feature branch and open PRs for implementation work. Every future PR must distinguish unit/adapter tests from in-game validation.
