# ADR 0001: Code-Free Hexagonal Template

- Status: accepted for the template only
- Date: 2026-12-19

## Context

The user requested an independent, object-oriented mod architecture with plugins and adapters, but no implementation code in the initial template.

## Decision

Reserve Core, Application, Story plugins, external Adapters, and Host boundaries using responsibility READMEs. Future dependencies point inward; the host is the composition root. Use explicitly registered character modules in one eventual distribution, not dynamic assembly discovery.

Preserve directories with useful documentation rather than empty placeholders. Native OpenCode configuration is declarative; do not generate C# projects, source scripts, runtime plugins, or CI that builds a nonexistent solution.

## Consequences

The repository communicates ownership before implementation. Dependency direction is documented, not yet enforced by project references or tests. Framework targets, package versions, hooks, persistence, and gameplay must be established later on a feature branch.

See [architecture](../architecture.md).
