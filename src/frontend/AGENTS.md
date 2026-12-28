# Frontend agent guide

## Stack and commands

The frontend is React 18 with TypeScript, Vite, Axios, React Router, and
Material UI.

```bash
npm install
npm run dev
npm run build
```

## Conventions

- Keep API calls in `src/api/` and use the configured Axios client. It sends
  credentials and the `X-Requested-With` header; preserve its 401 redirect
  behavior.
- Keep page components under `src/pages/` and shared layout/UI under
  `src/components/`.
- Preserve the existing React Router and Material UI patterns.
- Do not place certificates, private keys, or runtime data in the frontend
  source tree.

The production frontend is built by `docker/nginx.Dockerfile` and served by
nginx, with `/api/` proxied to the backend.
