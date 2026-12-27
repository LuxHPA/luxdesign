# SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
# SPDX-License-Identifier: GPL-3.0-or-later

# What the packaging scripts share, sourced by them in bash: the descriptor of the product, the names of the platforms,
# the publish of the server and the templates. The descriptor, deploy/product.env in the repository of the product, is
# described in the README of this repository.

packaging=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)

# Prints why a script cannot go on, and ends it.
# fail <message>
fail() {
  echo "$1" >&2
  exit 1
}

# Ends the script when one of the commands is missing.
# need <command>...
need() {
  local tool
  for tool in "$@"; do
    command -v "$tool" >/dev/null || fail "missing: $tool"
  done
}

# Reads the descriptor of the product into variables that the templates find in the environment, and sets $repo, the
# clone of the product, or the folder of a product that is a part of a repository.
# load_product <sources> <product>
load_product() {
  repo=$1/$2
  [ -f "$repo/deploy/product.env" ] || fail "missing: $repo/deploy/product.env"
  set -a
  # shellcheck source=/dev/null
  . "$repo/deploy/product.env"
  set +a
}

# Checks the release version and leaves it to the templates.
# set_version <version>
set_version() {
  [[ "$1" =~ ^[0-9]+\.[0-9]+\.[0-9]+$ ]] || fail "version must be N.N.N: $1"
  export VERSION=$1
}

# The name of a platform in the release files; $PRODUCT_X64 is the one of the Intel processors.
# platform_of <rid>
platform_of() {
  case "$1" in
    linux-x64)      echo "linux-$PRODUCT_X64" ;;
    linux-arm64)    echo linux-arm64 ;;
    osx-x64)        echo "macos-$PRODUCT_X64" ;;
    osx-arm64)      echo macos-arm64 ;;
    win-x64)        echo "windows-$PRODUCT_X64" ;;
    win-arm64)      echo windows-arm64 ;;
    freebsd.15-x64) echo "freebsd-$PRODUCT_X64" ;;
    *) fail "unknown runtime identifier: $1" ;;
  esac
}

# The name of the archive of a platform: a zip, or a tar.gz for a product whose archives hold a folder, except on
# Windows.
# archive_of <rid>
archive_of() {
  local extension=zip
  [ -z "$PRODUCT_FOLDER" ] || [[ "$1" = win-* ]] || extension=tar.gz
  echo "$PRODUCT-$(platform_of "$1").$extension"
}

