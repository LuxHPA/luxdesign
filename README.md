# LuxDesign

The design system of [Lux High Precision Audio](https://luxhpa.github.io): the tokens (colours, type, shapes, spacing,
sizes, frame, elevation, motion), the geometry, the fonts and the icons, and the components
of the web pages, shared by the LuxDroid app, LuxController and the interfaces of LuxDSP and Lux OS. With them, what the products
share to reach a computer: the tray app and the scripts of the packages.

- `LuxHPA.Design` holds the tokens and the geometry as C#, and the original font and icon files.
  LuxDroid and `LuxHPA.Design.Web` read it directly. The geometry covers the tile, the tapered
  title, the shoulder of the stem and its bend into the foot, the window classes, the grid of covers, the
  wings of the player, and the waveform:
  the measures of its bars, their height from the envelope and their placement behind the cursor,
  with the thread where a bar is missing. Beside it, the rules of a list: which rows are selected
  (`ListSelection`), where moved rows go (`RowMove`), and the columns a table shows in its width
  (`ColumnWidth`).
- `LuxHPA.Design.Web` holds what the Blazor pages of LuxController, LuxDSP, the Lux OS panel and the Lux OS
  installer share: the components, the document that hosts the pages (`HostPage`), the style sheet, the
  scripts, the web fonts and the icons of the browser tab, one folder per product in `wwwroot/icons`. `LFrame` with a `Foot` is the frame of the
  music pages: the navigation in groups beside the stem, the `TrackBar` in the foot, and between them
  pages of shelves, grids, tables and lists (`Shelf`, `MediaList`, `LuxTable`, `MasterDetail`,
  `PanelHost`) whose parts scroll in a `ScrollArea`; they take data and callbacks. The items of a
  list are selected with the mouse and the keyboard, dragged onto what names itself with `Drop`, and
  moved in a list that can be reordered by dragging or with Alt and the arrows;
  `MoreMenu` is the ⋮ of an item and its context menu, and `SelectionBar` the actions of the
  selected ones. A component drawn again by an event of the server inherits `BrowserComponent`, which
  keeps the language and the formats of its browser; elsewhere `BrowserCulture` does. A host registers it with `AddLuxPages`
  and cascades a `PageBrand` to its pages. A component of a single product lives in the repository of
  that product.
- `LuxHPA.Design.Player` gives the actions on the music and the items of a catalog, which are types of
  `luxapi`, their icons (`MusicIcons`), for LuxDroid and LuxController.
- `LuxHPA.Design.Web.Player` holds the components that show a player of LuxDSP, with the types and the
  texts of `luxapi`: the dialog of the signal path, the letter index of a list, and the choice of the
  LuxDSP to use (`LuxDspField`). A host registers it with `AddPlayerComponents`, after `AddLuxPages`.
- `LuxHPA.Web.Hosting` holds what the servers of the pages share: the builder of the host and the keys of its pages
  (`PageServer`), the gate that takes only the
  requests of the home network (`HomeGate`, `LocalNetworks`), the language kept in a cookie, the
  environment variables, the data files, the log file and the stop with the standard input. The project of
  a server imports `ServerApp.props`, which publishes it as a single file.
- `LuxHPA.Desktop` holds what the apps of Windows and macOS share: it runs the server of a product as a child process,
  checks that it answers, stops it, and keeps its log. The project of an app with a window imports `DesktopApp.props`,
  which gives it the icons of the product it names, those of its folder of `Assets`. The publish holds the license of each package it carries;
  `Licenses` keeps, by version, those of the packages that ship without one.
- `LuxHPA.Tray` is the tray app of Windows and macOS: it shows the status of the server, opens its interface and stops
  it. The project of a product imports `TrayApp.props` and calls `TrayProgram.Run` with a `TrayProduct`.
