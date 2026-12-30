# LuxDesign

The design system of [Lux High Precision Audio](https://luxhpa.github.io): the design tokens (colors, type, shapes,
spacing, sizes, frame, elevation and motion), geometry, fonts, icons and web components shared by LuxDroid,
LuxController, LuxDSP and Lux OS. The repository also contains the code the products share to run on a computer: the
server host, the desktop and tray apps, and the packaging scripts.

- `LuxHPA.Design` contains the tokens and the geometry in C#, and the original font and icon files. LuxDroid and
  `LuxHPA.Design.Web` use it directly. The geometry covers the tile, the tapered title, the frame's stem and foot, the
  window size classes, the cover grid, the player's wings and the waveform. The project also contains the list logic:
  row selection (`ListSelection`), row reordering (`RowMove`) and the columns that fit in a table's width
  (`ColumnWidth`).
- `LuxHPA.Design.Web` contains everything shared by the Blazor pages of LuxController, LuxDSP, LuxAdmin and the Lux OS
  installer: components, host document (`HostPage`), style sheet, scripts, web fonts and favicons, with one folder per
  product in `wwwroot/icons`. For music pages, use `LFrame` with a `Foot`: it places the grouped navigation next to the
  stem, the `TrackBar` in the foot, and the page content between them. Build the content with `Shelf`, `MediaList`,
  `LuxTable`, `MasterDetail` and `PanelHost`, which take data and callbacks and scroll in a `ScrollArea`. Users can
  select list items with the mouse or keyboard, drag them onto any element marked with `Drop`, and reorder them by
  dragging or with Alt and the arrow keys. `MoreMenu` provides an item's ⋮ button and context menu, and `SelectionBar`
  the actions for the selected items. Components that server events re-render inherit from `BrowserComponent`, which
  preserves the browser's language and formats. For other cases, use `BrowserCulture`. A host calls `AddLuxPages` and
  cascades a `PageBrand` to its pages. Components used by a single product belong in that product's repository.
- `LuxHPA.Design.Player` maps the `luxapi` music actions and catalog items to their icons (`MusicIcons`), for LuxDroid
  and LuxController.
- `LuxHPA.Design.Web.Player` contains the player components, which use the types and texts from `luxapi`: the signal
  path dialog, the letter index for lists and the LuxDSP selector (`LuxDspField`). A host calls `AddPlayerComponents`
  after `AddLuxPages`.
- `LuxHPA.Web.Hosting` contains the code shared by the web servers: the host builder and page keys (`PageServer`), the
  gate that accepts only requests from the home network (`HomeGate`, `LocalNetworks`), the language cookie, environment
  variables, data files, log file, and shutdown when standard input closes. Server projects import `ServerApp.props`,
  which publishes them as a single file.
- `LuxHPA.Desktop` contains the code shared by the Windows and macOS apps. It runs a product's server as a child
  process, checks that it responds, stops it and saves its log. Projects for apps with a window import
  `DesktopApp.props`, which adds the product's icons from `Assets`. The published app includes the license of every
  package it uses. `Licenses` stores, by version, the licenses of packages that ship without one.
- `LuxHPA.Tray` is the tray app for Windows and macOS. It shows the server's status, opens its web interface and stops
  the server. Product projects import `TrayApp.props` and call `TrayProgram.Run` with a `TrayProduct`.
- `LuxHPA.Design.Generator` generates the Android resources: colors in `values` and `values-night`, page transitions in
  `values` and `interpolator`, and a vector drawable in `drawable` for each icon used. The LuxDroid build runs it, and
  its output is not committed.
- `LuxHPA.Design.Tests` contains the tests, including a check of the color contrast against WCAG 2.1 AA.

## Fonts and icons

