---
description: Verify the code-free template without building or deploying a mod
---

Check the current project template. Scope requested by the user: $ARGUMENTS

Read AGENTS.md, CONTRIBUTING.md, and docs/architecture.md. Use permission-checked tools to inspect intended changes, required directory READMEs, local Markdown links, whitespace, the unchanged MIT License, credits/notices, and the Unreleased changelog.

Validate the native V2 configuration and custom agent/command references. If the local OpenCode CLI is available, verify project-source/agent discovery while reporting only the relevant result, never resolved credentials or global settings.

Confirm that no C# files/projects, source scripts, binaries, extracted assets, or implementation feature branch were introduced by template setup. Do not install dependencies, run a nonexistent solution/test suite, deploy, publish, change files, or make model requests merely to check discovery.

Report checks actually run, their outputs/status, failures or limitations, and what remains unimplemented. Do not call structural checks unit tests or gameplay validation.
