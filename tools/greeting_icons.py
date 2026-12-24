#!/usr/bin/env python3
"""KOCH 3Dconnexion Keys - draws the season greeting's 24 key icons (Christmas, New Year) as 24x24 PNGs.

Drawn on a 24-unit grid with cairo (antialiased), transparent background - like Alibre's own icons on the
SpaceMouse Enterprise's LCD keys. Run: python3 tools/greeting_icons.py <out folder> [scale]
(scale 1 = the 24 px the keys get; a bigger scale only for the preview page).
"""
import math, os, sys
import cairocffi as cairo

RED = (0.85, 0.12, 0.12); DARKRED = (0.6, 0.05, 0.08); WHITE = (1, 1, 1); SKIN = (1.0, 0.82, 0.68)
GREEN = (0.12, 0.62, 0.25); DARKGREEN = (0.05, 0.42, 0.15); GOLD = (1.0, 0.78, 0.1); BROWN = (0.55, 0.32, 0.12)
BLUE = (0.35, 0.65, 1.0); PALE = (0.85, 0.93, 1.0); BLACK = (0.1, 0.1, 0.1); GREY = (0.6, 0.6, 0.65)
PINK = (1.0, 0.35, 0.6); PURPLE = (0.6, 0.4, 0.95); ORANGE = (1.0, 0.55, 0.1)


def c(ctx, rgb, a=1.0):
    ctx.set_source_rgba(*rgb, a)


def circle(ctx, x, y, r, rgb):
    ctx.arc(x, y, r, 0, 2 * math.pi); c(ctx, rgb); ctx.fill()


def poly(ctx, pts, rgb):
    ctx.move_to(*pts[0])
    for p in pts[1:]:
        ctx.line_to(*p)
    ctx.close_path(); c(ctx, rgb); ctx.fill()


def line(ctx, pts, rgb, w):
    ctx.move_to(*pts[0])
    for p in pts[1:]:
        ctx.line_to(*p)
    c(ctx, rgb); ctx.set_line_width(w); ctx.set_line_cap(cairo.LINE_CAP_ROUND); ctx.set_line_join(cairo.LINE_JOIN_ROUND); ctx.stroke()


def rrect(ctx, x, y, w, h, r, rgb):
    ctx.new_sub_path()
    ctx.arc(x + w - r, y + r, r, -math.pi / 2, 0); ctx.arc(x + w - r, y + h - r, r, 0, math.pi / 2)
    ctx.arc(x + r, y + h - r, r, math.pi / 2, math.pi); ctx.arc(x + r, y + r, r, math.pi, 1.5 * math.pi)
    ctx.close_path(); c(ctx, rgb); ctx.fill()


def star(ctx, x, y, r, rgb, points=5, inner=0.45, rot=-math.pi / 2):
    pts = []
    for i in range(points * 2):
        rr = r if i % 2 == 0 else r * inner
        a = rot + i * math.pi / points
        pts.append((x + rr * math.cos(a), y + rr * math.sin(a)))
    poly(ctx, pts, rgb)


# ---------------------------------------------------------------- Christmas

def santa(ctx):
    poly(ctx, [(5, 10), (12, 1.5), (19, 10)], RED)                 # hat
    circle(ctx, 12.5, 2, 1.8, WHITE)                               # bobble
    circle(ctx, 12, 13, 5.2, SKIN)                                 # face
    rrect(ctx, 4, 9, 16, 3, 1.5, WHITE)                            # hat brim
    ctx.move_to(5.5, 14); ctx.curve_to(6, 23, 18, 23, 18.5, 14)    # beard
    ctx.curve_to(15, 17, 9, 17, 5.5, 14); c(ctx, WHITE); ctx.fill()
    circle(ctx, 10, 13.5, 0.9, BLACK); circle(ctx, 14, 13.5, 0.9, BLACK)
    circle(ctx, 12, 15.3, 1.2, (0.95, 0.5, 0.45))                  # nose


