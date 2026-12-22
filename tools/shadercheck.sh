#!/usr/bin/env bash
# Compile the project's shaders for WebGL and list the errors: tools/shadercheck.sh
cd "$(dirname "$0")/.."; W="$(cygpath -w "$PWD")"
(pwsh -NoProfile -File tools/limit.ps1 -Wait >/dev/null 2>&1 &)  # 12 GB memory cap for Unity and its children
bash tools/lowcpu.sh "/c/Program Files/Unity/Hub/Editor/2023.2.22f1/Editor/Unity.exe" -batchmode -quit -buildTarget WebGL -projectPath "$W\\src\\Megabonk" -executeMethod WebPortShaderCheck.Run -logFile "$W\\work\\shadercheck.log"
echo "unity exit $?"; grep -a "ShaderCheck\]\|error CS" work/shadercheck.log | sort -u | cut -c1-300 | head -60
