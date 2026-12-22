#!/usr/bin/env bash
# Rebuild portfix, run it into work/ported_next, print the summary. Stops if portfix itself does not compile.
cd "$(dirname "$0")/.."
out=$(dotnet build tools/portfix -c Release -v q -nologo 2>&1) || { echo "$out" | grep 'error' | sort -u | head; exit 1; }
# the lifter bound this field to MK Toon's Bloom enum
sed -i -E 's/public Bloom bloom;/public UnityEngine.Rendering.PostProcessing.Bloom bloom;/' work/post5/PPController.cs
timeout 170 bash tools/portfix.sh work/post5 work/ported_next work/report > work/report.log 2>&1 || { echo "portfix failed"; tail -5 work/report.log; exit 1; }
grep -E 'after|stubbed|foreach|left|HAND|raw field' work/report.log
