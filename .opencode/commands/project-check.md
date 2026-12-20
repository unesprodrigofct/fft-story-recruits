---
description: Check project status, configuration, and available C# verification
---

Check the current project. Scope requested by the user: $ARGUMENTS

Read AGENTS.md and README.md. Inspect intended changes, local Markdown links, whitespace, the MIT License, credits, and the Unreleased changelog.

Validate native OpenCode configuration and custom agent/command references. If the local OpenCode CLI is available, verify project-source and agent discovery without reporting credentials or resolved global settings.

If a C# solution exists, run its documented build and tests. If it does not, say so. Do not install dependencies, deploy, publish, change files, or make model requests merely to check discovery.

Report checks actually run, outputs/status, failures or limitations, and what remains unimplemented. Keep automated checks distinct from gameplay validation.
