#!/usr/bin/env bash
set -euo pipefail
: "${UNITY_EDITOR:?Unity 2022.3 executable is required}"
project_root="$(cd "$(dirname "$0")/.." && pwd)"
mkdir -p "$project_root/Artifacts"
case "${1:-tests}" in
  configure) "$UNITY_EDITOR" -batchmode -nographics -quit -projectPath "$project_root" -executeMethod NeonQuarter.Editor.ProjectSetup.Configure -logFile "$project_root/Artifacts/configure.log" ;;
  tests) "$UNITY_EDITOR" -batchmode -nographics -projectPath "$project_root" -runTests -testPlatform EditMode -testResults "$project_root/Artifacts/editmode.xml" -logFile "$project_root/Artifacts/editmode.log" ;;
  playmode) "$UNITY_EDITOR" -batchmode -nographics -projectPath "$project_root" -runTests -testPlatform PlayMode -testResults "$project_root/Artifacts/playmode.xml" -logFile "$project_root/Artifacts/playmode.log" ;;
  android) "$UNITY_EDITOR" -batchmode -nographics -quit -projectPath "$project_root" -buildTarget Android -executeMethod NeonQuarter.Editor.BuildAutomation.Android -logFile "$project_root/Artifacts/android.log" ;;
  ios) "$UNITY_EDITOR" -batchmode -nographics -quit -projectPath "$project_root" -buildTarget iOS -executeMethod NeonQuarter.Editor.BuildAutomation.IOS -logFile "$project_root/Artifacts/ios.log" ;;
  *) echo "Expected configure, tests, playmode, android or ios" >&2;exit 2 ;;
esac
