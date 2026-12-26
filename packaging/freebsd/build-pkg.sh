#!/usr/bin/env bash

# SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
# SPDX-License-Identifier: GPL-3.0-or-later

# Builds the FreeBSD package of a product, <product>-freebsd-x86_64.pkg, with pkg create from
# <product>-freebsd-x86_64.zip in <release>, and writes it there. Runs on FreeBSD 15 with the dependencies of the
# package installed, whose versions go into the manifest.
#
# Usage: packaging/freebsd/build-pkg.sh <product> <sources> <work> <release> <version>
#   product  the repository of the product, as luxdsp
#   sources  the folder with the clones of the product and of luxdesign
#   work     the folder of the package tree
#   release  the folder of the release files
#   version  the release version, N.N.N
set -euo pipefail
. "$(dirname "${BASH_SOURCE[0]}")/../common.sh"

if [ $# -ne 5 ]; then
  echo "usage: $0 <product> <sources> <work> <release> <version>" >&2
  exit 2
fi

need pkg bsdtar gzip
sources=$(cd "$2" && pwd)
mkdir -p "$3"
work=$(cd "$3" && pwd)
release=$(cd "$4" && pwd)
load_product "$sources" "$1"
set_version "$5"
templates="$packaging/freebsd"
export DATA_DIR="/var/db/$PRODUCT" PROGRAM_DIR="/usr/local/$PRODUCT"
archive="$release/$PRODUCT-freebsd-x86_64.zip"
[ -f "$archive" ] || fail "missing $archive"

# The package tree under the prefix /usr/local: the content of the zip in <product>/, its doc/ in share/doc/<product>
# and share/man, the rc.d script and the sample of the environment in etc/.
root="$work/root"
prefix="$root/usr/local"
rm -rf "${work:?}/root" "${work:?}/meta" "${work:?}/out"
mkdir -p "$prefix/$PRODUCT" "$prefix/etc/rc.d" "$prefix/share/doc" "$prefix/share/man/man8" "$work/meta" "$work/out"
bsdtar -xf "$archive" -C "$prefix/$PRODUCT"
mv "$prefix/$PRODUCT/doc" "$prefix/share/doc/$PRODUCT"
# The manual pages of a package are compressed, with no name or time in the header.
gzip -9n < "$prefix/share/doc/$PRODUCT/$PRODUCT.8" > "$prefix/share/man/man8/$PRODUCT.8.gz"
rm "${prefix:?}/share/doc/${PRODUCT:?}/$PRODUCT.8"
fill "$templates/service" > "$prefix/etc/rc.d/$PRODUCT"
service_environment "$templates/environment" > "$prefix/etc/$PRODUCT.env.sample"

# Every file with its path under the prefix; the executables, the rc.d script and the environment readable by the
# group of the product alone carry their owner, group and mode.
owned=$(
  for file in $PRODUCT $PRODUCT_EXECUTABLES; do
    echo "@(root,wheel,0755) $PRODUCT/$file"
  done
  echo "@(root,wheel,0555) etc/rc.d/$PRODUCT"
  echo "@(root,$PRODUCT,0640) etc/$PRODUCT.env.sample"
)
(
  cd "$prefix"
  find . -type f | sed 's:^\./::' | LC_ALL=C sort | grep -vxF "$(echo "$owned" | cut -d ' ' -f 2)"
  echo "$owned"
) > "$work/plist"

# The dependencies with the origin and the version installed on this host.
packages=(icu krb5 libinotify $PRODUCT_FREEBSD_DEPENDS)
DEPENDS=$(pkg query '  "%n": { origin: "%o", version: "%v" }' "${packages[@]}")
export DEPENDS
[ "$(echo "$DEPENDS" | wc -l)" -eq ${#packages[@]} ] || fail "missing dependencies on this host: $DEPENDS"
fill "$templates/manifest.ucl" > "$work/meta/+MANIFEST"
fill "$templates/display" > "$work/meta/+DISPLAY"
fill "$templates/pre-install.sh" > "$work/meta/+PRE_INSTALL"
fill "$templates/post-install.sh" > "$work/meta/+POST_INSTALL"
fill "$templates/pre-deinstall.sh" > "$work/meta/+PRE_DEINSTALL"

pkg create -f tzst -m "$work/meta" -r "$root" -p "$work/plist" -o "$work/out"
mv "$work/out/$PRODUCT-$VERSION.pkg" "$release/$PRODUCT-freebsd-x86_64.pkg"
