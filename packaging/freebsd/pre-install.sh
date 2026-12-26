#!/bin/sh

# SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
# SPDX-License-Identifier: GPL-3.0-or-later

# Creates the user and group @PRODUCT_NAME@ runs as and its data folder, before the files that belong to the group are
# unpacked. An existing user, group or folder stays as it is.
set -eu

if ! pw groupshow @PRODUCT@ >/dev/null 2>&1; then
  pw groupadd @PRODUCT@
fi
if ! pw usershow @PRODUCT@ >/dev/null 2>&1; then
  pw useradd @PRODUCT@ -g @PRODUCT@ -d /var/db/@PRODUCT@ -s /usr/sbin/nologin -c "@PRODUCT_NAME@ server"
fi
if [ ! -d /var/db/@PRODUCT@ ]; then
  install -d -o @PRODUCT@ -g @PRODUCT@ -m 0750 /var/db/@PRODUCT@
fi
