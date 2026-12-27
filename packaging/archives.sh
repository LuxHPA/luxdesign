#!/usr/bin/env bash

# SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
# SPDX-License-Identifier: GPL-3.0-or-later

# Builds the archives of a product in <release>, <product>-<platform>.zip for each runtime identifier: the server
# published self-contained with the version, what the product adds to it, on FreeBSD the libunwind libraries, and doc/
# with the man page, its PDF and the licenses.
#
# A platform publishes where its SDK runs: freebsd.15-x64 on FreeBSD with the SDK of the ports, the others with
# the Microsoft SDK on any host. A product whose deploy/extras.sh builds native code says where it builds.
#
# Usage: packaging/archives.sh <product> <sources> <work> <release> <version> [rid...]
#   product  the repository of the product, as luxdsp
#   sources  the folder with the clones of the product, of its libraries and of luxdesign side by side
#   work     the folder of the builds and the downloads
#   release  the folder of the release files
#   version  the release version, N.N.N, which is also its tag
#   rid      linux-x64 linux-arm64 osx-x64 osx-arm64 win-x64 win-arm64 freebsd.15-x64
set -euo pipefail
. "$(dirname "${BASH_SOURCE[0]}")/common.sh"

if [ $# -lt 5 ]; then
  echo "usage: $0 <product> <sources> <work> <release> <version> [rid...]" >&2
  exit 2
fi

need bsdtar
sources=$(cd "$2" && pwd)
mkdir -p "$3" "$4"
work=$(cd "$3" && pwd)
release=$(cd "$4" && pwd)
load_product "$sources" "$1"
set_version "$5"
shift 5
[ $# -gt 0 ] || exit 0

prepare_publish "$sources" "$work"
for rid in "$@"; do
  archive="$release/$PRODUCT-$(platform_of "$rid").zip"
  publish_server "$sources" "$work" "$rid" "$work/publish/$rid"
  rm -f "$archive"
  (cd "$work/publish/$rid" && bsdtar --format zip -cf "$archive" -- *)
done
