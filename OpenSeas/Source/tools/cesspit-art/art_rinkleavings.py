# Round 389 of the perfect cesspit: what was dropped on the drowned roller rink's maple (Graphic_Random, 128x128).
#   RinkLeavings/RinkLeavings{A,B,C}.png
#     A  a lost roller skate on its side, laces trailing, one wheel off and lying further on, scuff arcs on the boards
#     B  a striped popcorn carton tipped over and spilled, a paper cup on its side with its straw
#     C  a string of beads snapped and scattered in a long arc, and a hair ribbon tied in a bow
#   python art_rinkleavings.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

ROOT = sys.argv[1]
S = 4
W = 128 * S
OL = (30, 24, 22, 255)


def save(im, name):
    folder = os.path.join(ROOT, 'RinkLeavings')
    os.makedirs(folder, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(folder, 'RinkLeavings' + name + '.png'))


def sc(pts): return [(x * S, y * S) for x, y in pts]


def lerp(a, b, t):
    t = max(0.0, min(1.0, t))
    return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(len(a)))


def blurred(im, fn, r):
    lay = Image.new('RGBA', im.size, (0, 0, 0, 0))
    fn(ImageDraw.Draw(lay))
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(r * S)))


def shadow_poly(im, pts, dx=2, dy=3, a=110):
    blurred(im, lambda d: d.polygon(sc([(x + dx, y + dy) for x, y in pts]), fill=(40, 28, 18, a)), 1.6)


def shadow_ell(im, cx, cy, rx, ry, a=110):
    blurred(im, lambda d: d.ellipse(sc([(cx - rx + 2, cy - ry + 3), (cx + rx + 2, cy + ry + 3)]), fill=(40, 28, 18, a)), 1.6)


def scuffs(im, rnd, cx, cy, n):
    lay = Image.new('RGBA', im.size, (0, 0, 0, 0)); d = ImageDraw.Draw(lay)
    for k in range(n):
        r = rnd.uniform(18, 50); a0 = rnd.uniform(0, 360); sweep = rnd.uniform(30, 80)
        d.arc(sc([(cx - r, cy - r * 0.8), (cx + r, cy + r * 0.8)]), a0, a0 + sweep, fill=(70, 50, 34, 90), width=int(1.0 * S))
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(0.4 * S)))


def wheel(d, x, y, r, col=(226, 92, 70, 255)):
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col, outline=OL, width=int(1.0 * S))
    d.ellipse(sc([(x - r * 0.45, y - r * 0.45), (x + r * 0.45, y + r * 0.45)]), fill=(214, 214, 220, 255), outline=OL, width=int(0.8 * S))
    d.ellipse(sc([(x - r * 0.15, y - r * 0.15), (x + r * 0.15, y + r * 0.15)]), fill=OL)
    d.arc(sc([(x - r * 0.8, y - r * 0.8), (x + r * 0.8, y + r * 0.8)]), 200, 280, fill=(255, 200, 180, 255), width=int(1.0 * S))


