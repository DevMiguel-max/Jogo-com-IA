#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
for test in base play advanced economy mobile integration repairs touch regression density operations electric models lab components exit_game; do
  log="$(mktemp)"
  timeout 18 "${GODOT:-godot}" --headless -s "tests/$test.gd" 2>&1 | tee "$log"
  if grep -Eq 'ERROR|Assertion failed|leaked' "$log" || ! grep -q '^PASS' "$log"; then exit 1; fi
done
