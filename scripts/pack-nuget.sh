#!/usr/bin/env bash
# 打包 src/ 下可发布的 NuGet 包（host/test 由 Directory.Build.props 排除）。
set -euo pipefail

CONFIG="Release"
OUTPUT="./artifacts"

while [[ $# -gt 0 ]]; do
  case "$1" in
    -c|--configuration) CONFIG="$2"; shift 2 ;;
    -o|--output) OUTPUT="$2"; shift 2 ;;
    *) echo "Unknown option: $1"; exit 1 ;;
  esac
done

mkdir -p "$OUTPUT"

dotnet pack BioTrace.KingDee.Abp.slnx \
  -c "$CONFIG" \
  -o "$OUTPUT" \
  --no-restore

echo "Packages written to $OUTPUT:"
ls -1 "$OUTPUT"/*.nupkg 2>/dev/null || true
