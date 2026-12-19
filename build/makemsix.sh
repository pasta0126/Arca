#!/usr/bin/env bash
# SPDX-License-Identifier: GPL-3.0-or-later
# Copyright (c) 2026 Guillermo Garcia Carballo
#
# Builds makemsix, Microsoft's free MSIX tool (github.com/microsoft/msix-packaging, MIT), on macOS. Needed once, before
# build/package-store.sh. Needs git, python3 and the Xcode command line tools; CMake 3 is installed in a private folder.
# Output: artifacts/tools/msix-packaging/.vs/bin/makemsix (artifacts/ is not in the repository).
set -euo pipefail
cd "$(dirname "$0")/.."

commit="25a65f5c"   # the revision checked with ARCA
tools="$(pwd)/artifacts/tools"
source="$tools/msix-packaging"
binary="$source/.vs/bin/makemsix"
[[ -x "$binary" ]] && { echo "OK: $binary (already built)"; exit 0; }

mkdir -p "$tools"
[[ -d "$source/.git" ]] || git clone --quiet --filter=blob:none --no-checkout https://github.com/microsoft/msix-packaging.git "$source"
git -C "$source" checkout --quiet "$commit"
python3 -m venv "$tools/cmake"
"$tools/cmake/bin/pip" install --quiet "cmake<4"
export PATH="$tools/cmake/bin:$PATH"
export MAKEFLAGS="-j4"
(cd "$source" && ./makemac.sh --pack --skip-samples --skip-tests -arch "$(uname -m)") > "$tools/makemsix.log" 2>&1 \
  || { echo "The build failed: see $tools/makemsix.log" >&2; exit 1; }
[[ -x "$binary" ]] || { echo "No makemsix after the build: see $tools/makemsix.log" >&2; exit 1; }
echo "OK: $binary"
