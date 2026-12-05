"""
make_icon.py [out dir] - the app icon (12-03): a honeycomb of seven cells, the six worlds round an ant.

The six outer cells are the six nests in the order of the colour wheel (red kiln, orange amber, yellow honey,
yellow-green leafcut, green moss, blue fungal forest), each drawn as fine points like the game's particle look; the
middle cell holds an ant seen from above, in warm white. Writes, at 1024 px:
  icon_square.png   full bleed, no transparency (Android / Quest, and Unity's default icon)
  icon_mac.png      the macOS grid: a rounded plate 824 px wide in a transparent 1024 canvas, with its shadow
  icon_windows.png  a rounded plate filling the canvas (small sizes on the taskbar stay legible)
  icon_preview.png  the three side by side, and the Windows one at 256/48/32/16 px
Default out dir: UnityProject.nosync/Assets/AntGarden/Art/Icon. Deterministic (fixed seed).
"""
import math
import os
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFilter

S = 2048  # render size, downsampled to 1024 at the end
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = sys.argv[1] if len(sys.argv) > 1 else os.path.join(ROOT, "UnityProject.nosync/Assets/AntGarden/Art/Icon")

WORLDS = [  # (angle of the cell's centre round the middle, colour): clockwise from the top left, the colour wheel's order
    (120, (214, 76, 60)),    # red, kiln
    (60, (234, 136, 56)),    # orange, amber
    (0, (232, 192, 78)),     # yellow, honey
    (-60, (170, 198, 76)),   # yellow-green, leafcut
    (-120, (82, 174, 108)),  # green, moss
    (180, (70, 144, 224)),   # blue, fungal forest
]
ANT = (246, 236, 216)
BG_IN, BG_OUT = np.array([24, 28, 36]), np.array([9, 10, 14])


def hex_pts(cx, cy, r):
    """Pointy-top hexagon (a vertex straight up)."""
    return [(cx + r * math.cos(math.radians(90 + 60 * k)), cy - r * math.sin(math.radians(90 + 60 * k))) for k in range(6)]


def in_hex(x, y, cx, cy, r):
    """Signed distance-like measure: 1 at the centre, 0 on the edge (pointy-top hexagon)."""
    dx, dy = np.abs(x - cx), np.abs(y - cy)
    inner = r * math.sqrt(3) / 2
    d = np.maximum(dx / inner, (dx * 0.5 + dy * math.sqrt(3) / 2) / inner)
    return 1 - d


def background(size):
    y, x = np.mgrid[0:size, 0:size] / (size - 1) - 0.5
    t = np.clip(np.sqrt(x * x + (y + 0.04) ** 2) / 0.7, 0, 1) ** 1.3
    img = BG_IN[None, None, :] * (1 - t[..., None]) + BG_OUT[None, None, :] * t[..., None]
    return Image.fromarray(img.astype(np.uint8), "RGB").convert("RGBA")


def cells(size, scale):
    """The honeycomb on a transparent layer; scale 1 = the content's full width for a full-bleed square."""
    rng = np.random.default_rng(1203)
    c = size / 2
    R = 0.170 * size * scale            # a cell's circumradius
    gap = 0.026 * size * scale
    d = math.sqrt(3) * R + gap          # centre to centre
    layer = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    fill = ImageDraw.Draw(layer)
    dots = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    dd = ImageDraw.Draw(dots)
    for ang, col in WORLDS:
        cx = c + d * math.cos(math.radians(ang))
        cy = c - d * math.sin(math.radians(ang))
        # a quiet base so the cell still reads as one colour at 16 px
        fill.polygon(hex_pts(cx, cy, R * 0.97), fill=col + (118,))
        # points: dense toward the middle of the cell, sparse at its edge, each its own brightness and size
        n = int(11000 * scale * scale * (size / S) ** 2)
        px = cx + (rng.random(n * 3) - 0.5) * 2 * R
        py = cy + (rng.random(n * 3) - 0.5) * 2 * R
        w = in_hex(px, py, cx, cy, R * 0.98)
        keep = (w > 0) & (rng.random(n * 3) < 0.25 + 0.75 * np.clip(w * 2.2, 0, 1))
        px, py, w = px[keep][:n], py[keep][:n], w[keep][:n]
        for x, y, ww in zip(px, py, w):
            b = 0.78 + 0.34 * rng.random()
            rr = (1.0 + 1.3 * rng.random() ** 2) * size / S
            cc = tuple(int(min(255, v * b + (255 - v) * 0.22 * (b - 0.78))) for v in col)
            a = int(255 * min(1, 0.25 + ww * 1.6))
            dd.ellipse([x - rr, y - rr, x + rr, y + rr], fill=cc + (a,))
    glow = dots.filter(ImageFilter.GaussianBlur(6 * size / S))
    out = Image.alpha_composite(layer, glow)
    out = Image.alpha_composite(out, dots)
    # the middle cell: a faint outline of points
    cd = ImageDraw.Draw(out)
    pts = hex_pts(c, c, R * 0.97)
    for k in range(6):
        (x0, y0), (x1, y1) = pts[k], pts[(k + 1) % 6]
        for t in np.linspace(0, 1, 26, endpoint=False):
            x, y = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t
            rr = 2.2 * size / S
            cd.ellipse([x - rr, y - rr, x + rr, y + rr], fill=ANT + (70,))
    return out, R


