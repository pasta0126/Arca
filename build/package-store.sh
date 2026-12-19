#!/usr/bin/env bash
# SPDX-License-Identifier: GPL-3.0-or-later
# Copyright (c) 2026 Guillermo Garcia Carballo
#
# Builds the package of the Microsoft Store, from macOS: artifacts/ARCA-<version>-store.msix, NOT signed (the Store signs it).
#   build/makemsix.sh        once, to have the packaging tool (or set ARCA_MAKEMSIX to the path of another makemsix)
#   build/package-store.sh
# The identity comes from build/store.props and the version from Directory.Build.props (distribucio-store, D2, D3 and D5).
set -euo pipefail
cd "$(dirname "$0")/.."

makemsix="${ARCA_MAKEMSIX:-artifacts/tools/msix-packaging/.vs/bin/makemsix}"
[[ -x "$makemsix" ]] || { echo "makemsix is missing: run build/makemsix.sh" >&2; exit 2; }

prop() { sed -n "s:.*<$2>\(.*\)</$2>.*:\1:p" "$1" | head -1; }
version="$(prop Directory.Build.props Version)"
number="${version%%-*}"
[[ "$number" =~ ^[1-9][0-9]*\.[0-9]+\.[0-9]+$ ]] || { echo "The Store needs a version from 1.0.0 up, not $version" >&2; exit 2; }

stage="artifacts/stage/ARCA-${version}-store"
package="artifacts/ARCA-${version}-store.msix"
build/publish.sh win-x64 Store
rm -rf "$stage" "$package"
mkdir -p "$stage/Assets"
cp -R artifacts/win-x64-store/. "$stage/"
cp LICENSE THIRD-PARTY-NOTICES.md "$stage/"
cp assets/icon/store/*.png "$stage/Assets/"
sed -e "s|@NAME@|$(prop build/store.props StoreIdentityName)|" \
    -e "s|@PUBLISHER@|$(prop build/store.props StorePublisher)|" \
    -e "s|@PUBLISHERDISPLAYNAME@|$(prop build/store.props StorePublisherDisplayName)|" \
    -e "s|@DISPLAYNAME@|$(prop build/store.props StoreDisplayName)|" \
    -e "s|@VERSION@|${number}.0|" build/store/Package.appxmanifest > "$stage/AppxManifest.xml"
if grep -q '@[A-Z]*@' <(grep -v '<!--' "$stage/AppxManifest.xml"); then
  echo "The manifest still has marks to fill" >&2; exit 1
fi

"$makemsix" pack -d "$stage" -p "$package"
echo "OK: $package"
[[ "$version" == "$number" ]] || echo "Note: $version is a development version. Remove the suffix before uploading it to the Store."
