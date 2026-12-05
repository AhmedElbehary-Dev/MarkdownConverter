#!/usr/bin/env python3
"""Generate deterministic Nuvokitra platform assets from approved RGBA sources."""

from __future__ import annotations

import argparse
import hashlib
import json
from pathlib import Path
import sys

from PIL import Image, ImageDraw, ImageFont, __version__ as PILLOW_VERSION


SOURCES = {
    "brand_mark.png": ("b110dd59e0d47de70fb16a82ff764412695ffe7acd6b00444e1131c03ce8fe43", (1191, 1191)),
    "logo_white.png": ("f490f9ed492f07c7ecba77e18ee2217142a375bb996812d8d50ce2ee25fc0e51", (3646, 1150)),
    "logo_with_tagline.png": ("ef8531bf021e5e3b4128b2150296a0b6671e5a654403c9b8d06da9bae00bd8b9", (3646, 1150)),
    "logo_with_slogan.png": ("62d487b3de8eff2a723f5c9da9606a2a92e88dc9e11936be1c48cddb25074c4b", (3646, 1463)),
}
SIZES = (16, 24, 32, 48, 64, 128, 256, 512)
ICO_SIZES = (16, 24, 32, 48, 64, 128, 256)
MARK_BBOX = (64, 84, 1127, 1106)
LOCKUP_BBOX = (64, 64, 1127, 1086)
PIXEL_HASH = "254eef5e2bf35e8b9270c800a0ad7a8ab305711a7c74a48fe79ddeb6922abe7b"


def sha256(data: bytes) -> str:
    return hashlib.sha256(data).hexdigest()


def save_png(image: Image.Image, path: Path) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    image.save(path, format="PNG", optimize=False, compress_level=9)


def resize_rgba(image: Image.Image, size: tuple[int, int]) -> Image.Image:
    """Resize through Pillow's premultiplied-alpha mode to avoid edge halos."""
    return image.convert("RGBa").resize(size, Image.Resampling.LANCZOS).convert("RGBA")


