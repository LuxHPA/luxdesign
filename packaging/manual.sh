#!/usr/bin/env bash

# SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
# SPDX-License-Identifier: GPL-3.0-or-later

# Renders a man page of a repository, docs/<page>, into its PDF next to it, with groff's pdfroff, the command sox_ng2
# uses for its manuals. Needs groff and Ghostscript.
#
# Usage: packaging/manual.sh <repository> <page>
#   repository  the folder of the clone, as ../luxdsp
#   page        the file of the page, as luxdsp.8
set -euo pipefail
. "$(dirname "${BASH_SOURCE[0]}")/common.sh"

if [ $# -ne 2 ]; then
  echo "usage: $0 <repository> <page>" >&2
  exit 2
fi

need pdfroff
page="$1/docs/$2"
# -t runs tbl; A4 for the page layout (-dpaper) and for the PostScript driver (-P-pa4)
pdfroff -t -man --no-toc-relocation -dpaper=a4 -P-pa4 -Tps "$page" > "${page%.*}.pdf"
