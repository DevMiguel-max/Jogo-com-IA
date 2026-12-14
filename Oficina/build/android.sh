#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
mkdir -p ../builds
name=${1:-Oficina}
godot_bin=${GODOT:-godot}
"$godot_bin" --headless --import
"$godot_bin" --headless --export-debug Android "../builds/$name.apk"
apk="../builds/$name.apk"
unzip -tq "$apk"
apksigner verify --verbose "$apk"
aapt dump badging "$apk" | grep -E '^(package:|native-code:|sdkVersion:|targetSdkVersion:|launchable-activity:)'
sha256sum "$apk"
