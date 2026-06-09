#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
dotnet test BioTrace.KingDee.Abp.slnx --filter "Category=Smoke" "$@"