def var_a():
    rnd = random.Random(1)
    im = Image.new('RGBA', (W, W), (0, 0, 0, 0))
    scuffs(im, rnd, 64, 64, 7)
    # the boot on its side, toe to the left; the sole plate and trucks under it, three wheels on, one gone
    boot = [(26, 70), (30, 50), (44, 46), (58, 30), (76, 26), (84, 32), (84, 70)]
    shadow_poly(im, boot + [(84, 80), (26, 80)])
    d = ImageDraw.Draw(im)
    d.rectangle(sc([(22, 70), (88, 76)]), fill=(150, 150, 158, 255), outline=OL, width=int(1.0 * S))      # the plate
    d.rectangle(sc([(80, 74), (92, 80)]), fill=(196, 60, 60, 255), outline=OL, width=int(1.0 * S))        # the toe stop... at the heel side? no: the brake
    d.polygon(sc(boot), fill=(240, 236, 226, 255), outline=OL)
    d.polygon(sc([(26, 70), (30, 58), (84, 58), (84, 70)]), fill=(218, 212, 198, 255), outline=OL)       # the sole edge
    d.polygon(sc([(58, 30), (76, 26), (84, 32), (84, 40), (60, 40)]), fill=(186, 60, 70, 255), outline=OL)   # the collar
    for k in range(5):
        y = 34 + k * 5
        d.line(sc([(46 + k * 2, y + 6), (58 + k * 1, y)]), fill=(250, 248, 240, 255), width=int(1.4 * S))
        d.ellipse(sc([(45 + k * 2, y + 5), (48 + k * 2, y + 8)]), fill=OL)
    # the laces trailing off across the boards
    d.line(sc([(52, 34), (40, 22), (30, 26), (18, 18)]), fill=OL, width=int(2.6 * S), joint='curve')
    d.line(sc([(52, 34), (40, 22), (30, 26), (18, 18)]), fill=(250, 248, 240, 255), width=int(1.4 * S), joint='curve')
    d.line(sc([(54, 34), (50, 18), (58, 10)]), fill=OL, width=int(2.6 * S), joint='curve')
    d.line(sc([(54, 34), (50, 18), (58, 10)]), fill=(250, 248, 240, 255), width=int(1.4 * S), joint='curve')
    for x in (30, 48, 66):
        wheel(d, x, 84, 7)
    d.rectangle(sc([(78, 78), (86, 82)]), fill=(150, 150, 158, 255), outline=OL)     # the bare axle where the wheel was
    # the wheel that came off, rolled away
    shadow_ell(im, 104, 104, 8, 8)
    d = ImageDraw.Draw(im)
    wheel(d, 104, 104, 8)
    return im


def var_b():
    rnd = random.Random(2)
    im = Image.new('RGBA', (W, W), (0, 0, 0, 0))
    # the spill first, then the carton over it
    for k in range(34):
        a = rnd.uniform(-0.7, 0.9); r = rnd.uniform(14, 52)
        x, y = 40 + math.cos(a) * r, 60 + math.sin(a) * r
        rr = rnd.uniform(2.0, 3.4)
        blob = Image.new('RGBA', im.size, (0, 0, 0, 0)); bd = ImageDraw.Draw(blob)
        for j in range(4):
            ox, oy = rnd.uniform(-rr * 0.5, rr * 0.5), rnd.uniform(-rr * 0.5, rr * 0.5)
            bd.ellipse(sc([(x + ox - rr * 0.6, y + oy - rr * 0.6), (x + ox + rr * 0.6, y + oy + rr * 0.6)]), fill=(252, 244, 214, 255))
        im.alpha_composite(blob)
        d = ImageDraw.Draw(im)
        d.ellipse(sc([(x - rr * 0.4, y - rr * 0.3), (x + rr * 0.1, y + rr * 0.2)]), fill=(232, 190, 100, 255))
    # the carton on its side: a tapering box, red and white stripes, its open mouth to the right
    box = [(10, 44), (40, 50), (40, 74), (12, 78)]
    shadow_poly(im, box)
    d = ImageDraw.Draw(im)
    d.polygon(sc(box), fill=(250, 246, 240, 255), outline=OL)
    for k in range(4):
        t0, t1 = k / 4.0 + 0.03, k / 4.0 + 0.14
        y0a, y1a = 44 + (78 - 44) * t0, 44 + (78 - 44) * t1
        d.polygon(sc([(10 + 2 * t0, 44 + 34 * t0), (40, 50 + 24 * t0), (40, 50 + 24 * t1), (10 + 2 * t1, 44 + 34 * t1)]), fill=(206, 40, 46, 255))
    d.polygon(sc(box), outline=OL, width=int(1.0 * S))
    d.ellipse(sc([(34, 48), (46, 76)]), fill=(80, 40, 30, 255), outline=OL)
    d.ellipse(sc([(36, 54), (44, 70)]), fill=(252, 244, 214, 255))
    # the paper cup on its side, its lid off, a straw
    cup = [(76, 92), (104, 86), (108, 102), (80, 110)]
    shadow_poly(im, cup)
    d = ImageDraw.Draw(im)
    d.polygon(sc(cup), fill=(236, 240, 250, 255), outline=OL)
    d.line(sc([(78, 100), (106, 94)]), fill=(70, 120, 200, 255), width=int(2.4 * S))
    d.ellipse(sc([(102, 84), (112, 104)]), fill=(200, 210, 228, 255), outline=OL)
    blurred(im, lambda dd: dd.ellipse(sc([(108, 88), (126, 108)]), fill=(150, 80, 40, 90)), 2)
    d = ImageDraw.Draw(im)
    d.line(sc([(90, 80), (118, 66)]), fill=OL, width=int(3 * S))
    d.line(sc([(90, 80), (118, 66)]), fill=(240, 240, 240, 255), width=int(1.8 * S))
    for k in range(4):
        x = 94 + k * 6
        d.line(sc([(x, 78 - k * 3), (x + 2, 77 - k * 3)]), fill=(200, 40, 50, 255), width=int(1.6 * S))
    return im


