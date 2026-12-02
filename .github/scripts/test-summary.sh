#!/usr/bin/env bash
# Prints a pass/fail table for one `dotnet test` run to the step log AND the GitHub Actions
# run summary, so you can see which tests passed without scrolling through the log.
#
# Usage: bash .github/scripts/test-summary.sh "<heading>" <file holding the dotnet test output>
#
# The table comes from the one-line-per-test output of --logger "console;verbosity=detailed":
#   Passed InventoryBrowser.Tests.ShoppingCart.CartGuardTests.ShouldRedirect_WhenCartEmpty_ReturnsTrue [2 ms]
# Only lines of that exact shape count, so build messages such as
# "Failed to load prune package data ..." are never mistaken for a test.

heading="$1"
log="$2"
out="${GITHUB_STEP_SUMMARY:-/dev/null}"

{
  echo "### $heading"
  echo
  results=""
  if [ -s "$log" ]; then
    results=$(grep -E '^[[:space:]]+(Passed|Failed|Skipped) [A-Za-z_][A-Za-z0-9_]*(\.[A-Za-z0-9_]+)+.* \[[^]]+\]$' "$log")
  fi
  if [ -z "$results" ] && grep -q "No test is available" "$log"; then
    echo "No tests found in this project yet. Add a test with [Fact] and it will be listed here."
  elif [ -z "$results" ]; then
    echo "No test results were reported. Open the log for this step: the tests may not have built."
  else
    passed=$(grep -cE '^[[:space:]]+Passed ' <<<"$results")
    failed=$(grep -cE '^[[:space:]]+Failed ' <<<"$results")
    total=$(wc -l <<<"$results")
    echo "**$passed passed, $failed failed, $total total**"
    echo
    echo "| Result | Test |"
    echo "|---|---|"
    while read -r result name _; do
      case "$result" in
        Passed) icon="✅" ;;
        Failed) icon="❌" ;;
        *)      icon="⏭️" ;;
      esac
      short=$(sed -E 's/^[^.]+\.(Student)?Tests\.//' <<<"$name")
      echo "| $icon $result | \`$short\` |"
    done <<<"$results"
  fi
  echo
} | tee -a "$out"
