#!/usr/bin/env bash

# SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
# SPDX-License-Identifier: GPL-3.0-or-later

# Publishes the server of a product inside the build stage of its Docker image: the files of the program in /out, the
# documents and the licenses in /doc.
#
# Usage: packaging/container.sh <product> <sources> <architecture> <version>
#   product       the repository of the product, as luxdsp, or its folder in a repository, as luxos/panel
#   sources       the folder with the clones of the product, of its libraries and of luxdesign side by side
#   architecture  amd64 or arm64, the TARGETARCH of Docker
#   version       the release version, N.N.N
set -euo pipefail
. "$(dirname "${BASH_SOURCE[0]}")/common.sh"

if [ $# -ne 4 ]; then
  echo "usage: $0 <product> <sources> <architecture> <version>" >&2
  exit 2
fi

case "$3" in
  amd64) rid=linux-x64 ;;
  arm64) rid=linux-arm64 ;;
  *) fail "unknown architecture: $3" ;;
esac
load_product "$2" "$1"
set_version "$4"
mkdir -p /work
prepare_publish "$2" /work
publish_server "$2" /work "$rid" /out
mv /out/doc /doc