def sleigh(ctx):
    ctx.move_to(3, 8); ctx.line_to(16, 8); ctx.curve_to(20, 8, 20, 16, 16, 16); ctx.line_to(5, 16); ctx.close_path()
    c(ctx, RED); ctx.fill()
    rrect(ctx, 3, 9.5, 11, 2, 1, GOLD)
    line(ctx, [(2, 20), (18, 20)], GOLD, 1.6)                      # runner
    ctx.arc(19, 17, 3, -math.pi / 2, math.pi / 2); c(ctx, GOLD); ctx.set_line_width(1.6); ctx.stroke()
    line(ctx, [(6, 16), (6, 20)], GOLD, 1.3); line(ctx, [(14, 16), (14, 20)], GOLD, 1.3)
    rrect(ctx, 6, 3, 6, 5.5, 1, GREEN); line(ctx, [(9, 3), (9, 8.5)], GOLD, 1); line(ctx, [(6, 5.5), (12, 5.5)], GOLD, 1)   # gift on it


def reindeer(ctx):
    line(ctx, [(8, 7), (6, 2)], BROWN, 1.3); line(ctx, [(7, 4), (4, 3)], BROWN, 1.2)       # antlers
    line(ctx, [(16, 7), (18, 2)], BROWN, 1.3); line(ctx, [(17, 4), (20, 3)], BROWN, 1.2)
    ctx.save(); ctx.translate(12, 14); ctx.scale(1, 1.25); ctx.arc(0, 0, 6, 0, 2 * math.pi); ctx.restore()
    c(ctx, (0.68, 0.42, 0.2)); ctx.fill()
    circle(ctx, 5.5, 10, 2, (0.68, 0.42, 0.2)); circle(ctx, 18.5, 10, 2, (0.68, 0.42, 0.2))  # ears
    ctx.save(); ctx.translate(12, 18.5); ctx.scale(1.2, 1); ctx.arc(0, 0, 3.5, 0, 2 * math.pi); ctx.restore()
    c(ctx, (0.9, 0.75, 0.55)); ctx.fill()
    circle(ctx, 9.5, 12.5, 1, BLACK); circle(ctx, 14.5, 12.5, 1, BLACK)
    circle(ctx, 12, 19.5, 2.2, RED)                                # red nose
    circle(ctx, 11.3, 18.8, 0.6, (1, 0.6, 0.6))


def tree(ctx, y0=0):
    poly(ctx, [(12, 2 + y0), (5, 11 + y0), (19, 11 + y0)], GREEN)
    poly(ctx, [(12, 6 + y0), (3.5, 16 + y0), (20.5, 16 + y0)], GREEN)
    poly(ctx, [(12, 10 + y0), (2, 20 + y0), (22, 20 + y0)], DARKGREEN)
    rrect(ctx, 10, 20 + y0, 4, 3, 0.5, BROWN)
    star(ctx, 12, 2.5 + y0, 2.6, GOLD)
    for x, y, col in [(9, 10, RED), (15, 13, BLUE), (8, 17, GOLD), (16, 18, RED), (12, 15, PINK)]:
        circle(ctx, x, y + y0, 1.1, col)


def christmas_star(ctx):
    star(ctx, 12, 12, 10.5, GOLD, inner=0.42)
    star(ctx, 12, 12, 5, (1, 0.95, 0.6), inner=0.42)
    for a in range(4):
        ang = a * math.pi / 2 + math.pi / 4
        line(ctx, [(12 + 7 * math.cos(ang), 12 + 7 * math.sin(ang)), (12 + 10.5 * math.cos(ang), 12 + 10.5 * math.sin(ang))], (1, 0.95, 0.6), 0.8)


def gift(ctx):
    rrect(ctx, 3, 9, 18, 13, 1.2, RED)
    rrect(ctx, 2, 7, 20, 4, 1, DARKRED)
    rrect(ctx, 10.5, 7, 3, 15, 0.3, GOLD)
    ctx.save(); ctx.translate(9, 5); ctx.rotate(-0.5); ctx.scale(1, 0.55); ctx.arc(0, 0, 3.5, 0, 2 * math.pi); ctx.restore()
    c(ctx, GOLD); ctx.fill()
    ctx.save(); ctx.translate(15, 5); ctx.rotate(0.5); ctx.scale(1, 0.55); ctx.arc(0, 0, 3.5, 0, 2 * math.pi); ctx.restore()
    c(ctx, GOLD); ctx.fill()
    circle(ctx, 12, 6.5, 1.6, (0.95, 0.65, 0.05))


