#!/usr/bin/env bash
set -euo pipefail

ensure_env() {
  if [ ! -f .env ]; then
    cp .env.example .env
  fi
}

wait_api() {
  for _ in $(seq 1 30); do
    if curl -fsS http://127.0.0.1:8080/health >/dev/null 2>&1; then
      return 0
    fi
    sleep 0.5
  done
  echo "ERROR: API failed to respond on :8080"
  docker compose logs api
  return 1
}

case "${1:-all}" in
  boot)
    ensure_env
    docker compose config -q
    docker compose up -d --build --wait
    wait_api
    echo "Compose config valid; API, PostgreSQL, and Redis booted healthy."
    ;;

  persistence)
    ensure_env
    echo "$ docker compose ps"
    docker compose ps --format "table {{.Name}}	{{.Image}}	{{.Status}}"
    echo ""
    echo "$ docker compose exec -T api getent hosts db redis"
    docker compose exec -T api getent hosts db redis
    echo ""
    echo "$ curl -s http://localhost:8080/health"
    curl -fsS http://127.0.0.1:8080/health
    echo ""
    echo ""
    echo "$ curl -s -X POST http://localhost:8080/products -d '{"name":"Docker Compose Starter Kit"}'"
    curl -fsS -X POST http://127.0.0.1:8080/products       -H "Content-Type: application/json"       -d '{"name":"Docker Compose Starter Kit"}'
    echo ""
    echo ""
    echo "$ docker compose down && docker compose up -d --wait"
    docker compose --progress=quiet down
    docker compose --progress=quiet up -d --wait
    wait_api
    echo "Recreated containers (pgdata + redisdata volumes preserved)."
    echo ""
    echo "$ curl -s http://localhost:8080/products"
    response=$(curl -fsS http://127.0.0.1:8080/products)
    echo "$response" | python3 -m json.tool
    echo "$response" | grep -q "Docker Compose Starter Kit"
    ;;

  *)
    echo "Usage: $0 {boot|persistence}"
    exit 1
    ;;
esac