- Geist and Geist Mono, variable on the `wght` axis, from [Geist release
  v1.10.0](https://github.com/vercel/geist-font/releases/tag/v1.10.0): `Geist[wght]` and `GeistMono[wght]` as TTF in
  `LuxHPA.Design/Fonts` and as WOFF2 in `LuxHPA.Design.Web/wwwroot/fonts`.
- The icons used by the products, from [Lucide release
  1.93.0](https://github.com/lucide-icons/lucide/releases/tag/1.93.0) (`lucide-icons-1.93.0.zip`), in
  `LuxHPA.Design/Icons/lucide`. `LuxIcons` names each icon after its function.

## Product icons

`brand` contains each product's icon as an SVG file, and the script that draws them. All the products share the L and
add their own symbol to it. Lux itself has the line alone. The script generates the SVG files and every image based on
them: the web and app icons in this repository, the icons in `luxdsp`, `luxdroid`, `luxhpa.github.io` and the
organization profile, and the logo on the `luxos` console. Sizes up to 32 pixels and single-color versions use a
simplified drawing. The script runs on macOS and requires `rsvg-convert` and `magick`. Pass it the folder that contains
the clones:

```sh
node luxdesign/brand/build.mjs .
```

## Packaging

`packaging` contains the scripts that build a product's release files. They support servers with a web interface and,
like LuxPlayer, programs without one. The usage is at the top of each script. The first argument is the product's
repository name, and the second is the folder that contains the clones of the product, its libraries and this
repository:

| Script | Result |
|---|---|
| `archives.sh` | `<product>-<platform>.zip`, or `.tar.gz` |
| `linux/packages.sh` | The deb and rpm packages, from the Linux archives |
| `macos/build-dmg.sh` | The disk images, from the macOS archives |
| `windows/build-msi.ps1` | The installers, from the Windows archives |
| `freebsd/build-pkg.sh` | The FreeBSD package, from its archive |
| `checksums.sh` | `SHA256SUMS` |
| `manual.sh` | The PDF of the given manual page |
| `container.sh` | The program and its documents, in the build stage of the Docker image |

`linux/Dockerfile` is the build image of the Linux archives with native code. It is based on Debian bullseye, so the
native libraries run with the glibc of bullseye or later. The `dotnet-c` stage has the .NET SDK, a C compiler and the
tools of the scripts, and the `dotnet-rust` stage adds Rust and the ALSA headers:

```sh
docker build --target dotnet-c -t lux-build-c luxdesign/packaging/linux
```

Each product's repository must contain `docs/<product>.8` and `.pdf`, `LICENSE`, the service variables in
`deploy/service.env`, where `@DATA_DIR@` and `@PROGRAM_DIR@` stand for the platform's folders, and the descriptor
`deploy/product.env`. The descriptor must define every variable below, with an empty value if it does not apply. A
product without an app or a web interface can omit the related variables:

| Name | Value |
|---|---|
| `PRODUCT` | The server name, used for the packages, the service, its user and its folders |
| `PRODUCT_NAME` | The display name |
| `PRODUCT_PORT` | The web interface port |
| `PRODUCT_SUMMARY`, `PRODUCT_DESCRIPTION` | The texts for the Linux and FreeBSD packages. In the description, `@SOUND_SYSTEM@` becomes ALSA or OSS |
| `PRODUCT_INTERFACE` | `yes` for a server with a web interface, which includes its files, fonts and icons, and requires OpenSSL and ICU |
| `PRODUCT_COMMAND` | `yes` for a program that the Linux and FreeBSD packages also install as a command |
| `PRODUCT_MANUAL` | The manual page section |
| `PRODUCT_NETWORK_USE` | The reason shown when macOS asks for local network access |
| `PRODUCT_SERVER`, `PRODUCT_APP` | The server project and the Windows and macOS app project, relative to the repository |
| `PRODUCT_LIBRARIES` | The repositories they reference |
| `PRODUCT_X64` | How the archive names refer to 64-bit Intel processors, `x86_64` or `x64` |
| `PRODUCT_FOLDER` | `yes` for archives that contain a folder named after the product, in `.tar.gz` format except on Windows |
| `PRODUCT_EXECUTABLES` | The executables next to the server |
| `PRODUCT_GLIBC` | The oldest supported glibc version |
| `PRODUCT_DEB_DEPENDS`, `PRODUCT_RPM_DEPENDS` | The packages required in addition to those of .NET, one per line |
| `PRODUCT_FREEBSD_DEPENDS` | The same for FreeBSD, separated by spaces |
| `PRODUCT_WINDOWS_ID` | The prefix of the installer identifiers |
| `PRODUCT_WINDOWS_UPGRADE_CODE` | The upgrade code of the installer. It must never change |
| `PRODUCT_WINDOWS_ALL_PORTS` | `yes` for a server that also listens on ports it chooses while it runs. The installer opens every TCP and UDP port to that program alone |

If a product ships additional files next to its server, add `deploy/extras.sh` with the functions it needs:
`prepare_extras <work>` runs once, `add_options <rid>` adds publish options for a platform to `options`, and `add_extras
<work> <rid> <publish>` adds files to the published folder. Describe these files for the packages in
`deploy/linux/copyright`, `deploy/linux/lintian-overrides` and `deploy/linux/rpmlintrc`. LuxDSP adds a program,
LuxController adds its player's native library on Windows and macOS, and LuxPlayer adds its native library, its service
files and the .NET licenses.

If a product needs a different service, add templates to `deploy/linux/templates` and `deploy/freebsd/templates`. They
replace the templates with the same name in `packaging/linux` and `packaging/freebsd`. The Linux templates can include a
`changelog.yml`, which `fields.yaml` can refer to. LuxPlayer uses its own templates.

For a product that is part of a larger repository and ships only as a Docker image, such as LuxAdmin, put a descriptor
in its folder with `PRODUCT`, `PRODUCT_INTERFACE`, `PRODUCT_SERVER`, `PRODUCT_LIBRARIES` and `PRODUCT_EXECUTABLES`. If
there is no `docs` folder, the image includes the licenses of .NET, the fonts and the icons.

## Build

`LuxHPA.Design` depends only on the .NET runtime. `LuxHPA.Desktop` and `LuxHPA.Tray` depend on Avalonia.
`LuxHPA.Design.Player`, `LuxHPA.Design.Web.Player` and `LuxHPA.Web.Hosting` reference `luxapi` by relative path, and
`luxcontroller`, `luxdroid`, `luxdsp` and `luxos` reference this repository in the same way, so clone the repositories
side by side. The build requires the .NET 10 SDK.

```sh
for repo in luxdesign luxapi; do git clone https://github.com/LuxHPA/$repo.git; done
dotnet build luxdesign/LuxDesign.slnx -c Release
dotnet test luxdesign/LuxDesign.slnx
```

## License

GPL-3.0-or-later, see [LICENSE](LICENSE). Geist and Geist Mono are licensed under the SIL Open Font License 1.1
(`LuxHPA.Design/Fonts/OFL.txt`). The Lucide icons are licensed under the ISC License, and the icons derived from Feather
under the MIT License (`LuxHPA.Design/Icons/lucide/LICENSE`).
