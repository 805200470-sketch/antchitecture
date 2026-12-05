#!/bin/zsh
# playfilm_run.sh <run dir> <plan.json> <world> [player args...] - one -playfilm run (PlayFilm.cs: takes from a JSON plan) of a
# clone of the current Mac build: frames in <run dir>/out/<take>/f00000.jpg, the log in <run dir>/player.log.
# Visitors' things: ANTGARDEN_UPLOADS, else a fresh copy of 08_Uploads.nosync's *_collection folders made in the run dir
# (a fresh build reading ~/Desktop waits on the macOS prompt; a copy left in $TMPDIR is cleared after some days, 11-20).
# The player args come after these, and the game reads the first of each. Film only (11-19), not committed.
# One at a time on this machine, across sessions: run it inside Tools/dev/with_lock.sh.
R="$1"; PLAN="$2"; W="$3"; shift 3
ROOT=${0:A:h:h:h}
mkdir -p "$R/out"
[[ -e "$R/antchitecture.app" ]] && { echo "run dir already has an app: use a fresh one"; exit 1; }
cp -cR "$ROOT/05_Builds.nosync/antchitecture_Mac/antchitecture.app" "$R/" || exit 1
cp "$PLAN" "$R/plan.json"
UP="$ANTGARDEN_UPLOADS"
if [[ -z "$UP" ]]; then UP="$R/uploads"; mkdir -p "$UP"; cp -R "$ROOT"/08_Uploads.nosync/*_collection(N/) "$UP/"; fi
perl -e 'alarm 2400; exec @ARGV' open -n -W "$R/antchitecture.app" --args -world "$W" -playfilm "$R/out" -playplan "$R/plan.json" \
  -uploads "$UP" -lang en -quality high -mute "$@" \
  -screen-width 1280 -screen-height 720 -screen-fullscreen 0 -logFile "$R/player.log"
echo "exit $? at $(date +%H:%M:%S)"
for d in "$R"/out/*(N/); do echo "$d $(ls $d | wc -l | tr -d ' ') files"; done
grep -E "Exception|NullReference|uploads: [0-9]+ visitors" "$R/player.log" | head -20
