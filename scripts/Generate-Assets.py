"""Generate the package tile PNGs and the in-extension icon from the repo's own
monitor mark (mirror of the geometry in root icon.svg). Stdlib only; renders at
4x and box-downsamples for anti-aliasing. Run from the repo root:

    uv run --no-project python scripts/Generate-Assets.py
"""

import os
import struct
import zlib

OUT = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), "DisplayOffExtension", "Assets")

BG = (30, 41, 59, 255)      # slate-800 tile
FG = (226, 232, 240, 255)   # slate-200 mark
SS = 4                      # supersample factor

# Mark geometry in a 512x512 design space (mirrors icon.svg).
SCREEN = (96, 112, 320, 224, 24, 28)   # x, y, w, h, corner radius, stroke
POWER_CIRCLE = (256, 224, 52, 24)       # cx, cy, r, stroke
POWER_BAR = (256, 160, 256, 224, 24)    # x1, y1, x2, y2, stroke (round caps)
NECK = (236, 336, 40, 48)               # x, y, w, h (filled)
BASE = (176, 384, 160, 28, 14)          # x, y, w, h, corner radius (filled)


def rounded_rect_sdf(px, py, x, y, w, h, r):
    """Signed distance to a rounded rectangle (negative inside)."""
    cx, cy = x + w / 2.0, y + h / 2.0
    qx, qy = abs(px - cx) - (w / 2.0 - r), abs(py - cy) - (h / 2.0 - r)
    ax, ay = max(qx, 0.0), max(qy, 0.0)
    return (ax * ax + ay * ay) ** 0.5 + min(max(qx, qy), 0.0) - r


def segment_dist(px, py, x1, y1, x2, y2):
    dx, dy = x2 - x1, y2 - y1
    length_sq = dx * dx + dy * dy
    t = 0.0 if length_sq == 0 else max(0.0, min(1.0, ((px - x1) * dx + (py - y1) * dy) / length_sq))
    return ((px - (x1 + t * dx)) ** 2 + (py - (y1 + t * dy)) ** 2) ** 0.5


def mark_pixel(px, py):
    """True when the design-space point (px, py) is part of the mark."""
    x, y, w, h, r, stroke = SCREEN
    outer = rounded_rect_sdf(px, py, x, y, w, h, r)
    inner = rounded_rect_sdf(px, py, x + stroke, y + stroke, w - 2 * stroke, h - 2 * stroke, max(r - stroke, 0))
    if outer <= 0 < inner:
        return True
    cx, cy, radius, cstroke = POWER_CIRCLE
    if abs(((px - cx) ** 2 + (py - cy) ** 2) ** 0.5 - radius) <= cstroke / 2.0:
        return True
    x1, y1, x2, y2, bstroke = POWER_BAR
    if segment_dist(px, py, x1, y1, x2, y2) <= bstroke / 2.0:
        return True
    nx, ny, nw, nh = NECK
    if nx <= px <= nx + nw and ny <= py <= ny + nh:
        return True
    bx, by, bw, bh, br = BASE
    if rounded_rect_sdf(px, py, bx, by, bw, bh, br) <= 0:
        return True
    return False


def render(width, height, rounded_tile):
    """Render one image; the mark is centered and scaled to ~62% of height."""
    scale = height * 0.62 / 512.0
    offset_x = (width - 512 * scale) / 2.0
    offset_y = (height - 512 * scale) / 2.0
    tile_r = 112 * scale if rounded_tile else 0
    big_w, big_h = width * SS, height * SS
    pixels = []
    for by in range(big_h):
        for bx in range(big_w):
            # Design-space coordinates of this supersampled pixel center.
            dx = (bx + 0.5) / SS
            dy = (by + 0.5) / SS
            px = (dx - offset_x) / scale
            py = (dy - offset_y) / scale
            on_tile = rounded_rect_sdf(dx, dy, 0, 0, width, height, tile_r) <= 0
            pixels.append(FG if (on_tile and mark_pixel(px, py)) else (BG if on_tile else (0, 0, 0, 0)))
    # Box-downsample SS x SS blocks.
    out = []
    for y in range(height):
        for x in range(width):
            acc = [0, 0, 0, 0]
            for sy in range(SS):
                for sx in range(SS):
                    p = pixels[(y * SS + sy) * big_w + (x * SS + sx)]
                    for i in range(4):
                        acc[i] += p[i]
            n = SS * SS
            out.append(tuple(v // n for v in acc))
    return out


def write_png(path, width, height, pixels):
    def chunk(tag, data):
        c = tag + data
        return struct.pack(">I", len(data)) + c + struct.pack(">I", zlib.crc32(c) & 0xFFFFFFFF)

    flat = bytearray()
    for px in pixels:
        flat.extend(px)
    raw = b"".join(b"\x00" + bytes(flat[y * width * 4:(y + 1) * width * 4]) for y in range(height))
    ihdr = struct.pack(">IIBBBBB", width, height, 8, 6, 0, 0, 0)
    png = b"\x89PNG\r\n\x1a\n" + chunk(b"IHDR", ihdr) + chunk(b"IDAT", zlib.compress(raw, 9)) + chunk(b"IEND", b"")
    with open(path, "wb") as f:
        f.write(png)


SIZES = {
    "StoreLogo.png": (50, 50, False),
    "Square44x44Logo.png": (44, 44, False),
    "Square150x150Logo.png": (150, 150, False),
    "Wide310x150Logo.png": (310, 150, False),
    "SmallTile.png": (71, 71, False),
    "LargeTile.png": (310, 310, False),
    "SplashScreen.png": (620, 300, False),
    "AppIcon.png": (256, 256, True),
}

os.makedirs(OUT, exist_ok=True)
for name, (w, h, rounded) in SIZES.items():
    write_png(os.path.join(OUT, name), w, h, render(w, h, rounded))
    print("wrote", name, w, "x", h)
