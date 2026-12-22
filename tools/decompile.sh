#!/usr/bin/env bash
# Recover the game's C# from the installed Steam build. Usage: tools/decompile.sh <new-out-dir>
# 0x1802a4920 is Object::IsInst in Megabonk's GameAssembly.dll (verified from disassembly);
# without the override il2csharp mistakes it for the rethrow helper and emits `throw;`.
set -e
cd "$(dirname "$0")/.."
GAME="${MEGABONK_DIR:-C:/Program Files (x86)/Steam/steamapps/common/Megabonk}"
IL2CSHARP_ISINST=1802a4920 PYTHONHASHSEED=0 python tools/il2csharp/il2csharp.py "$GAME" \
  -o "$1" --only Assembly-CSharp --publicize --raw-addr --workers 8 --json -q