def checkerboard(size: tuple[int, int], tile: int = 12) -> Image.Image:
    image = Image.new("RGB", size, "#f1f1f1")
    draw = ImageDraw.Draw(image)
    for y in range(0, size[1], tile):
        for x in range(0, size[0], tile):
            if (x // tile + y // tile) % 2:
                draw.rectangle((x, y, x + tile - 1, y + tile - 1), fill="#c8c8c8")
    return image


def validate_sources(source: Path) -> dict[str, dict[str, object]]:
    checked: dict[str, dict[str, object]] = {}
    images: dict[str, Image.Image] = {}
    for name, (expected_hash, expected_size) in SOURCES.items():
        path = source / name
        data = path.read_bytes()
        if sha256(data) != expected_hash:
            raise ValueError(f"Source SHA-256 mismatch: {path}")
        image = Image.open(path)
        if image.format != "PNG" or image.mode != "RGBA" or image.size != expected_size:
            raise ValueError(f"Unexpected PNG properties: {path}: {image.format} {image.mode} {image.size}")
        image.load()
        images[name] = image
        checked[name] = {"sha256": expected_hash, "dimensions": list(image.size), "mode": image.mode}

    mark = images["brand_mark.png"]
    if mark.getchannel("A").getbbox() != MARK_BBOX:
        raise ValueError("Approved master mark alpha bounds changed")
    master_pixels = mark.crop(MARK_BBOX).tobytes()
    if sha256(master_pixels) != PIXEL_HASH:
        raise ValueError("Approved master artwork pixel hash mismatch")
    for name in ("logo_white.png", "logo_with_tagline.png", "logo_with_slogan.png"):
        if images[name].crop(LOCKUP_BBOX).tobytes() != master_pixels:
            raise ValueError(f"Embedded master mark mismatch: {name}")
    checked["embedded_mark_verification"] = {
        "master_bounds": list(MARK_BBOX),
        "lockup_bounds": list(LOCKUP_BBOX),
        "artwork_dimensions": [1063, 1022],
        "rgba_pixel_sha256": PIXEL_HASH,
        "lockups": ["logo_white.png", "logo_with_tagline.png", "logo_with_slogan.png"],
        "result": "pixel-identical",
    }
    return checked


def make_preview(app: Path, logos: dict[str, Image.Image], destination: Path) -> None:
    backgrounds = {
        "Charcoal": Image.new("RGB", (560, 2100), "#202127"),
        "Light": Image.new("RGB", (560, 2100), "#f7f5fa"),
        "Checkerboard": checkerboard((560, 2100)),
    }
    font = ImageFont.load_default()
    for column, (label, canvas) in enumerate(backgrounds.items()):
        draw = ImageDraw.Draw(canvas)
        draw.text((8, 8), label, fill="#ffffff" if label == "Charcoal" else "#202127", font=font)
        y = 34
        for size in SIZES:
            icon = Image.open(app / f"brand_mark-{size}.png").convert("RGBA")
            color = "#ffffff" if label == "Charcoal" else "#202127"
            zoom = 3 if size <= 48 else 1
            row_height = max(72, size + 34, zoom * size + 34 if size <= 48 else 0)
            draw.text((8, y + 2), f"{size}px icon at native size", fill=color, font=font)
            x = 24 if size >= 128 else 88
            canvas.paste(icon, (x, y + 24), icon)
            if size <= 48:
                enlarged = icon.resize((size * zoom, size * zoom), Image.Resampling.NEAREST)
                draw.text((310, y + 2), "3x inspection", fill=color, font=font)
                canvas.paste(enlarged, (310, y + 24), enlarged)
            y += row_height
        y += 12
        for name, logo in logos.items():
            color = "#ffffff" if label == "Charcoal" else "#202127"
            title = name.replace("logo_", "").replace(".png", "")
            draw.text((8, y), title, fill=color, font=font)
            ratio = min(520 / logo.width, 108 / logo.height)
            fitted = resize_rgba(logo, (round(logo.width * ratio), round(logo.height * ratio)))
            canvas.paste(fitted, ((560 - fitted.width) // 2, y + 20), fitted)
            y += 132
    sheet = Image.new("RGB", (1680, 2100), "white")
    for i, canvas in enumerate(backgrounds.values()):
        sheet.paste(canvas, (i * 560, 0))
    destination.parent.mkdir(parents=True, exist_ok=True)
    sheet.save(destination, format="PNG", optimize=False, compress_level=9)


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--source-dir", required=True, type=Path)
    parser.add_argument("--output-dir", required=True, type=Path)
    parser.add_argument("--manifest", required=True, type=Path)
    parser.add_argument("--preview", required=True, type=Path)
    args = parser.parse_args()
    python_version = ".".join(map(str, sys.version_info[:3]))
    if python_version != "3.14.4" or PILLOW_VERSION != "12.2.0":
        raise SystemExit(f"Python 3.14.4 and Pillow 12.2.0 required, found Python {python_version} and Pillow {PILLOW_VERSION}")

    source_records = validate_sources(args.source_dir)
    output = args.output_dir.resolve()
    app = output / "app"
    windows = output / "windows"
    linux = output / "linux" / "hicolor"
    tray = output / "tray"
    mark = Image.open(args.source_dir / "brand_mark.png").convert("RGBA")
    generated: dict[str, dict[str, object]] = {}

    def record(path: Path) -> None:
        image = Image.open(path) if path.suffix.lower() == ".png" else None
        generated[str(path.relative_to(output)).replace("\\", "/")] = {
            "sha256": sha256(path.read_bytes()),
            "dimensions": list(image.size) if image else None,
            "format": "PNG" if image else "ICO",
        }

    icon_images: dict[int, Image.Image] = {}
    for size in SIZES:
        icon = resize_rgba(mark, (size, size))
        icon_images[size] = icon
        path = app / f"brand_mark-{size}.png"
        save_png(icon, path)
        record(path)
        if size <= 256:
            linux_path = linux / f"{size}x{size}" / "apps" / "markdownconverter.png"
            save_png(icon, linux_path)
            record(linux_path)
        if size in (16, 24, 32):
            tray_path = tray / f"brand_mark-{size}.png"
            save_png(icon, tray_path)
            record(tray_path)

    ico_path = windows / "app.ico"
    ico_path.parent.mkdir(parents=True, exist_ok=True)
    icon_images[256].save(ico_path, format="ICO", sizes=[(s, s) for s in ICO_SIZES])
    record(ico_path)

    tray_icon = Image.new("RGBA", (256, 256), "white")
    tray_mark = resize_rgba(mark, (192, 192))
    tray_icon.alpha_composite(tray_mark, (32, 32))
    tray_ico = tray / "app.ico"
    tray_ico.parent.mkdir(parents=True, exist_ok=True)
    tray_icon.save(tray_ico, format="ICO", sizes=[(s, s) for s in ICO_SIZES])
    record(tray_ico)

    msix = windows / "msix"
    for filename, size in (("StoreLogo.png", 50), ("Square44x44Logo.png", 44), ("Square150x150Logo.png", 150)):
        path = msix / filename
        save_png(resize_rgba(mark, (size, size)), path)
        record(path)
    wide_tile = Image.new("RGBA", (310, 150), (0, 0, 0, 0))
    tile_mark = resize_rgba(mark, (150, 150))
    wide_tile.alpha_composite(tile_mark, (80, 0))
    wide_path = msix / "Wide310x150Logo.png"
    save_png(wide_tile, wide_path)
    record(wide_path)

    logo_images: dict[str, Image.Image] = {}
    for name in ("logo_white.png", "logo_with_tagline.png", "logo_with_slogan.png"):
        image = Image.open(args.source_dir / name).convert("RGBA")
        width = 1024
        height = round(image.height * width / image.width)
        small = resize_rgba(image, (width, height))
        out_path = app / name.replace(".png", "-1024w.png")
        save_png(small, out_path)
        record(out_path)
        logo_images[name] = small

    make_preview(app, logo_images, args.preview)
    preview_record = {
        "path": str(args.preview),
        "sha256": sha256(args.preview.read_bytes()),
        "dimensions": list(Image.open(args.preview).size),
    }
    manifest = {
        "generator": {"script": "scripts/generate-brand-assets.py", "python": python_version, "pillow": PILLOW_VERSION},
        "sources": source_records,
        "source_archive_sha256": "24401852fbac2f8211225dbc2ac875cbc20f9eef350fb6008ffbc4cc8910ae93",
        "generated": generated,
        "visual_qa_contact_sheet": preview_record,
    }
    args.manifest.parent.mkdir(parents=True, exist_ok=True)
    args.manifest.write_text(json.dumps(manifest, indent=2) + "\n", encoding="utf-8", newline="\n")
    print(f"Generated {len(generated)} assets; manifest: {args.manifest}")


if __name__ == "__main__":
    main()