def var_c():
    rnd = random.Random(3)
    im = Image.new('RGBA', (W, W), (0, 0, 0, 0))
    cols = [(214, 60, 70), (60, 120, 210), (244, 200, 60), (90, 180, 110), (240, 240, 236), (170, 90, 200)]
    # the broken string, lying slack, beads still on part of it
    pts = [(16 + t * 50, 92 - 30 * math.sin(t * 2.6) + rnd.uniform(-1, 1)) for t in [i / 30.0 for i in range(31)]]
    d = ImageDraw.Draw(im)
    d.line(sc(pts), fill=(120, 100, 80, 220), width=int(0.8 * S))
    beads = [(pts[i][0], pts[i][1], cols[i % len(cols)]) for i in range(0, 20, 2)]
    # and the rest scattered off in an arc where they rolled
    for k in range(26):
        a = -1.3 + k * 0.09 + rnd.uniform(-0.05, 0.05); r = 30 + k * 1.6 + rnd.uniform(-4, 4)
        beads.append((60 + math.cos(a) * r, 74 + math.sin(a) * r, rnd.choice(cols)))
    for (x, y, c) in beads:
        shadow_ell(im, x, y, 2.6, 2.4, 90)
    d = ImageDraw.Draw(im)
    for (x, y, c) in beads:
        d.ellipse(sc([(x - 2.8, y - 2.8), (x + 2.8, y + 2.8)]), fill=c + (255,), outline=OL, width=int(0.7 * S))
        d.ellipse(sc([(x - 1.6, y - 1.8), (x - 0.4, y - 0.6)]), fill=(255, 255, 255, 220))
    # the hair ribbon, tied in a bow
    rib = (232, 110, 160, 255); rib2 = (190, 70, 120, 255)
    cx, cy = 34, 34
    shadow_poly(im, [(cx - 18, cy - 10), (cx + 18, cy - 10), (cx + 18, cy + 10), (cx - 18, cy + 10)], a=70)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(cx - 2, cy + 2), (cx - 10, cy + 22), (cx - 4, cy + 20), (cx - 1, cy + 26), (cx + 2, cy + 4)]), fill=rib2, outline=OL)
    d.polygon(sc([(cx + 2, cy + 2), (cx + 14, cy + 20), (cx + 8, cy + 20), (cx + 8, cy + 26), (cx - 1, cy + 4)]), fill=rib2, outline=OL)
    d.polygon(sc([(cx, cy), (cx - 18, cy - 10), (cx - 20, cy + 2), (cx - 14, cy + 8)]), fill=rib, outline=OL)
    d.polygon(sc([(cx, cy), (cx + 18, cy - 10), (cx + 20, cy + 2), (cx + 14, cy + 8)]), fill=rib, outline=OL)
    d.ellipse(sc([(cx - 4, cy - 4), (cx + 4, cy + 4)]), fill=rib2, outline=OL)
    d.line(sc([(cx - 16, cy - 6), (cx - 6, cy - 1)]), fill=(250, 180, 210, 255), width=int(1 * S))
    d.line(sc([(cx + 16, cy - 6), (cx + 6, cy - 1)]), fill=(250, 180, 210, 255), width=int(1 * S))
    return im


save(var_a(), 'A')
save(var_b(), 'B')
save(var_c(), 'C')
