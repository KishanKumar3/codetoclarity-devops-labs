# Docker Multi-Stage & Chiseled .NET Containers (450MB to 48MB)

Runnable companion lab for [Docker Multi-Stage & Chiseled .NET Containers: 450MB to 48MB](https://www.codetoclarity.in/read/docker-multistage-builds-chiseled-containers-dotnet-optimization-guide).

## Concept-to-Code Map

| Blog Section / Concept | Implementation |
| :--- | :--- |
| Standard Debian Bookworm runtime baseline | [`Dockerfile.standard`](./Dockerfile.standard) |
| Multi-stage layer caching + Ubuntu Chiseled (`$APP_UID`, port 8080) | [`Dockerfile.chiseled`](./Dockerfile.chiseled) |
| Full ICU globalization chiseled variant | [`Dockerfile.chiseled-extra`](./Dockerfile.chiseled-extra) |
| Native AOT + `runtime-deps:9.0-noble-chiseled` | [`Dockerfile.aot`](./Dockerfile.aot) & [`Program.cs`](./src/CodeToClarity.Aot.Api/Program.cs) |
| Minimal API `/healthz` and `/api/v1/system-info` | [`Program.cs`](./src/CodeToClarity.Api/Program.cs) |
| Hardened non-root, read-only rootfs Kubernetes Deployment | [`k8s/deployment.yaml`](./k8s/deployment.yaml) |
| Automated image size, shell-block, and Trivy CVE checks | [`scripts/verify-containers.sh`](./scripts/verify-containers.sh) |

## Prerequisites

- Docker Engine (no local .NET SDK required)

## Quickstart

```bash
chmod +x scripts/verify-containers.sh
./scripts/verify-containers.sh build
./scripts/verify-containers.sh compare
./scripts/verify-containers.sh trivy
```