def snowflake(ctx):
    for a in range(6):
        ang = a * math.pi / 3
        ex, ey = 12 + 10 * math.cos(ang), 12 + 10 * math.sin(ang)
        line(ctx, [(12, 12), (ex, ey)], PALE, 1.6)
        for d in (5.5, 8):
            mx, my = 12 + d * math.cos(ang), 12 + d * math.sin(ang)
            for s in (-1, 1):
                a2 = ang + s * math.pi / 4
                line(ctx, [(mx, my), (mx + 2.6 * math.cos(a2), my + 2.6 * math.sin(a2))], BLUE, 1.2)
    circle(ctx, 12, 12, 2, WHITE)


def stocking(ctx):
    ctx.move_to(8, 6); ctx.line_to(16, 6); ctx.line_to(16, 15); ctx.curve_to(16, 19, 13, 22, 8, 22)
    ctx.curve_to(3, 22, 2, 16, 6, 15.5); ctx.line_to(8, 15); ctx.close_path(); c(ctx, RED); ctx.fill()
    rrect(ctx, 6.5, 2, 11, 5, 1.5, WHITE)
    circle(ctx, 4.8, 19.5, 2.6, WHITE)                             # toe patch
    star(ctx, 12, 12, 2.6, GOLD)
    line(ctx, [(16.5, 3), (19, 1.5)], GREEN, 1.2)                  # candy cane peeking
    line(ctx, [(17, 3), (17.5, 8)], RED, 1.6)


def holly(ctx):
    for ang in (-0.6, 0.6, math.pi + 0.0):
        ctx.save(); ctx.translate(12, 13); ctx.rotate(ang - math.pi / 2)
        ctx.move_to(0, 0)
        ctx.curve_to(3, -3, 3, -7, 0, -10); ctx.curve_to(-3, -7, -3, -3, 0, 0)
        ctx.restore(); c(ctx, GREEN); ctx.fill()
        ctx.save(); ctx.translate(12, 13); ctx.rotate(ang - math.pi / 2)
        line(ctx, [(0, 0), (0, -9)], DARKGREEN, 0.7); ctx.restore()
    for x, y in ((10, 12), (14, 12), (12, 15)):
        circle(ctx, x, y, 2.3, RED); circle(ctx, x - 0.7, y - 0.7, 0.6, (1, 0.6, 0.6))


def ornament(ctx):
    line(ctx, [(12, 0.5), (12, 4)], GREY, 0.9)
    rrect(ctx, 9.5, 3.5, 5, 3, 0.8, GOLD)
    circle(ctx, 12, 14, 8.5, BLUE)
    ctx.save(); ctx.arc(12, 14, 8.5, 0, 2 * math.pi); ctx.clip()
    rrect(ctx, 2, 11.5, 20, 2.2, 0, WHITE); rrect(ctx, 2, 15.5, 20, 1.2, 0, GOLD)
    ctx.restore()
    circle(ctx, 8.5, 10.5, 1.8, (1, 1, 1))
    ctx.arc(12, 14, 8.5, 0, 2 * math.pi); c(ctx, (0.15, 0.35, 0.8)); ctx.set_line_width(0.8); ctx.stroke()


def candle(ctx):
    ctx.move_to(12, 2); ctx.curve_to(16, 7, 14.5, 10, 12, 10); ctx.curve_to(9.5, 10, 8, 7, 12, 2)
    c(ctx, ORANGE); ctx.fill()
    ctx.move_to(12, 5); ctx.curve_to(13.8, 7.5, 13, 9, 12, 9); ctx.curve_to(11, 9, 10.2, 7.5, 12, 5)
    c(ctx, (1, 0.95, 0.5)); ctx.fill()
    rrect(ctx, 8.5, 10.5, 7, 11.5, 1, WHITE)
    rrect(ctx, 9.5, 10.5, 1.4, 6, 0.7, (0.9, 0.9, 0.95))
    ctx.move_to(4, 22); ctx.curve_to(6, 18, 9, 22, 12, 21); ctx.curve_to(15, 22, 18, 18, 20, 22)
    ctx.close_path(); c(ctx, GREEN); ctx.fill()
    circle(ctx, 6.5, 21, 1.3, RED); circle(ctx, 17.5, 21, 1.3, RED)


