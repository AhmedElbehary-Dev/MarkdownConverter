# Brand Asset Generation

## Tooling

- Python `3.14.4` (Windows x64 or Windows ARM64 Python distribution).
- Pillow `12.2.0`, pinned in `scripts/requirements-branding.txt`.
- No network service, paid tool, .NET package, or application runtime dependency is used.

The script rejects other Python/Pillow versions and validates every source SHA-256, PNG format, RGBA mode, dimensions, alpha bounds, and embedded artwork bytes before writing output. It never writes into the approved source directory. Resize operations use Pillow `RGBa` premultiplied alpha with Lanczos filtering to avoid transparent-edge halos.

## Setup and exact command

From the repository root in PowerShell:

```powershell
py -3.14 -m venv .venv-brand-assets
.\.venv-brand-assets\Scripts\python.exe -m pip install -r scripts\requirements-branding.txt
.\.venv-brand-assets\Scripts\python.exe scripts\generate-brand-assets.py `
  --source-dir src\MarkdownConverter.Desktop\Assets\Branding\source `
  --output-dir src\MarkdownConverter.Desktop\Assets\Branding\generated `
  --manifest docs\rebranding\asset-manifest.json `
  --preview docs\rebranding\visual-qa\phase-2.2\contact-sheet.png
```

If `py -3.14` selects a different patch release, install/use Python 3.14.4 explicitly; the generator enforces the exact version. Network access is needed only to install the pinned Pillow wheel on a fresh environment.

## Outputs

The generator produces square mark PNGs at 16, 24, 32, 48, 64, 128, 256, and 512 pixels; a Windows ICO with 16 through 256 pixel frames; MSIX dimension-specific transparent mark assets; 1024-pixel-wide logo lockups; Linux hicolor app icons; and 16/24/32 pixel tray PNGs. All outputs preserve source proportions and transparency. The master mark canvas is resampled as supplied, retaining its transparent padding.

`docs/rebranding/asset-manifest.json` records source and generated dimensions, modes, and SHA-256 values, plus the exact embedded-mark comparison bounds/hash and contact-sheet checksum. A second invocation with the pinned toolchain overwrites only generated outputs and must produce the same file hashes.

## Platform mapping and limits

| Distribution surface | Existing requirement found in repository | Prepared asset |
|---|---|---|
| Windows executable and taskbar | Desktop project `ApplicationIcon` and Avalonia window use an ICO. | `windows/app.ico` (16, 24, 32, 48, 64, 128, 256). Existing references are not switched in Phase 2.2. |
| Windows tray | Avalonia tray currently references ICO; Linux/native behavior still needs runtime checks. | ICO plus small transparent `tray/brand_mark-16/24/32.png` for the next integration if the target backend requires PNG. |
| Inno Setup | `setup.iss` declares `SetupIconFile`; installer branding change is gated. | Windows ICO is suitable, but current `img/md_converter.ico` reference is preserved. |
| WiX | `setup.wxs` consumes an ICO through its `Icon` element. | Windows ICO is suitable; current source reference is preserved. |
| MSIX | `AppxManifest.xml` names 50, 44, 150, and 310×150 assets; current build script copies one old square PNG to all names. | Correctly dimensioned transparent mark files are staged under `windows/msix/`. The packaging script is intentionally not changed here. |
| Linux DEB/RPM/AppImage | Repository build scripts stage a PNG/ICO, currently at 256×256 paths; hicolor layout is used. | Linux hicolor PNGs through 256, with 512 retained as a high-resolution app PNG. |
| Flatpak/Snap and desktop entries | Flatpak manifest names one 256×256 icon by its current app ID; desktop files refer to existing package icon names. | 256×256 hicolor PNG can be copied/renamed into the packaging staging path without changing identifiers. Snap packaging remains separate; no package identity is changed. |

The source/runtime references, package IDs, desktop-entry names, manifests, installer IDs, upgrade codes, package versions, release contracts, and update feeds remain unchanged. Native taskbar/tray rendering, installer packaging, and Linux desktop presentation are not proven by generated-file inspection. The approved white wordmark has poor visibility on light surfaces; it is intended for dark surfaces and is not recolored. The MSIX marks therefore use the standalone symbol.

The MSIX wide asset contains only the undistorted square mark centered on its transparent 310×150 canvas. No logo lockup or light-background wordmark was invented.
