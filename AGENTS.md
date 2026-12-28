# MiniPKI contribution guide

## Repository shape

- `src/backend/` contains the .NET 10 solution:
  `MiniPKI.Core` → `MiniPKI.Infrastructure` → `MiniPKI.Api`.
  `MiniPKI.Tests` references all three layers.
- `src/frontend/` contains the React 18 + TypeScript + Vite UI.
- `docker/`, `docker-compose*.yml`, and `k8s/` contain deployment assets.
- Runtime PKI state belongs under `data/` and must not be committed.

## Required commands

```bash
dotnet build src/backend/MiniPKI.slnx
dotnet test src/backend/MiniPKI.slnx
cd src/frontend && npm install && npm run build
docker compose config --quiet
```

Use the `.slnx` solution rather than creating or referencing a `.sln` file.

## Cross-cutting conventions

- Never push commits to a remote unless the user gives a clear, explicit
  command to push.
- Maintain the test suite with every behavior change; all tests must pass
  before handoff.
- Keep Core independent of Infrastructure and Api.
- Preserve nullable reference types, implicit usings, latest C# language version,
  and warnings-as-errors from `Directory.Build.props`.
- Public C# types and members require XML documentation.
- Use async method names with the `Async` suffix.
- Keep private keys out of logs and API responses except the explicit key
  download endpoint.
- Use BouncyCastle for PKI cryptography and PEM for stored certificates, keys,
  and CRLs.
- Add or update focused xUnit tests for backend behavior changes.

More detailed requirements and the implementation roadmap are in
`doc/overview.md` and `doc/plan.md`; the existing `.github/copilot-instructions.md`
contains the broader project conventions.
