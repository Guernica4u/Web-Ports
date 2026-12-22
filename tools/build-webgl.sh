#!/usr/bin/env bash
# Usage: tools/build-webgl.sh <log-name> [-webglFast]   -> Build/WebGL (-webglFast: quick test build)
cd "$(dirname "$0")/.."
W="$(cygpath -w "$PWD")"
(pwsh -NoProfile -File tools/limit.ps1 -Wait >/dev/null 2>&1 &)  # 12 GB memory cap for Unity and its children
bash tools/lowcpu.sh "/c/Program Files/Unity/Hub/Editor/2023.2.22f1/Editor/Unity.exe" -batchmode -quit -buildTarget WebGL -projectPath "$W\\src\\Megabonk" \
  -executeMethod WebPortBuild.Build -webglOut "$W\\Build\\WebGL" ${2:-} -logFile "$W\\work\\$1.log"
echo "unity exit $?"
grep -nE 'error CS|error:|\[WebPortBuild\]|Fatal error|Exception:|Shader error|Error building' "work/$1.log" | cut -c1-260 | sort -u -t: -k2 | head -60
