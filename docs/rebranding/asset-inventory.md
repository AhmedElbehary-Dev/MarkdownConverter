# Approved Nuvokitra Asset Inventory

## Provenance and source verification

- Archive: `C:\Users\Elbehary\Downloads\Nuvokitra_Approved_Brand_Assets.zip`
- Archive SHA-256: `24401852fbac2f8211225dbc2ac875cbc20f9eef350fb6008ffbc4cc8910ae93`
- ZIP integrity: passed; exactly four root PNG entries.
Source import: `src/MarkdownConverter.Desktop/Assets/Branding/source/`; each imported file is byte-for-byte identical to the archive entry.

| Source | Dimensions | Mode | SHA-256 |
|---|---:|---|---|
| `brand_mark.png` | 1191×1191 | RGBA | `b110dd59e0d47de70fb16a82ff764412695ffe7acd6b00444e1131c03ce8fe43` |
| `logo_white.png` | 3646×1150 | RGBA | `f490f9ed492f07c7ecba77e18ee2217142a375bb996812d8d50ce2ee25fc0e51` |
| `logo_with_tagline.png` | 3646×1150 | RGBA | `ef8531bf021e5e3b4128b2150296a0b6671e5a654403c9b8d06da9bae00bd8b9` |
| `logo_with_slogan.png` | 3646×1463 | RGBA | `62d487b3de8eff2a723f5c9da9606a2a92e88dc9e11936be1c48cddb25074c4b` |

All four sources contain fully transparent pixels. No source image was resampled or modified during import.

### Embedded mark pixel verification

The standalone mark canvas includes transparent padding. Compare only the artwork regions, retaining the original RGBA pixel bytes:

- Master alpha bounds: `(64, 84, 1127, 1106)`.
- Each lockup artwork bounds: `(64, 64, 1127, 1086)`.
- Comparison dimensions: `1063×1022` pixels.
- Master artwork RGBA byte SHA-256: `254eef5e2bf35e8b9270c800a0ad7a8ab305711a7c74a48fe79ddeb6922abe7b`.
- Exact byte equality passed for `logo_white.png`, `logo_with_tagline.png`, and `logo_with_slogan.png`.

The exact comparison is automated by `scripts/generate-brand-assets.py`; no resize, normalization, or source rewrite is used for verification.

## Generated inventory

`src/MarkdownConverter.Desktop/Assets/Branding/generated/` contains 26 deterministic outputs:

- `app/brand_mark-16.png`, `-24.png`, `-32.png`, `-48.png`, `-64.png`, `-128.png`, `-256.png`, `-512.png`.
- `app/logo_white-1024w.png`, `logo_with_tagline-1024w.png`, `logo_with_slogan-1024w.png`.
- `windows/app.ico`, with 16, 24, 32, 48, 64, 128, and 256 pixel frames.
- `windows/msix/StoreLogo.png` (50×50), `Square44x44Logo.png` (44×44), `Square150x150Logo.png` (150×150), and `Wide310x150Logo.png` (310×150). Each uses the mark on a transparent canvas; the wide asset centers the undistorted square mark.
- `linux/hicolor/<size>x<size>/apps/markdownconverter.png` for 16, 24, 32, 48, 64, 128, and 256 pixels.
- `tray/brand_mark-16.png`, `-24.png`, and `-32.png`.

Generated dimensions and SHA-256 values are recorded in `asset-manifest.json`. Linux hicolor and tray variants intentionally repeat the same PNG bytes at the platform-required resource paths; there is no separate artwork or color treatment.

## Runtime inclusion and migration

The source masters and unused generated derivatives remain excluded from `AvaloniaResource`. Runtime resources include `app/brand_mark-256.png`, `app/logo_with_slogan-1024w.png`, and a URI-addressable `windows/app.ico`. The ICO is also configured as the Desktop and root launcher application icon; Avalonia's `ApplicationIcon` entry alone uses a private key and does not satisfy the URI used by tray/window icons. MSIX assets, Linux hicolor icons, installer icons, tray/window icons, sidebar/About/Overview logos, and the README icon use generated derivatives. Legacy `src/MarkdownConverter.Desktop/Assets/md_converter.png` and `.ico` were removed after source and packaging references were migrated. The separate `img/md_converter.png` remains because a Markdown fixture references it.