def bell(ctx):
    ctx.move_to(12, 3); ctx.curve_to(18, 3, 18, 9, 18, 14); ctx.curve_to(18, 16, 21, 17, 21, 18.5)
    ctx.line_to(3, 18.5); ctx.curve_to(3, 17, 6, 16, 6, 14); ctx.curve_to(6, 9, 6, 3, 12, 3); ctx.close_path()
    c(ctx, GOLD); ctx.fill()
    ctx.move_to(9, 6); ctx.curve_to(8, 9, 8, 12, 8, 14); c(ctx, (1, 0.95, 0.65)); ctx.set_line_width(1.4); ctx.stroke()
    circle(ctx, 12, 20.5, 2.2, (0.85, 0.6, 0.05))
    ctx.move_to(7, 2); ctx.curve_to(9, 4.5, 15, 4.5, 17, 2); c(ctx, RED); ctx.set_line_width(2); ctx.stroke()
    circle(ctx, 12, 3, 1.6, RED)


# ---------------------------------------------------------------- New Year

def burst(ctx, x, y, r, rgb, rays=12):
    for i in range(rays):
        a = i * 2 * math.pi / rays
        line(ctx, [(x + r * 0.35 * math.cos(a), y + r * 0.35 * math.sin(a)), (x + r * math.cos(a), y + r * math.sin(a))], rgb, 1.1)
        circle(ctx, x + r * 1.1 * math.cos(a), y + r * 1.1 * math.sin(a), 0.7, rgb)


def fireworks(ctx):
    burst(ctx, 9, 9, 7, PINK)
    burst(ctx, 17, 13, 5.5, GOLD, 10)
    burst(ctx, 8, 18, 4, BLUE, 8)
    circle(ctx, 9, 9, 1.2, WHITE)


def clock(ctx):
    circle(ctx, 12, 12, 10.5, GOLD)
    circle(ctx, 12, 12, 8.7, WHITE)
    for i in range(12):
        a = i * math.pi / 6
        r0 = 6.8 if i % 3 else 5.8
        line(ctx, [(12 + r0 * math.sin(a), 12 - r0 * math.cos(a)), (12 + 7.8 * math.sin(a), 12 - 7.8 * math.cos(a))], BLACK, 0.9 if i % 3 else 1.4)
    line(ctx, [(12, 12), (12, 5.2)], BLACK, 1.8)          # both hands at twelve
    line(ctx, [(12, 12), (12.4, 7.3)], RED, 1.1)
    circle(ctx, 12, 12, 1.3, RED)


def champagne(ctx):
    ctx.save(); ctx.translate(11, 13); ctx.rotate(-0.45)
    rrect(ctx, -4, -2, 8, 13, 2.5, (0.12, 0.45, 0.2))      # bottle
    rrect(ctx, -1.6, -9, 3.2, 8, 1, (0.12, 0.45, 0.2))
    rrect(ctx, -2, -10.5, 4, 3.5, 0.8, GOLD)               # foil
    rrect(ctx, -4, 2, 8, 5, 0.5, (0.95, 0.9, 0.75))        # label
    star(ctx, 0, 4.5, 1.8, GOLD)
    ctx.restore()
    for x, y, r in ((17, 4, 1.3), (19.5, 2.5, 0.9), (20.5, 6, 1.1), (15.5, 1.5, 0.8), (21.5, 9, 0.7)):
        circle(ctx, x, y, r, (1, 0.95, 0.6))
    rrect(ctx, 15.8, 3.6, 3, 2, 0.6, BROWN)                # cork flying
    for a in (0.3, 0.9, 1.5):
        line(ctx, [(17 + 1.5 * math.cos(a), 7.5 - 1.5 * math.sin(a)), (17 + 3 * math.cos(a), 7.5 - 3 * math.sin(a))], GOLD, 0.8)


