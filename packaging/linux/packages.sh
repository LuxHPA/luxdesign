#!/usr/bin/env bash

# SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
# SPDX-License-Identifier: GPL-3.0-or-later

# Builds the deb and rpm packages of a product with nFPM from its two Linux archives in <release>, and writes them
# there: <product>-amd64.deb, <product>-arm64.deb, <product>-x86_64.rpm, <product>-aarch64.rpm. The rpmlint filters of
# the packages go in <work>/<platform>/<product>.rpmlintrc.
#
# Usage: packaging/linux/packages.sh <product> <sources> <work> <release> <version>
#   product  the repository of the product, as luxdsp
#   sources  the folder with the clones of the product and of luxdesign
#   work     the folder of the extracted archives
#   release  the folder of the release files
#   version  the release version, N.N.N
set -euo pipefail
. "$(dirname "${BASH_SOURCE[0]}")/../common.sh"

if [ $# -ne 5 ]; then
  echo "usage: $0 <product> <sources> <work> <release> <version>" >&2
  exit 2
fi

need nfpm gzip
sources=$(cd "$2" && pwd)
mkdir -p "$3"
work=$(cd "$3" && pwd)
release=$(cd "$4" && pwd)
load_product "$sources" "$1"
set_version "$5"
load_templates linux "$work/templates"
describe ALSA
export DATA_DIR="/var/lib/$PRODUCT" PROGRAM_DIR="/opt/$PRODUCT"
load_fragment COPYRIGHT "$repo/deploy/linux/copyright"
load_fragment LINTIAN_OVERRIDES "$repo/deploy/linux/lintian-overrides"
load_fragment RPMLINT_FILTERS "$repo/deploy/linux/rpmlintrc"

# The dependencies of the descriptor, one per line, as items of a YAML list.
DEB_DEPENDS=$(printf '%s' "$PRODUCT_DEB_DEPENDS" | sed 's/^/- /')
RPM_DEPENDS=$(printf '%s' "$PRODUCT_RPM_DEPENDS" | sed 's/^/- /')
export DEB_DEPENDS RPM_DEPENDS

# The entry of a file in the contents of nFPM.
# entry <source> <destination> <mode> [line...]
entry() {
  printf '%s\n' "- src: $1" "  dst: $2" "  file_info:" "    mode: $3"
  shift 3
  [ $# -eq 0 ] || printf '  %s\n' "$@"
}

# The entries of a document: a plain file in the deb and a documentation file in the rpm; nFPM leaves the files of type
# doc out of a deb.
# document <source> <destination>
document() {
  entry "$1" "$2" 0644 "packager: deb"
  entry "$1" "$2" 0644 "type: doc" "packager: rpm"
}

# One archive per architecture: its runtime identifier, the nFPM architecture, and the deb and rpm names of the
# architecture.
for arch in "linux-x64 amd64 amd64 x86_64" "linux-arm64 arm64 arm64 aarch64"; do
  read -r rid nfpm_arch deb_arch rpm_arch <<<"$arch"
  platform=$(platform_of "$rid")
  archive="$release/$(archive_of "$rid")"
  [ -f "$archive" ] || fail "missing $archive"

  export PACKAGE_WORK="$work/$platform" PACKAGE_ARCH=$nfpm_arch
  export PACKAGE_ROOT="$PACKAGE_WORK/$PRODUCT"
  rm -rf "$PACKAGE_WORK"
  mkdir -p "$PACKAGE_ROOT"
  case "$archive" in
    *.zip) need unzip; unzip -q "$archive" -d "$PACKAGE_ROOT" ;;
    *)     need tar; tar -xzf "$archive" -C "$PACKAGE_WORK" ;;
  esac
  # The manual pages of a package are compressed, with no name or time in the header.
  manual=$PRODUCT.$PRODUCT_MANUAL
  gzip -9n < "$PACKAGE_ROOT/doc/$manual" > "$PACKAGE_WORK/$manual.gz"

  EXECUTABLES=$(for file in $PRODUCT $PRODUCT_EXECUTABLES; do
    entry "$PACKAGE_ROOT/$file" "/opt/$PRODUCT/$file" 0755
  done)
  COMMAND=
  if [ -n "$PRODUCT_COMMAND" ]; then
    COMMAND=$(printf '%s\n' "- src: /opt/$PRODUCT/$PRODUCT" "  dst: /usr/bin/$PRODUCT" "  type: symlink")
  fi
  DOCUMENTS=$(
    document "$PACKAGE_WORK/$manual.gz" "/usr/share/man/man$PRODUCT_MANUAL/$manual.gz"
    document "$PACKAGE_ROOT/doc/$PRODUCT.pdf" "/usr/share/doc/$PRODUCT/$PRODUCT.pdf"
    cd "$PACKAGE_ROOT/doc"
    find licenses -type f | LC_ALL=C sort | while read -r file; do
      document "$PACKAGE_ROOT/doc/$file" "/usr/share/doc/$PRODUCT/$file"
    done
  )
  FIELDS=$(fill "$templates/fields.yaml")
  CONTENTS=$(fill "$templates/contents.yaml")
  export EXECUTABLES COMMAND DOCUMENTS FIELDS CONTENTS

  if [ -f "$repo/deploy/service.env" ]; then
    service_environment "$templates/environment" > "$PACKAGE_WORK/environment"
  fi
  if [ -f "$templates/changelog.yml" ]; then
    DATE=$(date -u +%Y-%m-%dT%H:%M:%SZ) fill "$templates/changelog.yml" > "$PACKAGE_WORK/changelog.yml"
  fi
  for template in service copyright lintian-overrides preinstall.sh postinstall.sh preremove.sh postremove.sh nfpm.yaml; do
    fill "$templates/$template" > "$PACKAGE_WORK/$template"
  done
  fill "$templates/rpmlintrc" > "$PACKAGE_WORK/$PRODUCT.rpmlintrc"
  nfpm package --config "$PACKAGE_WORK/nfpm.yaml" --packager deb --target "$release/$PRODUCT-$deb_arch.deb"
  nfpm package --config "$PACKAGE_WORK/nfpm.yaml" --packager rpm --target "$release/$PRODUCT-$rpm_arch.rpm"
done
