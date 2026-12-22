#!/usr/bin/env bash
# Run a Windows program at below-normal priority on cores 8-15 only (half the CPU), waiting for it:
#   tools/lowcpu.sh <exe> args...      (children such as il2cpp/clang inherit both limits)
exe="$(cygpath -w "$1")"; shift
cmd //c start "" //wait //belownormal //affinity FF00 "$exe" "$@"
