# Forge Derivation

Source: https://github.com/nguyentrieu210/forge

New-dotnet-ERP is a separate implementation. It does not depend on Forge at runtime.

The automated private-repository importer was intentionally removed after GitHub Actions failed to authenticate against the separate private Forge repository with the target repository's default token. No Forge source files were imported by that workflow.

This project therefore uses Forge selectively as architecture evidence:

- domain and ledger authority boundaries
- migration/reconciliation as core capabilities
- explicit security ownership
- modular extension boundaries
- evidence-driven validation

The implementation will be rebuilt in C# instead of mechanically translating TypeScript.