def glass(ctx, x, rot):
    ctx.save(); ctx.translate(x, 12); ctx.rotate(rot)
    ctx.move_to(-3.5, -9); ctx.line_to(3.5, -9); ctx.line_to(2.2, 1); ctx.curve_to(1.5, 3, -1.5, 3, -2.2, 1); ctx.close_path()
    c(ctx, PALE); ctx.fill()
    ctx.move_to(-3.0, -5.5); ctx.line_to(3.0, -5.5); ctx.line_to(2.2, 1); ctx.curve_to(1.5, 3, -1.5, 3, -2.2, 1); ctx.close_path()
    c(ctx, GOLD); ctx.fill()
    line(ctx, [(0, 3), (0, 9)], PALE, 1.2); line(ctx, [(-3, 9.5), (3, 9.5)], PALE, 1.4)
    for yy in (-3, -1, 0.5):
        circle(ctx, -0.8 + (yy % 2), yy, 0.45, WHITE)
    ctx.restore()


def glasses(ctx):
    glass(ctx, 8, 0.3)
    glass(ctx, 16, -0.3)
    for a in (-0.6, 0, 0.6):
        line(ctx, [(12 + 2.5 * math.sin(a), 3 - 2.5 * math.cos(a) + 2), (12 + 4.5 * math.sin(a), 3 - 4.5 * math.cos(a) + 2)], GOLD, 0.9)


def rocket(ctx):
    ctx.save(); ctx.translate(12, 12); ctx.rotate(math.pi / 4)
    ctx.move_to(0, -10); ctx.curve_to(4, -6, 4, 2, 3, 5); ctx.line_to(-3, 5); ctx.curve_to(-4, 2, -4, -6, 0, -10); ctx.close_path()
    c(ctx, (0.92, 0.92, 0.95)); ctx.fill()
    circle(ctx, 0, -3, 1.8, BLUE)
    poly(ctx, [(-3, 1), (-6, 6), (-3, 5)], RED); poly(ctx, [(3, 1), (6, 6), (3, 5)], RED)
    poly(ctx, [(-2, 5), (2, 5), (0, 11)], ORANGE); poly(ctx, [(-1, 5), (1, 5), (0, 8.5)], (1, 0.95, 0.4))
    ctx.restore()
    for x, y in ((4, 18), (6, 21), (2, 15)):
        star(ctx, x, y, 1.4, GOLD, 4, 0.4)


def confetti(ctx):
    import random
    rnd = random.Random(4)
    cols = [PINK, GOLD, BLUE, GREEN, PURPLE, ORANGE, RED]
    for i in range(22):
        x, y = rnd.uniform(2, 22), rnd.uniform(2, 22)
        ctx.save(); ctx.translate(x, y); ctx.rotate(rnd.uniform(0, math.pi))
        if i % 3 == 0:
            ctx.arc(0, 0, 1.1, 0, 2 * math.pi); c(ctx, cols[i % len(cols)]); ctx.fill()
        else:
            rrect(ctx, -1.6, -0.6, 3.2, 1.2, 0.3, cols[i % len(cols)])
        ctx.restore()
    ctx.move_to(3, 21); ctx.curve_to(8, 14, 14, 20, 21, 11); c(ctx, GOLD); ctx.set_line_width(1.1); ctx.stroke()


def note(ctx, x=0, y=0, rgb=PURPLE):
    ctx.save(); ctx.translate(14 + x, 18 + y); ctx.rotate(-0.35); ctx.scale(1.25, 0.9); ctx.arc(0, 0, 3.2, 0, 2 * math.pi); ctx.restore()
    c(ctx, rgb); ctx.fill()
    line(ctx, [(17.6 + x, 16.5 + y), (17.6 + x, 3 + y)], rgb, 1.6)
    ctx.move_to(17.6 + x, 3 + y); ctx.curve_to(21 + x, 5 + y, 22 + x, 8 + y, 19.5 + x, 11 + y); c(ctx, rgb); ctx.set_line_width(1.6); ctx.stroke()


