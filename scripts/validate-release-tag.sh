#!/usr/bin/env bash
# 校验 tag 格式（vSemVer），并将 common.props 的 Version 与 tag 对齐。
set -euo pipefail

TAG="${1:-}"
if [[ -z "$TAG" ]]; then
  echo "Usage: $0 <tag>   e.g. v1.2.0 or v1.2.0-rc.1"
  exit 1
fi

if [[ ! "$TAG" =~ ^v[0-9]+\.[0-9]+\.[0-9]+(-[A-Za-z0-9.]+)?$ ]]; then
  echo "Invalid tag format: $TAG"
  echo "Expected: v{Major}.{Minor}.{Patch} or v{Major}.{Minor}.{Patch}-prerelease"
  exit 1
fi

VERSION="${TAG#v}"
PROPS_FILE="common.props"

if [[ ! -f "$PROPS_FILE" ]]; then
  echo "Missing $PROPS_FILE"
  exit 1
fi

CURRENT="$(sed -n 's/.*<Version>\([^<]*\)<\/Version>.*/\1/p' "$PROPS_FILE" | head -1)"
if [[ "$CURRENT" != "$VERSION" ]]; then
  echo "Aligning $PROPS_FILE Version: $CURRENT -> $VERSION"
  sed -i "s|<Version>.*</Version>|<Version>${VERSION}</Version>|" "$PROPS_FILE"
else
  echo "Version already aligned: $VERSION"
fi

echo "Release tag $TAG -> NuGet version $VERSION"
