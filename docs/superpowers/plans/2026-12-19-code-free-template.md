# Code-Free Architecture Template Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Complete the initial repository template with documented hexagonal folders and native OpenCode setup, without mod implementation code.

**Architecture:** Use responsibility READMEs to establish the future Core/Application/Plugins/Adapters/Host boundaries. OpenCode receives native declarative configuration and Markdown agents/commands only; runtime integrations remain unimplemented.

**Tech Stack:** Markdown, JSON-compatible JSONC, EditorConfig, Git, and existing OpenCode v2.4.3. No new dependencies or C# projects.

**Spec:** [Code-free template design](../specs/2026-12-19-code-free-template-design.md).

## Global Constraints

- Keep `main` as the template baseline. Create no feature branch during this task.
- No `.cs`, `.csproj`, solution, source script, executable, native hook, copied game/mod asset, SDK/package installation, runtime dependency, build workflow, dummy test, or playable feature.
- No custom JavaScript/TypeScript OpenCode plugin.
- Do not change global config, select a paid model, store credentials, install plugins/MCP servers, or make model requests merely to check config discovery.
- Commit/push only after user authorization; preserve the private remote.

## Review Focus

- Template READMEs must not imply that C# projects or dependency guards already exist; check all status statements.
- Read-only agents must deny mutation tools, not merely describe themselves as read-only; check ordered V2 rules.
- Reference access must not become a build dependency or permission to edit Legendary Jobs; inspect config and contributor instructions.
- Verification commands must not build, install, deploy, or bypass tool approval through shell interpolation; inspect all four command templates.
- Personal/global credentials must never be echoed or committed while testing discovery; capture CLI output and print only source/agent discovery results.

---

### Task 1: Document and preserve architecture boundaries

**Files:**
- Create: `docs/architecture.md`, `docs/adr/0001-hexagonal-template.md`.
- Create: responsibility `README.md` in all nine source directories, four test directories, and `data/`, `packaging/`, `scripts/` listed by the spec.
- Modify: `README.md`, `AGENTS.md`, `CHANGELOG.md`, and the parent foundation design to distinguish the template from future implementation.

**Interfaces:**
- Consumes: the layout and dependency rules in the template spec.
- Produces: documented ownership boundaries and existing folder paths; no code interfaces.

- [x] **Step 1:** Check the listed directory READMEs and architecture document before creation. Expected: absent.
- [x] **Step 2:** Write focused English READMEs explaining each directory's future responsibility, permitted dependencies, and current no-code status. Do not invent IDs, classes, offsets, or implemented behavior.
- [x] **Step 3:** Update the existing status/instruction documents for the newly approved template-only scope; leave the full C# design unimplemented.
- [x] **Step 4:** Verify every required directory README exists and that repository files contain no forbidden source/project/binary extensions. Verify relative Markdown links.

### Task 2: Configure native OpenCode without runtime plugin code

**Files:**
- Create: `opencode.jsonc`, `.editorconfig`, `CONTRIBUTING.md`.
- Create: `.opencode/agents/architecture-reviewer.md`, `.opencode/agents/fft-researcher.md`.
- Create: `.opencode/commands/project-check.md`, `architecture-review.md`, `research-event.md`, `session-handoff.md`.
- Modify: `README.md`, `AGENTS.md`, `CHANGELOG.md`.

**Interfaces:**
- Consumes: `docs/architecture.md`, the existing reference identity, and official V2 field definitions.
- Produces: native agent IDs `architecture-reviewer` and `fft-researcher`; slash commands `project-check`, `architecture-review`, `research-event`, `session-handoff`.

- [x] **Step 1:** Confirm root config and custom agent/command files are absent before adding them.
- [x] **Step 2:** Create parseable JSON-compatible `opencode.jsonc` with documented `$schema`, `instructions`, `references`, `permissions`, and `watcher` fields. Leave models/providers/plugins/MCP settings absent.
- [x] **Step 3:** Give both agents a deny-all base and allow only read/discovery/research actions, with external-directory access requiring approval. Shell, edits, and child delegation stay denied.
- [x] **Step 4:** Add prompt-only commands. `project-check` must inspect a template, not run a nonexistent solution; `architecture-review` and `research-event` use the corresponding read-only agents; `session-handoff` records evidence and pending work.
- [x] **Step 5:** Validate config/frontmatter field names and command-agent references against the consulted V2 docs. Assert no automatic shell blocks or credentials/model settings.
- [x] **Step 6:** Capture `opencode debug config` and `opencode debug agents` output without printing it wholesale. Report only whether the project source and both custom agent IDs were discovered. No model calls or global changes.

### Task 3: Review, verify, and deliver only the template

**Files:**
- Modify: this plan's task checkboxes and template spec status, using observed outcomes only.
- Review: all files changed by Tasks 1-2.

**Interfaces:**
- Consumes: the code-free template and configuration from Tasks 1-2.
- Produces: validated template on `main`, or explicit unresolved findings and no success claim.

- [x] **Step 1:** Run `git diff --check`; check all local Markdown links and required files; verify the canonical MIT body is unchanged; scan tracked/untracked intended files for prohibited source/binary types and credentials.
- [x] **Step 2:** Request a fresh read-only review focused on the five Review Focus cases. Resolve actionable findings before delivery.
- [x] **Step 3:** Mark only verified steps complete. Report that no build/game/unit tests apply because there is no implementation, rather than claiming those tests pass.
- [x] **Step 4:** If authorized, stage only intended template paths, commit, and push `main`. Verify local HEAD equals remote `main`, working tree is clean, remote remains private, and no feature branch was created.

Review finding fixed before synchronization: the edit-deny pattern now matches the discovered `fft-job-expansion@main` checkout path; the isolated regression assertion was observed failing before the correction and passing afterward.

## Self-review

- All template-spec acceptance items map to the tasks above; the parent design's C# solution/CI/gameplay requirements are deliberately deferred.
- The plan defines no code signatures or runtime APIs, so it cannot accidentally authorize implementation.
- Agent/command IDs and documentation paths are consistent between tasks.
- Each Review Focus case has an explicit inspection/verification step.
- Validation runs externally through existing tools; no verification scripts or dummy tests are added to the repository.
