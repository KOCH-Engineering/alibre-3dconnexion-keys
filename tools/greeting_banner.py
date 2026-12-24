#!/usr/bin/env python3
"""KOCH 3Dconnexion Keys - the season greeting as one picture over the 12 keys of the SpaceMouse Enterprise.

The picture is drawn as one scene (2 rows x 6 keys, the keys' gaps left out) and cut into 12 tiles, one per key.
Run: python3 tools/greeting_banner.py <out folder> [tile width] [tile height]
Writes banner-<kind>.png (the whole scene with the gaps shown) and banner-<kind>-<1..12>.png (the tiles).
"""
import math, os, sys, random
import cairocffi as cairo

TW = int(sys.argv[2]) if len(sys.argv) > 2 else 120     # tile size
TH = int(sys.argv[3]) if len(sys.argv) > 3 else 90
GAP = int(os.environ.get("GAP", max(2, TW // 18)))         # gap between keys
GROUP = int(os.environ.get("GROUP", max(6, TW // 6)))       # gap between the two groups of three
W = 6 * TW + 4 * GAP + GROUP
H = 2 * TH + GAP


GW = 3 * TW + 2 * GAP                                       # one group of three keys
LEFT_C, RIGHT_C = GW / 2, W - GW / 2


def glow(ctx, x, y, r, c, a=0.6):
    g = cairo.RadialGradient(x, y, 0, x, y, r)
    g.add_color_stop_rgba(0, c[0], c[1], c[2], a); g.add_color_stop_rgba(0.35, c[0], c[1], c[2], a * 0.35); g.add_color_stop_rgba(1, c[0], c[1], c[2], 0)
    ctx.arc(x, y, r, 0, 2 * math.pi); ctx.set_source(g); ctx.fill()


def tile_rect(i):
    col, row = i % 6, i // 6
    x = col * (TW + GAP) + (GROUP - GAP if col >= 3 else 0)
    return x, row * (TH + GAP), TW, TH


def rgb(ctx, c, a=1.0):
    ctx.set_source_rgba(c[0], c[1], c[2], a)


def circle(ctx, x, y, r, c, a=1.0):
    ctx.arc(x, y, r, 0, 2 * math.pi); rgb(ctx, c, a); ctx.fill()


def star(ctx, x, y, r, c, points=5, inner=0.45):
    for i in range(points * 2):
        rr = r if i % 2 == 0 else r * inner
        a = -math.pi / 2 + i * math.pi / points
        (ctx.move_to if i == 0 else ctx.line_to)(x + rr * math.cos(a), y + rr * math.sin(a))
    ctx.close_path(); rgb(ctx, c); ctx.fill()


def text(ctx, s, cx, cy, size, c, outline=None, font="DejaVu Serif", bold=True, italic=False, c2=None, shadow=True):
    ctx.select_font_face(font, cairo.FONT_SLANT_ITALIC if italic else cairo.FONT_SLANT_NORMAL,
                         cairo.FONT_WEIGHT_BOLD if bold else cairo.FONT_WEIGHT_NORMAL)
    ctx.set_font_size(size)
    xb, yb, w, h, xa, ya = ctx.text_extents(s)
    x0, y0 = cx - w / 2 - xb, cy - h / 2 - yb
    if shadow:                                              # soft shadow
        for k, a in ((0.09, 0.18), (0.06, 0.25), (0.035, 0.35)):
            ctx.new_path(); ctx.move_to(x0 + size * 0.05, y0 + size * 0.07); ctx.text_path(s)
            ctx.set_source_rgba(0, 0, 0, a); ctx.set_line_width(size * k); ctx.set_line_join(cairo.LINE_JOIN_ROUND); ctx.stroke_preserve(); ctx.fill()
    ctx.new_path(); ctx.move_to(x0, y0); ctx.text_path(s)
    if outline:
        rgb(ctx, outline); ctx.set_line_width(size * 0.13); ctx.set_line_join(cairo.LINE_JOIN_ROUND); ctx.stroke_preserve()
    if c2:                                                  # vertical gradient fill
        g = cairo.LinearGradient(0, cy - h / 2, 0, cy + h / 2)
        g.add_color_stop_rgb(0, *c); g.add_color_stop_rgb(1, *c2); ctx.set_source(g)
    else:
        rgb(ctx, c)
    ctx.fill_preserve()
    hl = cairo.LinearGradient(0, cy - h / 2, 0, cy)          # glossy top
    hl.add_color_stop_rgba(0, 1, 1, 1, 0.35); hl.add_color_stop_rgba(1, 1, 1, 1, 0)
    ctx.set_source(hl); ctx.fill()


def fit_text(ctx, s, cx, cy, maxw, size, c, outline=None, **kw):
    ctx.select_font_face(kw.get("font", "DejaVu Serif"), cairo.FONT_SLANT_ITALIC if kw.get("italic") else cairo.FONT_SLANT_NORMAL, cairo.FONT_WEIGHT_BOLD)
    ctx.set_font_size(size)
    w = ctx.text_extents(s)[2] + size * 0.15
    if w > maxw:
        size *= maxw / w
    text(ctx, s, cx, cy, size, c, outline, **kw)


def sky(ctx, top, bottom):
    g = cairo.LinearGradient(0, 0, 0, H)
    g.add_color_stop_rgb(0, *top); g.add_color_stop_rgb(1, *bottom)
    ctx.rectangle(0, 0, W, H); ctx.set_source(g); ctx.fill()


def tree(ctx, x, base, h, c=(0.1, 0.5, 0.22)):
    for k, (y0, w) in enumerate(((0.0, 0.35), (0.25, 0.45), (0.5, 0.55))):
        ctx.move_to(x, base - h + y0 * h); ctx.line_to(x - w * h / 2, base - h + (y0 + 0.4) * h); ctx.line_to(x + w * h / 2, base - h + (y0 + 0.4) * h)
        ctx.close_path(); rgb(ctx, c); ctx.fill()
        ctx.move_to(x - w * h / 2, base - h + (y0 + 0.4) * h); ctx.line_to(x + w * h / 2, base - h + (y0 + 0.4) * h)
        rgb(ctx, (1, 1, 1), 0.9); ctx.set_line_width(h * 0.04); ctx.stroke()
    ctx.rectangle(x - h * 0.05, base - h * 0.1, h * 0.1, h * 0.1); rgb(ctx, (0.4, 0.25, 0.1)); ctx.fill()


def house(ctx, x, base, w, c):
    h = w * 0.7
    ctx.rectangle(x, base - h, w, h); rgb(ctx, c); ctx.fill()
    ctx.move_to(x - w * 0.1, base - h); ctx.line_to(x + w / 2, base - h - w * 0.45); ctx.line_to(x + w * 1.1, base - h); ctx.close_path()
    rgb(ctx, (0.95, 0.97, 1)); ctx.fill()
    for wx in (0.2, 0.6):
        ctx.rectangle(x + wx * w, base - h * 0.7, w * 0.2, h * 0.25); rgb(ctx, (1, 0.85, 0.35)); ctx.fill()
    ctx.rectangle(x + w * 0.42, base - h * 0.4, w * 0.16, h * 0.4); rgb(ctx, (0.35, 0.2, 0.1)); ctx.fill()


def reindeer(ctx, x, y, s):
    body = (0.55, 0.34, 0.16)
    ctx.save(); ctx.translate(x, y); ctx.scale(s, s)
    ctx.save(); ctx.scale(1.6, 0.8); ctx.arc(0, 0, 10, 0, 2 * math.pi); ctx.restore(); rgb(ctx, body); ctx.fill()
    for lx, ang in ((-10, 0.9), (-5, 1.3), (8, 2.0), (13, 2.3)):          # legs mid-leap
        ctx.move_to(lx, 4); ctx.line_to(lx + 9 * math.cos(ang), 4 + 9 * math.sin(ang)); rgb(ctx, body); ctx.set_line_width(2.6); ctx.set_line_cap(cairo.LINE_CAP_ROUND); ctx.stroke()
    ctx.move_to(12, -3); ctx.line_to(19, -12); rgb(ctx, body); ctx.set_line_width(5); ctx.stroke()   # neck
    ctx.save(); ctx.translate(22, -14); ctx.scale(1.3, 0.85); ctx.arc(0, 0, 5, 0, 2 * math.pi); ctx.restore(); rgb(ctx, body); ctx.fill()
    for ax in ((18, -18, 14, -27), (21, -18, 24, -28)):                   # antlers
        ctx.move_to(ax[0], ax[1]); ctx.line_to(ax[2], ax[3]); rgb(ctx, (0.85, 0.7, 0.45)); ctx.set_line_width(1.8); ctx.stroke()
    ctx.move_to(15.5, -23); ctx.line_to(12, -25); ctx.stroke(); ctx.move_to(23, -24); ctx.line_to(27, -26); ctx.stroke()
    ctx.restore()


def sleigh_santa(ctx, x, y, s):
    ctx.save(); ctx.translate(x, y); ctx.scale(s, s)
    # Santa
    circle(ctx, 4, -20, 7, (1.0, 0.82, 0.68))
    ctx.move_to(-3, -24); ctx.line_to(4, -38); ctx.line_to(11, -24); ctx.close_path(); rgb(ctx, (0.85, 0.1, 0.1)); ctx.fill()
    circle(ctx, 4, -38, 2.5, (1, 1, 1)); ctx.rectangle(-4, -26, 16, 4); rgb(ctx, (1, 1, 1)); ctx.fill()
    ctx.move_to(-3, -18); ctx.curve_to(-2, -8, 10, -8, 11, -18); rgb(ctx, (1, 1, 1)); ctx.fill()
    ctx.rectangle(-8, -14, 22, 12); rgb(ctx, (0.85, 0.1, 0.1)); ctx.fill()
    # sack
    circle(ctx, -14, -14, 8, (0.6, 0.4, 0.2)); circle(ctx, -14, -23, 3, (0.85, 0.1, 0.5)); circle(ctx, -9, -22, 2.6, (0.2, 0.6, 1))
    # sleigh
    ctx.move_to(-24, -10); ctx.line_to(18, -10); ctx.curve_to(28, -10, 28, 4, 18, 4); ctx.line_to(-20, 4); ctx.close_path()
    rgb(ctx, (0.8, 0.08, 0.1)); ctx.fill()
    ctx.rectangle(-22, -8, 30, 3); rgb(ctx, (1, 0.78, 0.1)); ctx.fill()
    ctx.move_to(-28, 11); ctx.line_to(22, 11); ctx.curve_to(32, 11, 32, 2, 26, 2); rgb(ctx, (1, 0.78, 0.1)); ctx.set_line_width(2.4); ctx.stroke()
    for sx in (-14, 12):
        ctx.move_to(sx, 4); ctx.line_to(sx, 11); ctx.stroke()
    ctx.restore()


def christmas(ctx):
    rnd = random.Random(24)
    sky(ctx, (0.01, 0.03, 0.12), (0.1, 0.18, 0.42))
    for band, col in ((0.18, (0.2, 0.9, 0.6)), (0.3, (0.3, 0.6, 1.0))):              # a soft aurora
        ctx.move_to(0, TH * band)
        for i in range(9):
            ctx.curve_to(W * (i + 0.3) / 8, TH * (band - 0.12), W * (i + 0.7) / 8, TH * (band + 0.12), W * (i + 1) / 8, TH * band)
        ctx.set_source_rgba(*col, 0.10); ctx.set_line_width(TH * 0.22); ctx.stroke()
    for _ in range(90):
        x, y, r = rnd.uniform(0, W), rnd.uniform(0, H * 0.6), rnd.uniform(0.5, 1.5) * TH / 90
        circle(ctx, x, y, r, (1, 1, 0.92), rnd.uniform(0.5, 1))
        if rnd.random() < 0.15: glow(ctx, x, y, r * 5, (0.8, 0.9, 1), 0.5)
    mx, my = W - GW * 0.14, TH * 0.36                                                   # moon with its glow
    glow(ctx, mx, my, TH * 0.75, (1, 0.95, 0.75), 0.35)
    g = cairo.RadialGradient(mx - TH * 0.06, my - TH * 0.06, 0, mx, my, TH * 0.22)
    g.add_color_stop_rgb(0, 1, 1, 0.95); g.add_color_stop_rgb(1, 0.95, 0.88, 0.65)
    ctx.arc(mx, my, TH * 0.22, 0, 2 * math.pi); ctx.set_source(g); ctx.fill()
    for cx_, cy_, cr in ((-0.07, 0.03, 0.04), (0.05, -0.06, 0.03), (0.04, 0.08, 0.025)):
        circle(ctx, mx + cx_ * TH, my + cy_ * TH, cr * TH, (0.85, 0.78, 0.55), 0.5)
    glow(ctx, GW * 0.12, TH * 0.3, TH * 0.4, (1, 0.85, 0.3), 0.5)
    star(ctx, GW * 0.12, TH * 0.3, TH * 0.13, (1, 0.85, 0.3))
    # Santa's sleigh and reindeer flying across the top row, a trail of sparkles behind
    s = TH / 75.0
    for k in range(4):
        reindeer(ctx, W * (0.73 - k * 0.11), TH * (0.52 + k * 0.03), s * 1.05)
    ctx.move_to(W * 0.74, TH * 0.42); ctx.line_to(W * 0.33, TH * 0.55); rgb(ctx, (0.85, 0.7, 0.3)); ctx.set_line_width(1.2 * s); ctx.stroke()
    glow(ctx, W * 0.26, TH * 0.55, TH * 0.6, (1, 0.9, 0.6), 0.3)
    sleigh_santa(ctx, W * 0.26, TH * 0.66, s * 1.25)
    glow(ctx, W * 0.73 + 22 * s * 1.05, TH * 0.52 - 14 * s * 1.05, TH * 0.12, (1, 0.2, 0.2), 0.9)   # Rudolph's nose
    circle(ctx, W * 0.73 + 26 * s * 1.05, TH * 0.52 - 14 * s * 1.05, 2.2 * s, (1, 0.15, 0.1))
    for k in range(18):
        x = W * 0.18 - k * W * 0.009; y = TH * 0.72 + math.sin(k * 0.7) * TH * 0.06 + k * TH * 0.012
        star(ctx, x, y, TH * (0.04 - k * 0.0015), (1, 0.9, 0.5), 4, 0.35)
    # snowy hills, trees and houses along the bottom row
    ctx.move_to(0, H); ctx.line_to(0, TH * 1.55)
    for i in range(13):
        ctx.curve_to(W * (i / 12 - 0.04), TH * 1.4, W * (i / 12 + 0.04), TH * 1.4, W * (i + 1) / 12, TH * (1.5 + 0.08 * math.sin(i * 1.3)))
    ctx.line_to(W, H); ctx.close_path(); rgb(ctx, (0.92, 0.95, 1)); ctx.fill()
    for x, hh in ((0.03, 0.55), (0.47, 0.5), (0.53, 0.62), (0.97, 0.58)):
        tree(ctx, W * x, TH * 1.95, TH * hh)
    for x, c in ((0.4, (0.75, 0.25, 0.2)), (0.6, (0.3, 0.45, 0.7))):
        house(ctx, W * x - TH * 0.18, TH * 1.97, TH * 0.36, c)
        glow(ctx, W * x, TH * 1.85, TH * 0.35, (1, 0.8, 0.35), 0.35)
    for _ in range(90):
        circle(ctx, rnd.uniform(0, W), rnd.uniform(0, H), rnd.uniform(0.7, 1.8), (1, 1, 1), rnd.uniform(0.5, 0.95))   # falling snow
    # the greeting: one word per group of three keys, on the bottom row
    fit_text(ctx, "Merry", LEFT_C, TH * 1.52, GW * 0.9, TH * 0.66, (0.95, 0.15, 0.15), (1, 0.85, 0.35), italic=True, c2=(0.6, 0.02, 0.06))
    fit_text(ctx, "Christmas", RIGHT_C, TH * 1.52, GW * 0.92, TH * 0.66, (0.95, 0.15, 0.15), (1, 0.85, 0.35), italic=True, c2=(0.6, 0.02, 0.06))


def firework(ctx, x, y, r, c, rays, rnd):
    for i in range(rays):
        a = i * 2 * math.pi / rays + rnd.uniform(-0.05, 0.05)
        rr = r * rnd.uniform(0.85, 1.05)
        g = cairo.LinearGradient(x, y, x + rr * math.cos(a), y + rr * math.sin(a))
        g.add_color_stop_rgba(0, c[0], c[1], c[2], 0); g.add_color_stop_rgba(1, c[0], c[1], c[2], 1)
        ctx.move_to(x + rr * 0.25 * math.cos(a), y + rr * 0.25 * math.sin(a)); ctx.line_to(x + rr * math.cos(a), y + rr * math.sin(a))
        ctx.set_source(g); ctx.set_line_width(max(1.0, r * 0.05)); ctx.set_line_cap(cairo.LINE_CAP_ROUND); ctx.stroke()
        circle(ctx, x + rr * 1.06 * math.cos(a), y + rr * 1.06 * math.sin(a), max(0.9, r * 0.045), (1, 1, 0.9))
    circle(ctx, x, y, r * 0.08, (1, 1, 1))


def newyear(ctx, year):
    rnd = random.Random(2027)
    sky(ctx, (0.02, 0.02, 0.1), (0.18, 0.08, 0.3))
    for _ in range(50):
        circle(ctx, rnd.uniform(0, W), rnd.uniform(0, H * 0.7), rnd.uniform(0.5, 1.3), (1, 1, 1), rnd.uniform(0.3, 0.9))
    cols = [(1, 0.35, 0.6), (1, 0.8, 0.2), (0.35, 0.75, 1), (0.6, 1, 0.5), (0.8, 0.5, 1), (1, 0.55, 0.2)]
    for k, (fx, fy, fr) in enumerate(((0.07, 0.42, 0.42), (0.27, 0.3, 0.33), (0.46, 0.55, 0.3), (0.6, 0.32, 0.4), (0.8, 0.45, 0.36), (0.95, 0.25, 0.3))):
        glow(ctx, W * fx, TH * fy * 1.1, TH * fr * 1.5, cols[k], 0.35)
        firework(ctx, W * fx, TH * fy * 1.1, TH * fr, cols[k], 18, rnd)
    # city skyline along the bottom row
    x = 0
    ctx.move_to(0, H)
    while x < W:
        bw = rnd.uniform(TW * 0.18, TW * 0.4); bh = rnd.uniform(TH * 0.25, TH * 0.65)
        ctx.rectangle(x, H - bh, bw, bh); rgb(ctx, (0.08, 0.06, 0.16)); ctx.fill()
        for wy in range(int(bh // (TH * 0.1))):
            for wx in range(int(bw // (TW * 0.08))):
                if rnd.random() < 0.45:
                    ctx.rectangle(x + 3 + wx * TW * 0.08, H - bh + 4 + wy * TH * 0.1, TW * 0.03, TH * 0.035)
                    rgb(ctx, (1, 0.85, 0.4), 0.85); ctx.fill()
        x += bw + rnd.uniform(1, 4)
    for _ in range(60):                                                                 # confetti
        ctx.save(); ctx.translate(rnd.uniform(0, W), rnd.uniform(TH * 0.9, H * 0.85)); ctx.rotate(rnd.uniform(0, 3))
        ctx.rectangle(-TH * 0.025, -TH * 0.01, TH * 0.05, TH * 0.02); rgb(ctx, cols[rnd.randrange(len(cols))]); ctx.fill(); ctx.restore()
    for x in (LEFT_C, RIGHT_C):
        glow(ctx, x, TH * 1.5, GW * 0.5, (0.9, 0.4, 1), 0.25)
    fit_text(ctx, "Happy", LEFT_C, TH * 1.5, GW * 0.88, TH * 0.62, (1, 0.93, 0.55), (0.35, 0.05, 0.35), font="DejaVu Sans", c2=(0.95, 0.6, 0.1))
    fit_text(ctx, "New Year", RIGHT_C, TH * 1.5, GW * 0.9, TH * 0.62, (1, 0.93, 0.55), (0.35, 0.05, 0.35), font="DejaVu Sans", c2=(0.95, 0.6, 0.1))
    # the year, top row of the middle keys of each group would cut it - it sits whole in the left group's middle key
    glow(ctx, LEFT_C, TH * 0.5, TW * 0.9, (1, 0.8, 0.3), 0.4)
    fit_text(ctx, str(year), LEFT_C, TH * 0.5, TW * 0.92, TH * 0.5, (1, 0.95, 0.6), (0.4, 0.1, 0.0), font="DejaVu Sans", c2=(1, 0.65, 0.1))


def render(kind, out, year):
    surf = cairo.ImageSurface(cairo.FORMAT_ARGB32, W, H)
    ctx = cairo.Context(surf)
    christmas(ctx) if kind == "christmas" else newyear(ctx, year)
    # the whole scene with the keys' gaps shown (for the preview)
    shown = cairo.ImageSurface(cairo.FORMAT_ARGB32, W, H)
    sc = cairo.Context(shown); sc.set_source_rgb(0.1, 0.1, 0.12); sc.paint()
    for i in range(12):
        x, y, w, h = tile_rect(i)
        sc.save(); sc.rectangle(x, y, w, h); sc.clip(); sc.set_source_surface(surf, 0, 0); sc.paint(); sc.restore()
        tile = cairo.ImageSurface(cairo.FORMAT_ARGB32, w, h)
        tc = cairo.Context(tile); tc.set_source_surface(surf, -x, -y); tc.paint()
        tile.write_to_png(os.path.join(out, f"banner-{kind}-{i + 1}.png"))
    shown.write_to_png(os.path.join(out, f"banner-{kind}.png"))


if __name__ == "__main__":
    out = sys.argv[1]
    os.makedirs(out, exist_ok=True)
    for k in ("christmas", "newyear"):
        render(k, out, 2027)
    print("tiles", TW, "x", TH, "scene", W, "x", H)
