#!/usr/bin/env bash

# SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
# SPDX-License-Identifier: GPL-3.0-or-later

# Writes SHA256SUMS in <release>: the checksums of every other file of the folder, the ones built elsewhere and copied
# there included.
#
# Usage: packaging/checksums.sh <release>
set -euo pipefail
. "$(dirname "${BASH_SOURCE[0]}")/common.sh"

if [ $# -ne 1 ]; then
  echo "usage: $0 <release>" >&2
  exit 2
fi

need sha256sum
cd "$1"
sums=$(find . -maxdepth 1 -type f ! -name SHA256SUMS | sed 's:^\./::' | LC_ALL=C sort | xargs sha256sum --)
printf '%s\n' "$sums" > SHA256SUMS
