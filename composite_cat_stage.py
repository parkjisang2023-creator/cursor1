#!/usr/bin/env python3
"""
Composite a concert stage behind the cat while keeping original cat pixels
inside the segmentation mask (RGB from source image, not regenerated).

Requires: pip install pillow rembg onnxruntime

Usage:
  python composite_cat_stage.py --input /path/to/original-cat.jpg --output out.png
  python composite_cat_stage.py --input cat.jpg --mic-x 0.62 --mic-y 0.38 --mask-hard
"""

from __future__ import annotations

import argparse
from pathlib import Path

from PIL import Image, ImageDraw, ImageFilter


def make_stage_background(size: tuple[int, int], seed: int = 0) -> Image.Image:
    w, h = size
    bg = Image.new("RGB", (w, h), (8, 6, 18))
    draw = ImageDraw.Draw(bg)
    # Floor gradient
    for y in range(h // 2, h):
        t = (y - h // 2) / max(1, h // 2)
        c = int(12 + t * 35)
        draw.line([(0, y), (w, y)], fill=(c, c // 2, c // 3))
    # Spotlights (soft blobs)
    rng = __import__("random")
    rng.seed(seed)
    colors = [(255, 80, 120), (80, 200, 255), (255, 220, 80), (160, 80, 255)]
    for i, col in enumerate(colors):
        cx = int(w * (0.2 + 0.6 * (i / max(1, len(colors) - 1))))
        cy = int(h * 0.12)
        layer = Image.new("RGBA", (w, h), (0, 0, 0, 0))
        ld = ImageDraw.Draw(layer)
        for r in range(180, 20, -8):
            a = int(12 + (180 - r) * 0.4)
            fill = (*col, a)
            ld.ellipse([cx - r, cy - r, cx + r, cy + r], fill=fill)
        bg = Image.alpha_composite(bg.convert("RGBA"), layer).convert("RGB")
    # Subtle crowd band
    band = Image.new("RGBA", (w, h // 4), (0, 0, 0, 0))
    bd = ImageDraw.Draw(band)
    for x in range(0, w, 6):
        bh = rng.randint(4, 18)
        bd.rectangle([x, band.height - bh, x + 4, band.height], fill=(20, 20, 30, 200))
    bg = bg.convert("RGBA")
    bg.paste(band, (0, h - band.height - 8), band)
    return bg.convert("RGB")


def draw_microphone(
    img: Image.Image,
    cx: int,
    cy: int,
    scale: float = 1.0,
    thick: bool = True,
) -> None:
    """Draw a bold stage mic on top (mutates img in place)."""
    draw = ImageDraw.Draw(img, "RGBA")
    s = scale
    # Handle (dark, thick)
    w_handle = int(10 * s) if thick else int(7 * s)
    h_handle = int(55 * s)
    x0, y0 = cx - w_handle // 2, cy - h_handle // 2
    draw.rounded_rectangle(
        [x0, y0, x0 + w_handle, y0 + h_handle],
        radius=int(3 * s),
        fill=(25, 25, 28, 255),
        outline=(10, 10, 12, 255),
        width=int(2 * s) if thick else 1,
    )
    # Grille sphere
    gr = int(22 * s)
    gx, gy = cx - gr // 2, y0 - gr + int(8 * s)
    draw.ellipse([gx, gy, gx + gr, gy + gr], fill=(180, 185, 190, 255), outline=(60, 62, 68, 255), width=int(3 * s))
    # Grille lines
    for i in range(5):
        yy = gy + int(gr * 0.2 + i * gr * 0.15)
        draw.arc([gx, yy, gx + gr, yy + gr // 2], start=200, end=340, fill=(90, 92, 98, 255), width=int(2 * s))


def main() -> None:
    p = argparse.ArgumentParser(description="Stage + mic composite, cat pixels from original.")
    p.add_argument("--input", "-i", type=Path, required=True, help="Original cat photo")
    p.add_argument("--output", "-o", type=Path, default=Path("cat-stage-composite.png"))
    p.add_argument("--mic-x", type=float, default=0.58, help="Mic center X, 0–1 (image width)")
    p.add_argument("--mic-y", type=float, default=0.42, help="Mic center Y, 0–1 (image height)")
    p.add_argument("--mic-scale", type=float, default=1.15, help="Microphone size multiplier")
    p.add_argument("--mask-hard", action="store_true", help="Binarize mask (harder edge, more 진한 픽셀 경계)")
    p.add_argument("--mask-blur", type=int, default=0, help="Optional mask blur px (0 = none)")
    p.add_argument("--stage-seed", type=int, default=42)
    args = p.parse_args()

    from rembg import remove

    orig = Image.open(args.input).convert("RGB")
    w, h = orig.size

    rgba = remove(orig)
    if rgba.size != orig.size:
        rgba = rgba.resize((w, h), Image.Resampling.LANCZOS)
    mask = rgba.split()[3]

    if args.mask_blur > 0:
        mask = mask.filter(ImageFilter.GaussianBlur(radius=args.mask_blur))

    if args.mask_hard:
        mask = mask.point(lambda a: 255 if a > 128 else 0)

    stage = make_stage_background((w, h), seed=args.stage_seed)
    # Original cat RGB only where mask is opaque — 픽셀 그대로 보존
    composite = Image.composite(orig, stage, mask).convert("RGBA")

    mic_cx = int(args.mic_x * w)
    mic_cy = int(args.mic_y * h)
    draw_microphone(composite, mic_cx, mic_cy, scale=args.mic_scale, thick=True)

    composite.convert("RGB").save(args.output, quality=95)
    print(f"Saved: {args.output.resolve()}")


if __name__ == "__main__":
    main()
