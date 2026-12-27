#!/usr/bin/env bash

# SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
# SPDX-License-Identifier: GPL-3.0-or-later

# Builds the FreeBSD package of a product, <product>-<platform>.pkg, with pkg create from its FreeBSD archive in
# <release>, and writes it there. Runs on FreeBSD 15 with the dependencies of the package installed, whose versions go
# into the manifest.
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
load_templates freebsd "$work/templates"
describe OSS
export DATA_DIR="/var/db/$PRODUCT" PROGRAM_DIR="/usr/local/$PRODUCT"
platform=$(platform_of freebsd.15-x64)
archive="$release/$(archive_of freebsd.15-x64)"
[ -f "$archive" ] || fail "missing $archive"

# The package tree under the prefix /usr/local: the content of the archive in <product>/ without its service/, its doc/
# in share/doc/<product> and share/man, the command in bin/, the rc.d script and the sample of the environment in etc/.
root="$work/root"
prefix="$root/usr/local"
rm -rf "${work:?}/root" "${work:?}/meta" "${work:?}/out"
mkdir -p "$prefix/$PRODUCT" "$prefix/etc/rc.d" "$prefix/share/doc" "$prefix/share/man/man$PRODUCT_MANUAL" "$work/meta" "$work/out"
bsdtar -xf "$archive" -C "$prefix/$PRODUCT" ${PRODUCT_FOLDER:+--strip-components 1}
rm -rf "${prefix:?}/${PRODUCT:?}/service"
mv "$prefix/$PRODUCT/doc" "$prefix/share/doc/$PRODUCT"
# The manual pages of a package are compressed, with no name or time in the header.
manual=$PRODUCT.$PRODUCT_MANUAL
gzip -9n < "$prefix/share/doc/$PRODUCT/$manual" > "$prefix/share/man/man$PRODUCT_MANUAL/$manual.gz"
rm "${prefix:?}/share/doc/${PRODUCT:?}/$manual"
if [ -n "$PRODUCT_COMMAND" ]; then
  mkdir "$prefix/bin"
  ln -s "../$PRODUCT/$PRODUCT" "$prefix/bin/$PRODUCT"
fi
fill "$templates/service" > "$prefix/etc/rc.d/$PRODUCT"

# The files of the program folder with the mode of an executable: the program and the executables the product names, or,
# without an interface, all of them, the program and its libraries.
if [ -n "$PRODUCT_INTERFACE" ]; then
  programs=$(printf '%s\n' $PRODUCT $PRODUCT_EXECUTABLES)
else
  programs=$(cd "$prefix/$PRODUCT" && find . -type f | sed 's:^\./::' | LC_ALL=C sort)
fi
# Every file and link with its path under the prefix; the executables, the rc.d script and the environment readable by
# the group of the product alone carry their owner, group and mode.
owned=$(
  echo "$programs" | sed "s:^:@(root,wheel,0755) $PRODUCT/:"
  echo "@(root,wheel,0555) etc/rc.d/$PRODUCT"
)
if [ -f "$repo/deploy/service.env" ]; then
  service_environment "$templates/environment" > "$prefix/etc/$PRODUCT.env.sample"
  fill "$templates/post-install.sh" > "$work/meta/+POST_INSTALL"
  owned+=$'\n'"@(root,$PRODUCT,0640) etc/$PRODUCT.env.sample"
fi
(
  cd "$prefix"
  find . \( -type f -o -type l \) | sed 's:^\./::' | LC_ALL=C sort | grep -vxF "$(echo "$owned" | cut -d ' ' -f 2)"
  echo "$owned"
) > "$work/plist"

# The dependencies with the origin and the version installed on this host.
packages=(${PRODUCT_INTERFACE:+icu} krb5 libinotify $PRODUCT_FREEBSD_DEPENDS)
DEPENDS=$(pkg query '  "%n": { origin: "%o", version: "%v" }' "${packages[@]}")
export DEPENDS
[ "$(echo "$DEPENDS" | wc -l)" -eq ${#packages[@]} ] || fail "missing dependencies on this host: $DEPENDS"
fill "$templates/manifest.ucl" > "$work/meta/+MANIFEST"
fill "$templates/display" > "$work/meta/+DISPLAY"
fill "$templates/pre-install.sh" > "$work/meta/+PRE_INSTALL"
fill "$templates/pre-deinstall.sh" > "$work/meta/+PRE_DEINSTALL"

pkg create -f tzst -m "$work/meta" -r "$root" -p "$work/plist" -o "$work/out"
mv "$work/out/$PRODUCT-$VERSION.pkg" "$release/$PRODUCT-$platform.pkg"
