#!/usr/bin/env bash
# Which rules in the code does no planned scenario (docs/plan.json) ask for? gwt-beyond lists them.
# It only warns: this app existed before the check, so nothing here stops a build or a release.
# Usage: scripts/plan-check.sh   (run the server tests first, so the packages are restored)
set -uo pipefail
dir="${RUNNER_TEMP:-$(mktemp -d)}/plan-check"; mkdir -p "$dir"; report="$dir/report.txt"

[ -x "$dir/tool/gwt-beyond" ] || dotnet tool install ItsyBIT.Gwt.Beyond --version 1.1.1 --tool-path "$dir/tool" >"$dir/install.txt" 2>&1
"$dir/tool/gwt-beyond" --plan docs/plan.json --project tests/CountMeIn.Tests/CountMeIn.Tests.csproj >"$report" 2>"$dir/errors.txt"
code=$?

# Exactly one of these counts; a report without the line means no refusals, but only if the check really ran.
if [ $code -ne 0 ] || ! grep -q "scenarios in the plan" "$report"; then
  echo "::warning title=Plan check::The plan check didn't run (exit $code), so it says nothing about this commit."
  cat "$dir/install.txt" "$dir/errors.txt" 2>/dev/null | tail -20
  exit 0
fi
n=$(sed -nE 's/^Refusals \(([0-9]+)\).*/\1/p' "$report"); n=${n:-0}
[ "$n" -eq 0 ] || echo "::warning title=Plan check::$n refusals in the code that no planned scenario asks for. The list is in the job summary."
{ echo "## Plan check: $n refusals not in the plan"; echo; echo '```'; cat "$report"; echo '```'; } >>"${GITHUB_STEP_SUMMARY:-/dev/stdout}"
exit 0
