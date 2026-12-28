# Docker agent guide

## Images

- `backend.Dockerfile` builds and publishes the .NET API, then runs it on the
  ASP.NET runtime image.
- `nginx.Dockerfile` builds `src/frontend` with Node 22 and serves the result
  from nginx.

Both images are built from the repository root because their Dockerfiles copy
paths from `src/`.

## Compose behavior

- `docker-compose.yml` is the default HTTP stack: nginx publishes port 22280
  and proxies to the backend on the internal port 8080.
- `docker-compose.tls.yml` is an override. It mounts
  `tls/server.pem.tls`, publishes HTTPS on 22443, and uses
  `docker/nginx.tls.conf`.
- Keep `tls/` and `*.pem.tls` private; TLS PEM files contain private keys and
  are gitignored.
- `/api/crl/current` must remain available over HTTP in the TLS nginx
  configuration; other HTTP traffic redirects to HTTPS port 22443.

Validate Compose changes with:

```bash
docker compose config --quiet
docker compose -f docker-compose.yml -f docker-compose.tls.yml config --quiet
```
