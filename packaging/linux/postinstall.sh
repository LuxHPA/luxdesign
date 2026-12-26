#!/bin/sh

# SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
# SPDX-License-Identifier: GPL-3.0-or-later

# Creates the data folder, then enables and starts the service, or restarts it after an upgrade. Without systemd
# running, as in a container, the service is left to the next boot.
set -eu

install -d -o @PRODUCT@ -g @PRODUCT@ -m 0750 /var/lib/@PRODUCT@

if [ -d /run/systemd/system ]; then
  systemctl daemon-reload
  systemctl enable @PRODUCT@.service
  systemctl restart @PRODUCT@.service
fi
