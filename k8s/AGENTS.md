# Kubernetes agent guide

## Resources

- `namespace.yaml` defines the `minipki` namespace.
- `backend.yaml` deploys one backend replica on port 8080 and exposes it
  through the `backend` Service.
- `frontend.yaml` deploys the nginx frontend.
- `configmap.yaml` and `pvc.yaml` provide runtime configuration and persistent
  storage; secrets are referenced by the backend deployment.

## Operational invariants

- Mount persistent storage at `/data`; all CA keys, certificates, revocations,
  CRLs, audit logs, and runtime configuration are file-based.
- Keep backend readiness and liveness probes pointed at `/health` on port 8080.
- Preserve the `minipki` namespace and the `app: minipki-backend` selector when
  changing the backend deployment.
- Update image names and environment/configuration references together when
  changing deployment wiring.