def ant(size, R):
    """An ant seen from above, head up, in the middle cell (units of R)."""
    c = size / 2
    L = R * 0.86
    layer = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    g = ImageDraw.Draw(layer)

    def P(x, y):
        return (c + x * L, c - (y - 0.03) * L)

    def ell(x, y, rx, ry):
        g.ellipse([P(x - rx, y + ry), P(x + rx, y - ry)], fill=ANT + (255,))

    def limb(points, w0, w1):
        for i in range(len(points) - 1):
            (x0, y0), (x1, y1) = points[i], points[i + 1]
            steps = 24
            for s in range(steps + 1):
                t = s / steps
                x, y = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t
                f = (i + t) / (len(points) - 1)
                w = (w0 + (w1 - w0) * f) * L
                px, py = P(x, y)
                g.ellipse([px - w, py - w, px + w, py + w], fill=ANT + (255,))

    ell(0, -0.40, 0.20, 0.27)    # gaster
    ell(0, -0.075, 0.055, 0.05)  # petiole node
    ell(0, 0.14, 0.09, 0.17)     # mesosoma
    ell(0, 0.43, 0.15, 0.135)    # head
    for s in (-1, 1):
        # antennae: a straight scape out to the elbow, then the funiculus curving forward
        limb([(s * 0.06, 0.53), (s * 0.24, 0.65), (s * 0.33, 0.79), (s * 0.34, 0.93)], 0.022, 0.012)
        # legs: coxa, femur out and up, tibia, tarsus; each a little bent
        limb([(s * 0.06, 0.22), (s * 0.29, 0.33), (s * 0.35, 0.58), (s * 0.41, 0.69)], 0.030, 0.011)
        limb([(s * 0.07, 0.14), (s * 0.33, 0.19), (s * 0.54, 0.03), (s * 0.62, -0.05)], 0.030, 0.011)
        limb([(s * 0.07, 0.06), (s * 0.29, -0.03), (s * 0.46, -0.40), (s * 0.50, -0.58)], 0.030, 0.011)
        limb([(s * 0.05, 0.55), (s * 0.05, 0.61), (s * 0.015, 0.645)], 0.024, 0.016)  # mandibles
    glow = layer.filter(ImageFilter.GaussianBlur(14 * size / S))
    glow = Image.fromarray((np.asarray(glow).astype(np.float32) * np.array([1, 1, 1, 0.55])).astype(np.uint8), "RGBA")
    return Image.alpha_composite(glow, layer)


def squircle_mask(size, box, n=5.0):
    x0, y0, x1, y1 = box
    y, x = np.mgrid[0:size, 0:size].astype(np.float32)
    cx, cy, a = (x0 + x1) / 2, (y0 + y1) / 2, (x1 - x0) / 2
    v = np.abs((x - cx) / a) ** n + np.abs((y - cy) / a) ** n
    m = np.clip((1 - v) * a / 2.5 + 0.5, 0, 1)   # about a pixel of antialiasing
    return Image.fromarray((m * 255).astype(np.uint8), "L")


def design(size, scale):
    bg = background(size)
    honey, R = cells(size, scale)
    return Image.alpha_composite(Image.alpha_composite(bg, honey), ant(size, R))


def plate(size, inset, shadow):
    """The design on a rounded plate `inset` px in from each side (at render size), transparent outside."""
    w = size - 2 * inset
    art = design(size, w / size * 0.86)
    mask = squircle_mask(size, (inset, inset, size - inset, size - inset))
    out = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    if shadow:
        sh = Image.new("RGBA", (size, size), (0, 0, 0, 0))
        sm = squircle_mask(size, (inset, inset + 24, size - inset, size - inset + 24))
        sh.putalpha(sm.point(lambda v: int(v * 0.45)))
        out = Image.alpha_composite(out, sh.filter(ImageFilter.GaussianBlur(28)))
    art.putalpha(mask)
    return Image.alpha_composite(out, art)


def main():
    os.makedirs(OUT, exist_ok=True)
    square = design(S, 0.90).convert("RGB")
    mac = plate(S, 200, shadow=True)        # 824 of 1024 at the end, the macOS grid
    win = plate(S, 40, shadow=False)
    res = {}
    for name, im in (("icon_square", square), ("icon_mac", mac), ("icon_windows", win)):
        small = im.resize((1024, 1024), Image.LANCZOS)
        small.save(os.path.join(OUT, name + ".png"))
        res[name] = small.convert("RGBA")
    # preview sheet, in 07_Outputs/图标 (outside Assets)
    sheet = Image.new("RGBA", (1024 * 3 + 80, 1024 + 340), (236, 236, 236, 255))
    for i, name in enumerate(("icon_mac", "icon_windows", "icon_square")):
        sheet.alpha_composite(res[name], (20 + i * (1024 + 20), 20))
    x = 20
    for s in (256, 48, 32, 16):
        sheet.alpha_composite(res["icon_windows"].resize((s, s), Image.LANCZOS), (x, 1024 + 40))
        x += s + 30
    dark = Image.new("RGBA", (420, 280), (32, 32, 36, 255))
    xx = 20
    for s in (128, 64, 32, 16):
        dark.alpha_composite(res["icon_mac"].resize((s, s), Image.LANCZOS), (xx, 60))
        xx += s + 20
    sheet.alpha_composite(dark, (x + 40, 1024 + 40))
    prev = os.path.join(ROOT, "07_Outputs", "图标")
    os.makedirs(prev, exist_ok=True)
    sheet.convert("RGB").save(os.path.join(prev, "icon_preview.jpg"), quality=92)
    print("wrote", OUT, "and", os.path.join(prev, "icon_preview.jpg"))


if __name__ == "__main__":
    main()