- `LuxHPA.Design.Generator` writes the Android resources from it: the colours Android draws with in
  `values` and `values-night`, the motion of a page in `values` and `interpolator`, and a vector
  drawable for each icon in use in `drawable`. The LuxDroid build runs it; nothing it writes is
  committed.
- `LuxHPA.Design.Tests` checks the contrast of the colours against WCAG 2.1 AA, the bars of the
  waveform cut at the cursor (`WaveformBarsTests`), their placement with the thread
  (`WaveformTrackTests`), the columns of the grid of covers (`CoverGridTests`) and of a table
  (`ColumnWidthTests`), the selection and the reordering of a list (`ListSelectionTests`,
  `RowMoveTests`), the culture of a page drawn by the server (`BrowserComponentTests`), the choice of
  the LuxDSP (`LuxDspChoiceTests`), the requests the gate takes (`HomeGateTests`) and the data files
  (`DataFileTests`).

## Fonts and icons

- Geist and Geist Mono, variable on the `wght` axis, from the
  [Geist release v1.10.0](https://github.com/vercel/geist-font/releases/tag/v1.10.0):
  `Geist[wght]` and `GeistMono[wght]` as TTF in `LuxHPA.Design/Fonts` and as WOFF2 in
  `LuxHPA.Design.Web/wwwroot/fonts`.
- The icons in use, from the [Lucide release 1.93.0](https://github.com/lucide-icons/lucide/releases/tag/1.93.0)
  (`lucide-icons-1.93.0.zip`), in `LuxHPA.Design/Icons/lucide`. `LuxIcons` names each by the
  function it shows.

## Icons of the products

`brand` holds the icon of each product as SVG and the script that draws it. The products share the L; the sign that
closes it is theirs, and plain Lux has the line alone. The script writes the SVGs and every picture made from them: the
icons of the web pages and of the apps in this repository, those of `luxdsp`, `luxdroid`, `luxhpa.github.io` and of the
profile of the organization in theirs, and the mark that the console of `luxos` draws. Up to 32 pixels, and in one colour, the pictures have a simpler drawing. It
runs on macOS with `rsvg-convert` and `magick`, and takes the folders that hold the clones:

```sh
node luxdesign/brand/build.mjs .
```

## Packaging

`packaging` holds the scripts that build the release files of a product, a server with an interface or, as LuxPlayer, a
program without one, each with its usage at its top. They take the name of the repository of the product, then the folder with the clones of the product,
of its libraries and of this repository side by side:

| Script | Result |
|---|---|
| `archives.sh` | `<product>-<platform>.zip`, or `.tar.gz` |
| `linux/packages.sh` | the deb and rpm packages, from the Linux archives |
| `macos/build-dmg.sh` | the disk images, from the macOS archives |
| `windows/build-msi.ps1` | the installers, from the Windows archives |
| `freebsd/build-pkg.sh` | the FreeBSD package, from its archive |
| `checksums.sh` | `SHA256SUMS` |
| `manual.sh` | the PDF of a manual page, for the clone and the page given |
| `container.sh` | the program and its documents, inside the build stage of the Docker image |

The product gives, in its repository, `docs/<product>.8` and `.pdf`, `LICENSE`, the variables of its service in
`deploy/service.env`, where `@DATA_DIR@` and `@PROGRAM_DIR@` are the folders of the platform, and the descriptor
`deploy/product.env`, with every name below, empty where the product has nothing to say; a product without an app or
without an interface leaves out the names of theirs:

| Name | Value |
|---|---|
| `PRODUCT` | the server, which names the packages, the service, its user and its folders |
| `PRODUCT_NAME` | the name shown |
| `PRODUCT_PORT` | the port of the interface |
| `PRODUCT_SUMMARY`, `PRODUCT_DESCRIPTION` | the texts of the Linux and FreeBSD packages; in the description `@SOUND_SYSTEM@` is ALSA or OSS |
| `PRODUCT_INTERFACE` | `yes` for a server with an interface, which carries its files, the fonts and the icons, and needs OpenSSL and ICU |
| `PRODUCT_COMMAND` | `yes` for a program that the Linux and FreeBSD packages also give as a command |
| `PRODUCT_MANUAL` | the section of the manual page |
| `PRODUCT_NETWORK_USE` | why macOS is asked for the local network |
| `PRODUCT_SERVER`, `PRODUCT_APP` | the projects of the server and of its app for Windows and macOS, from the folder of the repository |
| `PRODUCT_LIBRARIES` | the repositories they reference |
| `PRODUCT_X64` | the name of the Intel processors in the names of the archives, `x86_64` or `x64` |
| `PRODUCT_FOLDER` | `yes` for archives that hold a folder with the name of the product, as `.tar.gz` except on Windows |
| `PRODUCT_EXECUTABLES` | the executables next to the server |
| `PRODUCT_GLIBC` | the oldest C library the program runs on |
| `PRODUCT_DEB_DEPENDS`, `PRODUCT_RPM_DEPENDS` | the packages it needs beyond those of .NET, one per line |
| `PRODUCT_FREEBSD_DEPENDS` | the same for FreeBSD, separated by spaces |
| `PRODUCT_WINDOWS_ID` | the start of the identifiers in the installer |
| `PRODUCT_WINDOWS_UPGRADE_CODE` | the code that ties the versions of the installer, the same for ever |
| `PRODUCT_WINDOWS_UDP` | `yes` for a server that also answers on the UDP port of the same number |

A product that puts more next to its server has `deploy/extras.sh`, with those of these functions it needs:
`prepare_extras <work>` runs once, `add_options <rid>` adds to `options`, the options of the publish of a platform, and
`add_extras <work> <rid> <publish>` completes its folder. What the packages say of it is in `deploy/linux/copyright`,
`deploy/linux/lintian-overrides` and `deploy/linux/rpmlintrc`. LuxDSP adds a program, LuxController the native library of
its player on Windows and macOS, LuxPlayer its native library, its service files and, as a product without an interface
does, the licenses of .NET.

A product whose service differs from the one of a server with an interface has its own templates in
`deploy/linux/templates` and `deploy/freebsd/templates`: each takes the place of the one with the same name in
`packaging/linux` and `packaging/freebsd`. A `changelog.yml` among those of Linux is filled too, for `fields.yaml` to name.
LuxPlayer has its templates.

A product that is a part of a repository and has a Docker image alone, as the panel of Lux OS, gives in its folder the
descriptor with `PRODUCT`, `PRODUCT_INTERFACE`, `PRODUCT_SERVER`, `PRODUCT_LIBRARIES` and `PRODUCT_EXECUTABLES`. Without a `docs` folder, the
image holds the licenses of .NET, of the fonts and of the icons.

## Build

`LuxHPA.Design` depends only on the .NET runtime, `LuxHPA.Desktop` and `LuxHPA.Tray` on Avalonia. `LuxHPA.Design.Player`,
`LuxHPA.Design.Web.Player` and `LuxHPA.Web.Hosting` reference `luxapi` by relative path, and `luxcontroller`, `luxdroid`,
`luxdsp` and `luxos` reference this repository the same way, so the repositories are cloned side by side. The build needs the .NET 10 SDK.

```sh
for repo in luxdesign luxapi; do git clone https://github.com/LuxHPA/$repo.git; done
dotnet build luxdesign/LuxDesign.slnx -c Release
dotnet test luxdesign/LuxDesign.slnx
```

## License

GPL-3.0-or-later, see [LICENSE](LICENSE). Geist and Geist Mono are under the SIL Open Font
License 1.1, text in `LuxHPA.Design/Fonts/OFL.txt`. The Lucide icons are under the ISC License,
with the icons derived from Feather under the MIT License, text in
`LuxHPA.Design/Icons/lucide/LICENSE`.