def notes(ctx):
    for x, rgb in ((-9, BLUE), (0, PURPLE)):
        ctx.save(); ctx.translate(8.5 + x + 2, 18); ctx.rotate(-0.35); ctx.scale(1.2, 0.85); ctx.arc(0, 0, 3, 0, 2 * math.pi); ctx.restore()
        c(ctx, rgb); ctx.fill()
    line(ctx, [(5.6, 16.6), (5.6, 4)], BLUE, 1.5); line(ctx, [(14.4, 16.6), (14.4, 2)], PURPLE, 1.5)
    poly(ctx, [(5, 3.2), (15, 1.2), (15, 4.4), (5, 6.4)], PURPLE)
    star(ctx, 20, 8, 2.4, GOLD, 4, 0.4)


def thistle(ctx):
    line(ctx, [(12, 23), (12, 13)], GREEN, 1.6)
    poly(ctx, [(12, 18), (5, 15), (8, 19.5)], GREEN); poly(ctx, [(12, 20), (19, 17), (16, 21.5)], GREEN)
    ctx.save(); ctx.translate(12, 13.5); ctx.scale(1, 0.85); ctx.arc(0, 0, 4.2, 0, 2 * math.pi); ctx.restore()
    c(ctx, (0.3, 0.55, 0.3)); ctx.fill()
    for i in range(5):
        for j in range(3):
            circle(ctx, 9.5 + i * 1.25, 12 + j * 1.6, 0.45, DARKGREEN)
    for i in range(11):
        a = math.pi + i * math.pi / 10
        line(ctx, [(12, 9.5), (12 + 6 * math.cos(a), 9.5 + 7 * math.sin(a))], PURPLE, 1.3)


def heart(ctx):
    ctx.move_to(12, 21); ctx.curve_to(2, 14, 1, 6, 7, 4.5); ctx.curve_to(10, 4, 12, 6, 12, 8)
    ctx.curve_to(12, 6, 14, 4, 17, 4.5); ctx.curve_to(23, 6, 22, 14, 12, 21); ctx.close_path()
    c(ctx, (0.92, 0.15, 0.3)); ctx.fill()
    ctx.move_to(6.5, 8); ctx.curve_to(6, 10, 7, 12, 8.5, 13); c(ctx, (1, 0.65, 0.7)); ctx.set_line_width(1.3); ctx.stroke()


def cup(ctx):
    for x, y in ((9, 4), (12, 2), (15, 4)):                        # steam
        ctx.move_to(x, y + 5); ctx.curve_to(x - 1.5, y + 3, x + 1.5, y + 2, x, y)
        c(ctx, GREY, 0.9); ctx.set_line_width(1); ctx.stroke()
    ctx.move_to(4, 10); ctx.line_to(18, 10); ctx.line_to(17, 19); ctx.curve_to(16.6, 21, 15, 21.5, 13, 21.5)
    ctx.line_to(9, 21.5); ctx.curve_to(7, 21.5, 5.4, 21, 5, 19); ctx.close_path(); c(ctx, RED); ctx.fill()
    ctx.arc(18.5, 14.5, 3, -math.pi / 2, math.pi / 2); c(ctx, RED); ctx.set_line_width(1.8); ctx.stroke()
    rrect(ctx, 4, 9, 14, 2, 1, (0.4, 0.22, 0.1))
    heart_small(ctx, 11, 16)
    rrect(ctx, 2, 21.5, 19, 1.6, 0.8, (0.85, 0.85, 0.85))


def heart_small(ctx, x, y):
    ctx.save(); ctx.translate(x, y); ctx.scale(0.25, 0.25); ctx.translate(-12, -12)
    ctx.move_to(12, 21); ctx.curve_to(2, 14, 1, 6, 7, 4.5); ctx.curve_to(10, 4, 12, 6, 12, 8)
    ctx.curve_to(12, 6, 14, 4, 17, 4.5); ctx.curve_to(23, 6, 22, 14, 12, 21); ctx.close_path(); ctx.restore()
    c(ctx, WHITE); ctx.fill()


