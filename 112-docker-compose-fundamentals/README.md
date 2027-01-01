# Docker Compose Fundamentals: Multi-Container Networks & Volumes

Runnable companion stack for the CodeToClarity guide:
[Docker Compose Fundamentals: Multi-Container Networks & Volumes](https://www.codetoclarity.in/read/docker-compose-fundamentals-multi-container-networks-volumes)

## Concept Map

| Guide Section | Implementation |
| :--- | :--- |
| .NET 9 Minimal API with Npgsql + Redis | [`src/CodeToClarity.CatalogApi/Program.cs`](./src/CodeToClarity.CatalogApi/Program.cs) |
| Multi-stage .NET 9 Dockerfile | [`src/CodeToClarity.CatalogApi/Dockerfile`](./src/CodeToClarity.CatalogApi/Dockerfile) |
| Declarative Compose stack, bridge DNS, named volumes, healthchecks | [`compose.yaml`](./compose.yaml) |
| Environment configuration template | [`.env.example`](./.env.example) |
| End-to-end health, DNS, and volume persistence test | [`scripts/verify-compose.sh`](./scripts/verify-compose.sh) |

## Prerequisites

- Docker Engine / Docker Desktop with Compose v2 (`docker compose`)
- `curl` for HTTP endpoint verification

## Quick Start

```bash
cp .env.example .env
docker compose up -d --build
docker compose ps
```

Verify health, internal DNS resolution, and PostgreSQL persistence across container recreation:

```bash
curl -s http://localhost:8080/health
curl -s -X POST http://localhost:8080/products -H "Content-Type: application/json" -d '{"name":"Docker Compose Starter Kit"}'
docker compose down
docker compose up -d
curl -s http://localhost:8080/products
```

To reset all named volumes (`pgdata` and `redisdata`) cleanly:

```bash
docker compose down -v
```
