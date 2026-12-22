#!/usr/bin/env bash
# Usage: tools/portfix.sh <src> <out> <report> [--no-stub]
cd "$(dirname "$0")/.."
U="C:/Program Files/Unity/Hub/Editor/2023.2.22f1/Editor/Data"
exec dotnet tools/portfix/bin/Release/net10.0/portfix.dll "$1" "$2" "$3" $4 --raw=work/ported_raw --decls=work/backup/Assembly-CSharp "$U/NetStandard/ref/2.1.0" "$U/Managed/UnityEngine" "$U/NetStandard/compat/2.1.0/shims/netfx" "$U/NetStandard/compat/2.1.0/shims/netstandard" work/refs
