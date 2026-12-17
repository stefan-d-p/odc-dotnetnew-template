#!/usr/bin/env bash
# Builds the ODC External Logic library and packages it as a ZIP for upload to ODC.
#
# Runs the unit tests, publishes the library project for linux-x64 (the runtime ODC
# uses) and zips the contents of the publish folder to the root of the ZIP file.
#
# Usage: ./publish.sh [--skip-tests]
# Requires: .NET SDK and the 'zip' command.

set -euo pipefail

CONFIGURATION="Release"
SKIP_TESTS=false
for arg in "$@"; do
  case "$arg" in
    --skip-tests) SKIP_TESTS=true ;;
    *) echo "Unknown argument: $arg" >&2; exit 1 ;;
  esac
done

ROOT="$(cd "$(dirname "$0")" && pwd)"
PROJECT="$ROOT/ODCExternalLogic.Library/ODCExternalLogic.Library.csproj"
ARTIFACTS="$ROOT/artifacts"
PUBLISH_DIR="$ARTIFACTS/publish"
ZIP_FILE="$ARTIFACTS/ODCExternalLogic.zip"

if ! command -v zip >/dev/null 2>&1; then
  echo "The 'zip' command is required but was not found." >&2
  exit 1
fi

if [ "$SKIP_TESTS" = false ]; then
  echo "Running tests..."
  dotnet test "$ROOT/ODCExternalLogic.sln" -c "$CONFIGURATION"
fi

rm -rf "$PUBLISH_DIR" "$ZIP_FILE"

echo "Publishing library for linux-x64..."
dotnet publish "$PROJECT" -c "$CONFIGURATION" -r linux-x64 --self-contained false -o "$PUBLISH_DIR"

echo "Creating ZIP..."
(cd "$PUBLISH_DIR" && zip -qr "$ZIP_FILE" .)

echo "Done: $ZIP_FILE"
echo "Upload this file in the ODC Portal under External Logic."
