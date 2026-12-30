# SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
# SPDX-License-Identifier: GPL-3.0-or-later

# Build image of the Linux archives with native code, for linux/amd64 and linux/arm64: Debian bullseye, so the native
# libraries ask for the glibc of bullseye, with the .NET SDK of the Microsoft image. The deploy/package.sh of a product
# runs inside it, with the sources mounted, in the stage it names.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS dotnet

# The .NET SDK, the C compiler and the tools of the packaging scripts
FROM debian:bullseye AS dotnet-c
ENV DEBIAN_FRONTEND=noninteractive
# Bullseye and its security updates are served by the Debian archive.
RUN printf '%s\n' 'deb http://archive.debian.org/debian bullseye main' \
    'deb http://archive.debian.org/debian-security bullseye-security main' > /etc/apt/sources.list
RUN apt-get update && apt-get install -y --no-install-recommends \
    build-essential curl ca-certificates libarchive-tools \
    libgssapi-krb5-2 libicu67 libssl1.1 zlib1g \
    && rm -rf /var/lib/apt/lists/*
ENV DOTNET_ROOT=/usr/share/dotnet DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1 PATH=/usr/share/dotnet:$PATH
COPY --from=dotnet /usr/share/dotnet /usr/share/dotnet
WORKDIR /work

# With Rust from rustup and the ALSA headers, for the output library of LuxPlayer
FROM dotnet-c AS dotnet-rust
ARG RUST_TOOLCHAIN=1.100.0
RUN apt-get update && apt-get install -y --no-install-recommends pkg-config libasound2-dev \
    && rm -rf /var/lib/apt/lists/*
ENV RUSTUP_HOME=/opt/rustup CARGO_HOME=/opt/cargo PATH=/opt/cargo/bin:$PATH
RUN curl -fsSL https://sh.rustup.rs | sh -s -- -y -q --no-modify-path --profile minimal \
    --default-toolchain "$RUST_TOOLCHAIN"
