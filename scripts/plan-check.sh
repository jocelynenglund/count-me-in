#!/usr/bin/env bash
# What does this build have that the plan (docs/plan.json) doesn't? gwt-beyond lists it.
# It only warns: this app existed before the check, so nothing here stops a build or a release.
# Usage: scripts/plan-check.sh [DIR]   (run the server tests first, so the packages are restored)
# DIR: the test export's folder. The result goes there as planCheck.json, and save-gwt-export.py puts it in the build book.
set -uo pipefail
dir="${RUNNER_TEMP:-$(mktemp -d)}/plan-check"; mkdir -p "$dir"; out="${1:-$dir}"; mkdir -p "$out"; report="$out/planCheck.json"
echo '{"ran": false}' >"$report"   # stays when anything below fails, so the book never reads silence as all clear

version=1.2.0
"$dir/tool/gwt-beyond" --help >/dev/null 2>&1 && dotnet tool list --tool-path "$dir/tool" | grep -q " $version " || {
  rm -rf "$dir/tool"; dotnet tool install ItsyBIT.Gwt.Beyond --version $version --tool-path "$dir/tool" >"$dir/install.txt" 2>&1; }
"$dir/tool/gwt-beyond" --plan docs/plan.json --project tests/CountMeIn.Tests/CountMeIn.Tests.csproj --json >"$dir/found.json" 2>"$dir/errors.txt"
code=$?

if [ $code -ne 0 ] || ! python3 -I - "$dir/found.json" "$report" <<'PY'
import json, os, sys
d = json.load(open(sys.argv[1], encoding='utf-8'))
plan, tests = d['plan'], d['testsNotInPlan']
refusals = [u for u in d['beyond'] if u['kind'] == 'refusal']
with open(sys.argv[2], 'w', encoding='utf-8') as f:
    json.dump(d, f, ensure_ascii=False)
if refusals:
    print(f"::warning title=Plan check::{len(refusals)} refusals in the code that no planned scenario asks for. The list is in the job summary.")
lines = [f"## Plan check: {len(refusals)} refusals not in the plan", '',
         f"{plan['scenarios']} scenarios in the plan, {len(plan['withoutTest'])} without a test. {len(tests)} tests are not in the plan.", '', '```']
lines += [f"{u['file']}:{u['line']}  {u['code']}" for u in refusals]
lines += ['Tests that are not in the plan:'] + [f"  {t['chapter'] or '(no chapter)'} › {t['title']}" for t in tests]
lines += ['Planned, without a test:'] + [f"  {t['chapter']} › {t['title']}" for t in plan['withoutTest']] + ['```', '']
where = os.environ.get('GITHUB_STEP_SUMMARY')
(open(where, 'a', encoding='utf-8') if where else sys.stdout).write('\n'.join(lines))
PY
then
  echo '{"ran": false}' >"$report"
  echo "::warning title=Plan check::The plan check didn't run (exit $code), so it says nothing about this commit."
  cat "$dir/install.txt" "$dir/errors.txt" 2>/dev/null | tail -20
fi
exit 0
