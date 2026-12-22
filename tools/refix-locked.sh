#!/usr/bin/env bash
# tools/refix.sh, but one run at a time (several sessions share work/ported_next) and at low priority.
cd "$(dirname "$0")/.."
until mkdir work/.refix.lock 2>/dev/null; do sleep 5; done
trap 'rmdir work/.refix.lock' EXIT
timeout 170 nice -n 10 bash tools/refix.sh "$@"
