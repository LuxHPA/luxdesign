# LuxDesign

The design system of [LuxHPA](https://luxhpa.github.io): the tokens (colours, type, shapes, spacing,
sizes, frame, elevation, motion), the geometry of the chip and of the tapered title, the window
classes, the fonts and the icons, shared by the LuxDroid app and the interface of LuxDSP.

- `LuxHPA.Design` holds the tokens as C# and the original font and icon files. LuxDroid and the
  interface of LuxDSP read it directly.
- `LuxHPA.Design.Generator` writes the Android resources from it: the colours Android draws with
  and a vector drawable for each icon in use. The LuxDroid build runs it; nothing it writes is
  committed.
- `LuxHPA.Design.Tests` checks the contrast of the colours against WCAG 2.1 AA.

## Fonts and icons

- Geist and Geist Mono, variable on the `wght` axis, from the
  [Geist release v1.10.0](https://github.com/vercel/geist-font/releases/tag/v1.10.0):
  `Geist[wght]` and `GeistMono[wght]` as TTF and WOFF2, in `LuxHPA.Design/Fonts`.
- The icons in use, from the [Lucide release 1.93.0](https://github.com/lucide-icons/lucide/releases/tag/1.93.0)
  (`lucide-icons-1.93.0.zip`), in `LuxHPA.Design/Icons/lucide`. `LuxIcons` names each by the
  function it shows.

## Build

The library depends only on the .NET runtime; `luxdroid` and `luxdsp` reference it by relative
path, so it is cloned next to them. The build needs the .NET 10 SDK.

```sh
git clone https://github.com/LuxHPA/luxdesign.git
dotnet build luxdesign/LuxDesign.slnx -c Release
dotnet test luxdesign/LuxDesign.slnx
```

## License

GPL-3.0-or-later, see [LICENSE](LICENSE). Geist and Geist Mono are under the SIL Open Font
License 1.1, text in `LuxHPA.Design/Fonts/OFL.txt`. The Lucide icons are under the ISC License,
with the icons derived from Feather under the MIT License, text in
`LuxHPA.Design/Icons/lucide/LICENSE`.
