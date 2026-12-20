---
description: Review current architecture with the read-only architecture reviewer
agent: architecture-reviewer
subagent: true
---

Review the current architecture/template and any supplied diff. Requested focus: $ARGUMENTS

Use AGENTS.md, docs/architecture.md, and the approved template spec as authority. Check inward dependencies, plugin/adapter boundaries, honest no-code status, provenance, and permission rules.

Do not modify files or use denied tools. If a required diff is not supplied and cannot be obtained with allowed tools, state that limitation. Return actionable findings with severity and file/line evidence, not an implementation.
