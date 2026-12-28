# Backend agent guide

## Projects and dependency direction

- `MiniPKI.Core`: domain models, configuration, and service interfaces only.
- `MiniPKI.Infrastructure`: BouncyCastle implementations and file storage;
  references Core.
- `MiniPKI.Api`: ASP.NET Core controllers, middleware, authentication, and
  dependency-injection wiring; references Core and Infrastructure.
- `MiniPKI.Tests`: xUnit unit and integration tests; references the projects
  under test.

Do not introduce a reverse dependency from Core to Infrastructure or Api.

## Implementation conventions

- Target `net10.0`; use nullable reference types and warnings-as-errors.
- Put interfaces in `MiniPKI.Core/Services`, domain types in
  `MiniPKI.Core/Domain`, and configuration models in
  `MiniPKI.Core/Configuration`.
- Keep runtime state file-based below `data/`; use temporary directories in
  storage tests and clean them up.
- Use BouncyCastle.Cryptography 2.7.0 for certificate, key, CSR, and CRL
  operations. Preserve named P-256 parameters for ECDSA keys and encode IP
  SAN entries as IP addresses rather than DNS names.
- Preserve the authentication, CSRF, and security-header middleware behavior
  when changing API endpoints.

## Validation

```bash
dotnet build src/backend/MiniPKI.slnx
dotnet test src/backend/MiniPKI.slnx
```

Prefer a focused test filter while iterating, then run the full solution tests
before handing off a backend change.