def sparkle(ctx):
    star(ctx, 12, 12, 10, GOLD, 4, 0.22)
    star(ctx, 19, 5, 3.5, (1, 0.95, 0.6), 4, 0.25)
    star(ctx, 5, 19, 2.8, PINK, 4, 0.25)
    circle(ctx, 12, 12, 1.6, WHITE)


def sound_off(ctx):
    """A speaker with a red cross: the key that stops the music."""
    poly(ctx, [(3, 9), (8, 9), (14, 3.5), (14, 20.5), (8, 15), (3, 15)], (0.35, 0.38, 0.45))
    rrect(ctx, 3, 9, 5, 6, 0.8, (0.5, 0.53, 0.6))
    line(ctx, [(16.5, 8.5), (22, 15.5)], (0.9, 0.1, 0.1), 2.4)
    line(ctx, [(22, 8.5), (16.5, 15.5)], (0.9, 0.1, 0.1), 2.4)


def my_keys(ctx):
    """A U-turn arrow over a key: back to your own keys."""
    rrect(ctx, 3, 13, 18, 9, 2, (0.35, 0.38, 0.45))
    rrect(ctx, 4.5, 14.2, 15, 6, 1.4, (0.62, 0.65, 0.72))
    ctx.move_to(17, 11); ctx.line_to(17, 7); ctx.curve_to(17, 2.5, 8, 2.5, 8, 7); ctx.line_to(8, 9.5)
    c(ctx, (0.1, 0.45, 0.9)); ctx.set_line_width(2.4); ctx.set_line_cap(cairo.LINE_CAP_ROUND); ctx.stroke()
    poly(ctx, [(4.5, 8.5), (11.5, 8.5), (8, 12.5)], (0.1, 0.45, 0.9))


ICONS = {
    "stop": sound_off, "mykeys": my_keys,
    "xmas1": santa, "xmas2": sleigh, "xmas3": reindeer, "xmas4": tree, "xmas5": christmas_star, "xmas6": gift,
    "xmas7": snowflake, "xmas8": stocking, "xmas9": holly, "xmas10": ornament, "xmas11": candle, "xmas12": bell,
    "ny1": fireworks, "ny2": clock, "ny3": champagne, "ny4": glasses, "ny5": rocket, "ny6": confetti,
    "ny7": note, "ny8": notes, "ny9": thistle, "ny10": heart, "ny11": cup, "ny12": sparkle,
}


def draw(name, size):
    """The icon with a thin dark rim round it: 3DxWare puts it on a light grey key, where white and pale parts
    (snow, glass, candle, rocket) would vanish. The rim is the icon's own outline, drawn in dark grey under it."""
    icon = cairo.ImageSurface(cairo.FORMAT_ARGB32, size, size)
    ctx = cairo.Context(icon)
    ctx.scale(size / 24.0, size / 24.0)
    ICONS[name](ctx)
    surf = cairo.ImageSurface(cairo.FORMAT_ARGB32, size, size)
    c2 = cairo.Context(surf)
    r = size / 24.0 * 0.8
    for k in range(16):                                   # the outline: the icon's shape moved round in a small circle
        a = k * math.pi / 8
        c2.set_source_rgba(0.18, 0.18, 0.22, 0.75)
        c2.mask_surface(icon, r * math.cos(a), r * math.sin(a))
    c2.set_source_surface(icon, 0, 0); c2.paint()
    return surf


if __name__ == "__main__":
    out = sys.argv[1]
    scale = int(sys.argv[2]) if len(sys.argv) > 2 else 1
    os.makedirs(out, exist_ok=True)
    for n in ICONS:
        draw(n, 24 * scale).write_to_png(os.path.join(out, f"greeting-{n}.png"))
    if scale == 1:      # the invitation's big pictures (GreetingBubble.vb)
        draw("xmas1", 96).write_to_png(os.path.join(out, "greeting-big-xmas.png"))
        draw("ny1", 96).write_to_png(os.path.join(out, "greeting-big-ny.png"))
    print(len(ICONS), "icons")
