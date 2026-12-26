#!/usr/bin/env bash

# SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
# SPDX-License-Identifier: GPL-3.0-or-later

# Builds the macOS disk images of a product, <product>-macos-<arch>.dmg, in <release>: its app and a link to
# Applications. The app holds the tray app in Contents/MacOS, the server of <product>-macos-<arch>.zip from <release>
# in Contents/MacOS/server, and its doc/, with the licenses of the packages of the tray app, in Contents/Resources/doc.
# Neither the app nor the image is signed: the executables keep the ad hoc signature of their build.
#
# Runs on macOS, where hdiutil and plutil are.
#
# Usage: packaging/macos/build-dmg.sh <product> <sources> <work> <release> <version> <rid>...
#   product  the repository of the product, as luxdsp
#   sources  the folder with the clones of the product and of luxdesign
#   work     the folder of the tray publish and of the app
#   release  the folder of the release files, which holds the server zips
#   version  the release version, N.N.N
#   rid      osx-arm64 osx-x64
set -euo pipefail
. "$(dirname "${BASH_SOURCE[0]}")/../common.sh"

if [ $# -lt 6 ]; then
  echo "usage: $0 <product> <sources> <work> <release> <version> <rid>..." >&2
  exit 2
fi

need dotnet bsdtar hdiutil plutil
sources=$(cd "$2" && pwd)
mkdir -p "$3"
work=$(cd "$3" && pwd)
release=$(cd "$4" && pwd)
load_product "$sources" "$1"
set_version "$5"
icons=$(dotnet msbuild "$repo/$PRODUCT_TRAY" -getProperty:TrayIcons)
shift 5

for rid in "$@"; do
  case "$rid" in
    osx-*) platform=$(platform_of "$rid") ;;
    *) fail "not a macOS runtime identifier: $rid" ;;
  esac
  archive="$release/$PRODUCT-$platform.zip"
  [ -f "$archive" ] || fail "missing $archive"

  # The tray app, self-contained and trimmed.
  tray="$work/tray/$rid"
  rm -rf "${work:?}/tray/${rid:?}"
  dotnet publish "$repo/$PRODUCT_TRAY" -c Release -r "$rid" -p:Version="$VERSION" \
    --artifacts-path "$work/artifacts" -o "$tray"

  # The bundle: the tray app as its executable, the server next to it, the documents in the resources.
  stage="$work/dmg/$rid"
  app="$stage/$PRODUCT_NAME.app"
  rm -rf "${work:?}/dmg/${rid:?}"
  mkdir -p "$app/Contents/MacOS/server" "$app/Contents/Resources"
  cp -R "$tray/." "$app/Contents/MacOS/"
  bsdtar -xf "$archive" -C "$app/Contents/MacOS/server"
  mv "$app/Contents/MacOS/server/doc" "$app/Contents/Resources/doc"
  mv "$app/Contents/MacOS/licenses/"* "$app/Contents/Resources/doc/licenses/"
  rmdir "$app/Contents/MacOS/licenses"
  cp "$icons/app-macos.icns" "$app/Contents/Resources/$PRODUCT_NAME.icns"
  fill "$packaging/macos/Info.plist" > "$app/Contents/Info.plist"
  plutil -lint "$app/Contents/Info.plist" >/dev/null
  ln -s /Applications "$stage/Applications"

  hdiutil create -volname "$PRODUCT_NAME" -srcfolder "$stage" -fs HFS+ -format UDZO -ov "$release/$PRODUCT-$platform.dmg"
done
