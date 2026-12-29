#!/usr/bin/env bash
set -euo pipefail

cleanup() {
  docker rm -f test-chiseled test-aot >/dev/null 2>&1 || true
}
trap cleanup EXIT

case "${1:-all}" in
  build)
    docker build -q -f Dockerfile.standard -t codetoclarity-api:debian-standard . >/dev/null
    docker build -q -f Dockerfile.chiseled -t codetoclarity-api:chiseled . >/dev/null
    docker build -q -f Dockerfile.chiseled-extra -t codetoclarity-api:chiseled-extra . >/dev/null
    docker build -q -f Dockerfile.aot -t codetoclarity-api:aot-chiseled . >/dev/null
    echo "Built 4 image variants successfully."
    ;;

  compare)
    docker images codetoclarity-api --format "table {{.Repository}}:{{.Tag}}\t{{.Size}}"
    echo ""
    docker run -d --name test-chiseled --read-only -p 18080:8080 codetoclarity-api:chiseled >/dev/null
    for _ in $(seq 1 20); do
      if curl -fsS http://127.0.0.1:18080/healthz >/dev/null 2>&1; then
        break
      fi
      sleep 0.25
    done
    echo "GET /healthz -> $(curl -fsS http://127.0.0.1:18080/healthz)"
    echo "GET /api/v1/system-info -> $(curl -fsS http://127.0.0.1:18080/api/v1/system-info)"
    echo ""
    echo "$ docker exec test-chiseled /bin/sh"
    set +e
    docker exec test-chiseled /bin/sh 2>&1
    rc=$?
    set -e
    if [ "$rc" -eq 0 ]; then
      echo "ERROR: shell unexpectedly existed in chiseled container!"
      exit 1
    fi

    docker run -d --name test-aot --read-only -p 18081:8080 codetoclarity-api:aot-chiseled >/dev/null
    for _ in $(seq 1 20); do
      if curl -fsS http://127.0.0.1:18081/healthz >/dev/null 2>&1; then
        break
      fi
      sleep 0.25
    done
    echo "AOT GET /healthz -> $(curl -fsS http://127.0.0.1:18081/healthz)"
    ;;

  trivy)
    docker pull -q ghcr.io/aquasecurity/trivy:latest >/dev/null
    echo "=== codetoclarity-api:debian-standard (HIGH, CRITICAL) ==="
    standard_report=$(docker run --rm -v /var/run/docker.sock:/var/run/docker.sock ghcr.io/aquasecurity/trivy:latest image \
      --quiet --severity HIGH,CRITICAL --format table codetoclarity-api:debian-standard)
    printf '%s\n' "$standard_report" | head -n 18
    echo ""
    echo "=== codetoclarity-api:chiseled (HIGH, CRITICAL) ==="
    docker run --rm -v /var/run/docker.sock:/var/run/docker.sock ghcr.io/aquasecurity/trivy:latest image \
      --quiet --severity HIGH,CRITICAL --format table codetoclarity-api:chiseled
    ;;

  *)
    echo "Usage: $0 {build|compare|trivy}"
    exit 1
    ;;
esac
