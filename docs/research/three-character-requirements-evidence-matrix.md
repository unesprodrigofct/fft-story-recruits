# Three-Character Requirements and Evidence Matrix

- Date: 2026-12-29
- Scope: Gaffgarion, Delita, and Ovelia only.
- Evidence boundary: local repository documents and user-provided requirements
  only. No game files, external tables, or installed game data were inspected
  for this matrix.

## Classification

- **User-confirmed** — a user requirement recorded in the implementation plan
  or scoped implementation design; not proof of native game behavior.
- **Locally documented** — a fact or prototype recorded in a current project
  file; not automatically verified for the target game build.
- **Absent** — the repository has no corresponding implementation, data, asset,
  or package artifact.
- **a confirmar** — a decision or supporting evidence is missing; the required
  evidence is stated in the row.

When one area contains both a confirmed requirement and an unresolved technical
mechanism, the classification identifies the requirement and the evidence
column names the remaining gate.

## Matrix

| Character | Area | Requirement / current state | Classification | Missing decision or evidence |
| --- | --- | --- | --- | --- |
| Gaffgarion | Unit data | No unit record, game identity, or mapping is defined in the repository. | Absent | Confirm whether new unit data is needed; if so, establish a supported record and identity from authorized target-build evidence. |
| Gaffgarion | Native job | No job change is requested; preserve native behavior where compatible. His exact job handling is not specified. | a confirmar | Confirm any desired job/progression requirement and verify the native job and safe handling in the target build. |
| Gaffgarion | Events | Zeirchele Falls and Golgollada Gallows must not recruit him. A separate optional event may recruit him only after the final Lionel Castle Gate confrontation. | User-confirmed | Verify a supported post-battle optional-event trigger and repeat/availability behavior; no event IDs or flags are known. |
| Gaffgarion | Battles | First defeat: flees. Second defeat: retreats. Final Lionel fight: traps Ramza inside the gates, fights to the death, becomes a crystal on defeat; that battle does not recruit him. | User-confirmed | Verify battle setup, exact outcomes, failure/retry, and the separation between battle completion and later recruitment. |
| Gaffgarion | Flags / rumors | No rumor requirement or campaign-flag mapping is specified. | a confirmar | Determine whether the event mechanism requires a story flag or rumor and verify its meaning and persistence; do not invent one. |
| Gaffgarion | Dialogue | Exact dialogue is not supplied. The optional return-from-crystal explanation needs user approval before authoring. | a confirmar | Obtain approval for the return explanation and original dialogue; no third-party dialogue reuse. |
| Gaffgarion | Visuals | No sprite, portrait, or other visual change is requested or mapped; no Gaff assets are in the repo. | Absent | Confirm whether visuals are required; verify any supported format and provenance before adding assets. |
| Gaffgarion | Integrations | No event integration is selected or verified. | a confirmar | Establish target build and loader/tool baseline, then verify the exact optional-event capability and applicable terms. |
| Gaffgarion | Packaging | No Gaff data or release artifact exists. | Absent | Only after an approved implementation: define supported package inputs, notices, and local artifact inspection. |
| Delita | Unit data | No unit record, game identity, or mapping is defined in the repository. | Absent | Establish the target-build identity and required record using authorized evidence; do not infer an ID. |
| Delita | Native job | Preserve native jobs/progression unless an approved requirement and verified integration require a change; no exact mapping is approved here. | User-confirmed | Verify job/progression behavior and approved story milestones before defining changes. |
| Delita | Events | The earlier story design proposes a Chapter 2 opening ambush and recruitment. It must not silently replace or duplicate the existing Zeirchele Falls sequence. | User-confirmed | Approve/verify a distinct insertion point and guest-to-roster transition; research identifies an overlap risk, not a proven solution. |
| Delita | Battles | The proposed ambush has Ramza's normal party and guest Delita; Ovelia escapes before battle; defeat the Northern Sky attackers and keep Delita alive. | User-confirmed | Verify the battle composition, exact insertion, loss/retry, guest transition, and persistence on the target build. |
| Delita | Flags / rumors | No event gate, rumor, or flag identifiers are specified. | a confirmar | Determine whether the distinct insertion uses campaign state, rumor access, or flags and verify behavior and save/load persistence. |
| Delita | Dialogue | No exact dialogue lines or detailed dialogue requirements are part of the scoped design. | a confirmar | Approve the dialogue intent and author original lines only after the insertion and story requirements are settled. |
| Delita | Visuals | No character-specific visual change or asset mapping is requested; no Delita assets are in the repo. | Absent | Confirm whether any visual work is needed; establish a permitted, verified workflow before adding assets. |
| Delita | Integrations | No event integration is selected or verified. | a confirmar | Establish the target build and verify event insertion, guest transition, and any proposed tool's compatibility and license terms. |
| Delita | Packaging | No Delita data or release artifact exists. | Absent | Define package inputs and notices only after content, tooling, and provenance are approved. |
| Ovelia | Unit data | No unit record, game identity, or mapping is defined in the repository. | Absent | Verify any required unit identity/record against authorized target-build evidence. |
| Ovelia | Native job | Preserve Ovelia's existing skills and native Princess/job behavior; no custom job is approved as a workaround. | User-confirmed | Verify how existing skills and any approved personal variants behave across supported job changes. |
| Ovelia | Events | Optional escort after Lionel; activate only when Delita is recruited and in the roster. Milleuda is not a prerequisite. | User-confirmed | Verify a supported post-Lionel trigger and a recruited-vs-guest predicate, including repeat and save/load behavior. |
| Ovelia | Battles | Delita is the sole player-controlled unit; Ovelia is AI-controlled and must be kept safe and escorted to the exit. Her defeat fails the mission; after victory and dialogue she joins. | User-confirmed | Verify AI behavior, deployment, escort/exit objective, failure/retry, and roster transition in the supported integration. |
| Ovelia | Flags / rumors | The Delita prerequisite is a requirement, but no safe roster predicate or event flag/rumor mapping is established. | a confirmar | Prove a predicate that distinguishes recruited Delita from guest-only presence; identify any required event state without guessing. |
| Ovelia | Dialogue | Recruitment follows dialogue; no new exact lines are authored. Existing dialogue is not permission to copy third-party scripts. | User-confirmed | Author original post-victory dialogue when the event design is approved; verify placement and permitted content source. |
| Ovelia | Visuals | No character-specific visual change or mapped asset is requested; no Ovelia assets are in the repo. | Absent | Confirm whether visual work is needed and verify format/provenance before adding anything. |
| Ovelia | Integrations | Experimental ability JSON definitions exist in the project, but no supported post-Lionel trigger or Ovelia-only ownership/persistence mechanism is established. | Locally documented | Verify target compatibility, separate skill records, Ovelia-only ownership/persistence, and shorter cast-time support; exact values and IDs remain unapproved. |
| Ovelia | Packaging | Experimental ability JSON files exist, but no approved or inspected release package is present. | Locally documented | Confirm records against the approved target, verify effects/ownership, and inspect package contents before any release claim. |

## Cross-character requirements and limits

- **Guest identity:** If a character already in the roster appears as a story
  guest, do not create a duplicate or reset/replace the roster entry. This is a
  user requirement; the native mechanism, including save/load behavior, is
  **a confirmar**.
- **Runtime and target:** The exact game/build, loader versions, SDK/runtime,
  integration choice, and dependency/license baseline are not approved by this
  matrix. Local candidate references are not selections; see the explicit
  deferral in [ADR 0002](../adr/0002-runtime-and-integration-baseline.md).
- **Assets and provenance:** No character visual assets are established by
  this matrix. Do not infer availability or add extracted game assets; only
  original or permission-cleared content may be considered after its format
  is verified.
- **Verification categories:** Documentation review is not a code test,
  package inspection, loader check, or in-game validation. No gameplay result
  is claimed here.

## Local source documents

- [Three-character implementation design](../superpowers/specs/2026-12-29-three-character-implementation-design.md)
- Experimental Ovelia ability definitions in `data/ovelia/abilities/` and
  `data/ovelia/princess-command.json` — prototype inputs, not compatibility or
  in-game validation.
