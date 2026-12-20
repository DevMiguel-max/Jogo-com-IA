#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
editor="${UNITY_EDITOR:-$HOME/Unity/Hub/Editor/6000.3.31f1/Editor/Unity}"
tools="$(dirname "$editor")/Data/PlaybackEngines/AndroidPlayer"
if [[ ! -x "$editor" ]]; then
  echo "Unity Editor 6000.3.31f1 ausente em $editor. Configure UNITY_EDITOR." >&2
  exit 2
fi
if [[ ! -d "$tools" ]]; then
  echo "Instale Android Build Support via Unity Hub, incluindo SDK, NDK e OpenJDK." >&2
  exit 3
fi
mkdir -p BuildsUnity
apk=BuildsUnity/Oficina-Unity.apk
log="$PWD/BuildsUnity/Android.log"
touch BuildsUnity/start
"$editor" -batchmode -quit -projectPath "$PWD/UnityOficina" -buildTarget Android \
  -executeMethod OficinaBuild.Android -logFile "$log" || { tail -80 "$log"; exit 4; }
[[ -s "$apk" && "$apk" -nt BuildsUnity/start ]]
unzip -tq "$apk"
unzip -Z1 "$apk" > BuildsUnity/entries
for arch in armeabi-v7a arm64-v8a; do
  grep -Fx "lib/$arch/libil2cpp.so" BuildsUnity/entries
done
signer="$(find "${ANDROID_SDK_ROOT:-$tools/SDK}/build-tools" -name apksigner | sort -V | tail -1)"
"${signer:-apksigner}" verify --verbose "$apk"
sha256sum "$apk"