# Puts the templates of a platform in the folder $templates, those of deploy/<platform>/templates of the product in
# place of the ones of this repository with the same name.
# load_templates <platform> <folder>
load_templates() {
  templates=$2
  rm -rf "$templates"
  mkdir -p "$templates"
  cp "$packaging/$1"/* "$templates/"
  if [ -d "$repo/deploy/$1/templates" ]; then
    cp "$repo/deploy/$1/templates"/* "$templates/"
  fi
}

# Prints a template with every @NAME@ replaced by the variable NAME of the environment. A line with a name alone keeps
# its indentation on each line of the value, and goes when the value is empty.
# fill <template>, - for the standard input
fill() {
  awk '
    function value(name) {
      if (!(name in ENVIRON)) {
        print FILENAME ": " name " is not set" > "/dev/stderr"
        exit failed = 1
      }
      return ENVIRON[name]
    }
    /^[ \t]*@[A-Z_]+@$/ {
      match($0, /@/)
      indentation = substr($0, 1, RSTART - 1)
      text = value(substr($0, RSTART + 1, length($0) - RSTART - 1))
      if (text != "") {
        count = split(text, lines, "\n")
        for (i = 1; i <= count; i++)
          print (lines[i] == "" ? "" : indentation lines[i])
      }
      next
    }
    {
      line = $0
      done = ""
      while (match(line, /@[A-Z_]+@/)) {
        done = done substr(line, 1, RSTART - 1) value(substr(line, RSTART + 1, RLENGTH - 2))
        line = substr(line, RSTART + RLENGTH)
      }
      print done line
    }
    END { exit failed }' "$1"
}

# Calls a function of deploy/extras.sh, for a product that has it.
# call_extra <function> <argument>...
call_extra() {
  if declare -F "$1" >/dev/null; then
    "$@"
  fi
}

# Leaves a fragment of the product to the templates, empty when the product has none.
# load_fragment <name> <file>
load_fragment() {
  if [ -f "$2" ]; then
    export "$1=$(cat "$2")"
  else
    export "$1="
  fi
}

# Leaves the description of the product to the templates, with the name of the sound system of the platform.
# describe <sound system>
describe() {
  PRODUCT_DESCRIPTION=$(printf '%s\n' "$PRODUCT_DESCRIPTION" | SOUND_SYSTEM=$1 fill -)
}

# Prints the environment of the service: the heading of the platform, then the variables of the product.
# service_environment <heading>
service_environment() {
  fill "$1"
  echo
  fill "$repo/deploy/service.env"
}

# Finds the .NET SDK, and in it the license and the notices of the runtime. They are LICENSE.txt and ThirdPartyNotices.txt
# in the Microsoft SDK, LICENSE.TXT and THIRD-PARTY-NOTICES.TXT in the SDK built from source, as the FreeBSD ports build
# it.
find_dotnet() {
  dotnet_root=$(dirname "$(readlink -f "$(command -v dotnet)")")
  dotnet_license=$(find "$dotnet_root" -maxdepth 1 -iname LICENSE.txt | head -n 1)
  dotnet_notices=$(find "$dotnet_root" -maxdepth 1 \( -iname ThirdPartyNotices.txt -o -iname THIRD-PARTY-NOTICES.TXT \) | head -n 1)
  [ -n "$dotnet_license" ] && [ -n "$dotnet_notices" ] || fail "missing: the license and notices of .NET in $dotnet_root"
}

# Puts the licenses of what every server with an interface carries in a folder: the .NET runtime inside the executable,
# with the files found by find_dotnet, the Geist fonts and the Lucide icons of the interface.
# add_licenses <sources> <folder>
add_licenses() {
  local sources=$1 licenses=$2
  mkdir -p "$licenses/dotnet" "$licenses/geist" "$licenses/lucide"
  cp "$dotnet_license" "$licenses/dotnet/LICENSE.txt"
  cp "$dotnet_notices" "$licenses/dotnet/ThirdPartyNotices.txt"
  cp "$sources/luxdesign/LuxHPA.Design/Fonts/OFL.txt" "$licenses/geist/"
  cp "$sources/luxdesign/LuxHPA.Design/Icons/lucide/LICENSE" "$licenses/lucide/"
}

# Checks what the publish of the server reads: the repositories, the documents of a product with a docs folder, whose PDF
# is kept in the repository, the license and the notices of .NET. Then prepares what the product adds to the server.
# prepare_publish <sources> <work>
prepare_publish() {
  local library document
  need dotnet
  for library in $PRODUCT_LIBRARIES; do
    [ -d "$1/$library" ] || fail "missing repository in $1: $library"
  done
  if [ -d "$repo/docs" ]; then
    for document in "docs/$PRODUCT.$PRODUCT_MANUAL" "docs/$PRODUCT.pdf" LICENSE; do
      [ -f "$repo/$document" ] || fail "missing: $repo/$document"
    done
  fi
  find_dotnet
  if [ -f "$repo/deploy/extras.sh" ]; then
    # shellcheck source=/dev/null
    . "$repo/deploy/extras.sh"
  fi
  call_extra prepare_extras "$2"
}

# Publishes the server self-contained with the version, and puts what goes with it in the same folder: the executables
# the product adds, on FreeBSD the libunwind libraries, and doc/ with the documents of the product and the licenses. A
# product without an interface adds the licenses of .NET itself.
# publish_server <sources> <work> <rid> <folder>
publish_server() {
  local sources=$1 work=$2 rid=$3 publish=$4 licenses=$4/doc/licenses
  local suffix='' options=() templates executable
  [[ "$rid" != win-* ]] || suffix=.exe
  rm -rf "$publish"
  # The .NET host of the FreeBSD ports links libunwind.so.11 of devel/libunwind-devel, which the quarterly packages
  # lack: the publish bundles the server into a copy of the single-file host with RUNPATH $ORIGIN, set by patchelf,
  # and the two libraries of the build host go next to the executable.
  if [ "$rid" = freebsd.15-x64 ]; then
    need patchelf
    templates=("$dotnet_root/packs/Microsoft.NETCore.App.Host.$rid"/*/runtimes/$rid/native/singlefilehost)
    [ ${#templates[@]} -eq 1 ] && [ -f "${templates[0]}" ] || fail "expected one single-file host: ${templates[*]}"
    mkdir -p "$work/host"
    cp "${templates[0]}" "$work/host/singlefilehost"
    patchelf --set-rpath '$ORIGIN' "$work/host/singlefilehost"
    options=(-p:SingleFileHostSourcePath="$work/host/singlefilehost")
  fi
  call_extra add_options "$rid"
  # The symbols go inside the assemblies of every project, so the executable keeps the line numbers of its
  # stack traces and no symbol file sits next to it.
  dotnet publish "$repo/$PRODUCT_SERVER" -c Release -r "$rid" --self-contained \
    -p:Version="$VERSION" -p:DebugType=embedded ${options[@]+"${options[@]}"} --artifacts-path "$work/artifacts" -o "$publish"

  [ -z "$PRODUCT_INTERFACE" ] || add_licenses "$sources" "$licenses"
  if [ -d "$repo/docs" ]; then
    mkdir -p "$licenses/$PRODUCT"
    cp "$repo/docs/$PRODUCT.$PRODUCT_MANUAL" "$repo/docs/$PRODUCT.pdf" "$publish/doc/"
    cp "$repo/LICENSE" "$licenses/$PRODUCT/"
  fi
  if [ "$rid" = freebsd.15-x64 ]; then
    cp -L /usr/local/lib/libunwind.so.11 /usr/local/lib/libunwind-x86_64.so.11 "$publish/"
    mkdir -p "$licenses/libunwind"
    cp "/usr/local/share/licenses/libunwind-devel-$(pkg query %v libunwind-devel)/MIT" "$licenses/libunwind/LICENSE"
  fi
  call_extra add_extras "$work" "$rid" "$publish"

  # Files 0644 and folders 0755, whatever the packages of the interface carried; the executables 0755.
  if [ -n "$PRODUCT_INTERFACE" ]; then
    find "$publish" -type d -exec chmod 0755 {} +
    find "$publish" -type f -exec chmod 0644 {} +
    for executable in $PRODUCT $PRODUCT_EXECUTABLES; do
      chmod 0755 "$publish/$executable$suffix"
    done
  fi
}
