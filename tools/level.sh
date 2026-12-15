#!/usr/bin/env bash
# Level tool wrapper.
#   tools/level.sh all validate            validate every era
#   tools/level.sh Medieval validate       validate one era (compiles only that era's mission files)
#   tools/level.sh Medieval render out 7   write out/medieval_07.svg (omit the number for all 20)
#   tools/level.sh all catalog             list props, decor and actors
#   tools/level.sh all stats               one line per mission
# Era names: Medieval Prehistoric Roman West Sixties Future
set -euo pipefail
here="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
era="${1:-all}"; shift || true
[ "$era" = "all" ] && era=""
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
if ! dotnet build "$here/LevelTool/LevelTool.csproj" -p:Era="$era" -v q -clp:NoSummary -nologo 2>&1 | grep -E "error|warning CS" | sed -E 's/ \[[^]]*\]$//' | sort -u | grep -q .; then :; else
  dotnet build "$here/LevelTool/LevelTool.csproj" -p:Era="$era" -v q -clp:NoSummary -nologo 2>&1 | grep -E "error" | sed -E 's/ \[[^]]*\]$//' | sort -u || true
fi
dll="$here/LevelTool/bin/${era}_/LevelTool.dll"
[ -f "$dll" ] || { echo "build failed"; exit 1; }
exec dotnet "$dll" "$@"
