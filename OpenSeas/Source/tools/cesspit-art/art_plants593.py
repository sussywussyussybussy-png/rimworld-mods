# Plants round 593 (14 Dec): four more drowned high-street shops that grew nothing get a plant of their own: wafer-cone
# weed (the drowned ice-cream parlour: Padina, peacock's tail, whose chalky fans roll up into banded funnels like wafer
# cones, some holding a round pastel scoop of sponge), shaving-brush weed (the drowned barber's: Penicillus, Neptune's
# shaving brush, a chalky white stalk with a soft green tuft on top, a row of them like brushes waiting in a rack), pill
# wrack (the drowned chemist's: bladder wrack, forked olive fronds with paired amber bladders as glossy as gel capsules)
# and pincushion weed (the drowned tailor's: Codium bursa, a velvet-green sea ball, stuck all over with little stalked
# polyps whose bright heads look like dressmaker's pins); three growing looks each (Plants/NAME/NAMEA..C, 256) and the
# harvest (Harvest/NAME, 128).
#   python art_plants593.py <OpenSeas Textures>/Cesspit
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_plants552.py')).read()
exec(src[src.index("import sys"):src.index("# ---------------- sucker kelp")])
from PIL import Image, ImageDraw, ImageFilter


def lw(w): return max(1, int(w * S))


def stalk(d, pts, col, w=2.6):
    d.line(sc(pts), fill=OL, width=lw(w + 1.6)); d.line(sc(pts), fill=col, width=lw(w))


def base(d, col, lines=None, horizontal=False, checks=None):
    d.ellipse(sc([(58, 222), (198, 246)]), fill=col, outline=OL)
    if checks:   # a chequered floor, squashed into the ellipse
        for i in range(10):
            for j in range(3):
                if (i + j) % 2: continue
                x0 = 66 + i * 12.4; y0 = 226 + j * 6
                cx, cy = x0 + 6, y0 + 3
                if ((cx - 128) / 70.0) ** 2 + ((cy - 234) / 12.0) ** 2 < 0.8:
                    d.rectangle(sc([(x0, y0), (x0 + 12.4, y0 + 6)]), fill=checks)
        d.ellipse(sc([(58, 222), (198, 246)]), outline=OL, width=lw(1.0))
    if lines:
        if horizontal:
            for y in range(226, 244, 5): d.line(sc([(66, y), (190, y)]), fill=lines, width=lw(0.8))
        else:
            for x in range(70, 190, 14): d.line(sc([(x, 224), (x - 2, 244)]), fill=lines, width=lw(0.8))


def glow(im, x, y, r, col, blur, n=256):
    g = new(n); ImageDraw.Draw(g).ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col)
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(blur * S)))


# ---------------- wafer-cone weed
WC, WCD, WCL = (196, 162, 100, 255), (132, 104, 56, 255), (236, 218, 160, 255)
SCOOPS = [((244, 170, 190, 255), (200, 120, 146, 255)), ((176, 228, 196, 255), (120, 180, 144, 255)),
          ((248, 236, 200, 255), (210, 190, 140, 255)), ((210, 170, 230, 255), (160, 120, 190, 255))]


def cone(im, x, y, h, w, lean, rnd, scoop=None):
    d = ImageDraw.Draw(im)
    stalk(d, [(x - lean * 0.15, y + 2), (x, y - 4)], (150, 120, 60, 255), 3.0)   # the holdfast stalk
    y -= 6
    tip = (x, y); lt = (x + lean - w, y - h); rt = (x + lean + w, y - h)
    d.polygon(sc([tip, lt, rt]), fill=WC, outline=OL)
    for k in range(1, 6):   # the chalky bands, like the ridges on a wafer
        t = k / 6.0
        a = (tip[0] + (lt[0] - tip[0]) * t, tip[1] + (lt[1] - tip[1]) * t)
        b = (tip[0] + (rt[0] - tip[0]) * t, tip[1] + (rt[1] - tip[1]) * t)
        d.arc(sc([(a[0], a[1] - 3 * t), (b[0], b[1] + 3 * t)]), 0, 180, fill=WCD, width=lw(0.9))
    for k in range(-3, 4):   # and the waffle cross-lines
        t = (k + 3.5) / 7.0
        top = (lt[0] + (rt[0] - lt[0]) * t, lt[1])
        d.line(sc([tip, top]), fill=WCD[:3] + (120,), width=lw(0.6))
    for k in range(9):   # the lip, frilled where the fan rolled up on itself
        t = k / 8.0
        fx = lt[0] + (rt[0] - lt[0]) * t; fy = lt[1] + math.sin(math.pi * t) * -1.5
        d.ellipse(sc([(fx - 3.2, fy - 3.6), (fx + 3.2, fy + 2.6)]), fill=WCL, outline=OL, width=lw(0.8))
    d.ellipse(sc([(lt[0], lt[1] - 4), (rt[0], rt[1] + 4)]), fill=WCL, outline=OL)   # the rolled lip
    d.ellipse(sc([(lt[0] + 3, lt[1] - 2), (rt[0] - 3, rt[1] + 3)]), fill=WCD)
    if scoop:
        col, dk = scoop
        cx, cy, r = x + lean, y - h - w * 0.55, w * 0.95
        d.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r * 0.9)]), fill=col, outline=OL)
        for _ in range(9):   # the sponge's pores
            px, py = cx + rnd.uniform(-r * 0.7, r * 0.7), cy + rnd.uniform(-r * 0.6, r * 0.6)
            d.ellipse(sc([(px - 1.1, py - 1.1), (px + 1.1, py + 1.1)]), fill=dk)
        d.ellipse(sc([(cx - r * 0.55, cy - r * 0.7), (cx - r * 0.1, cy - r * 0.35)]), fill=(255, 255, 255, 200))
        d.chord(sc([(cx - r, cy + r * 0.4), (cx + r, cy + r * 1.1)]), 180, 360, fill=col, outline=OL)   # the drip over the lip


def wafercone(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (246, 226, 230, 255), None, False, (214, 150, 170, 255))   # the parlour's pink and white tiles
    cones = [(rnd.uniform(90, 166), rnd.uniform(214, 236), rnd.uniform(46, 96), rnd.uniform(12, 18), rnd.uniform(-14, 14)) for _ in range(rnd.randint(4, 6))]
    for x, y, h, w, lean in sorted(cones, key=lambda c: c[1]):
        cone(im, x, y, h, w, lean, rnd, rnd.choice(SCOOPS) if rnd.random() < 0.55 else None)
    return im


def wafercone_harvest():
    rnd = random.Random(5931)
    big = new(256); shadow(big, (32, 184, 228, 236), 256, 90, 2)
    for k, (x, lean) in enumerate(((92, -26), (128, 0), (164, 26))):   # three cones held up in a fan, as at the counter
        cone(big, 128 + (x - 128) * 0.3, 226, 120, 26, lean * 1.6, rnd, SCOOPS[k] if k != 1 else SCOOPS[2])
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


# ---------------- shaving-brush weed
SB, SBD = (232, 230, 214, 255), (170, 166, 144, 255)
TU, TUD, TUL = (96, 150, 70, 255), (50, 90, 40, 255), (170, 214, 120, 255)


def brush(d, x, y0, h, lean, rnd, s=1.0):
    top = (x + lean, y0 - h)
    stalk(d, [(x, y0), (x + lean * 0.5, y0 - h * 0.5), top], SB, 6.0 * s)
    for yy in range(int(top[1]) + 6, int(y0) - 2, 6):   # the chalky rings on the stalk
        t = (yy - top[1]) / float(h)
        xx = top[0] + (x - top[0]) * t
        d.line(sc([(xx - 2.2 * s, yy), (xx + 2.2 * s, yy)]), fill=SBD, width=lw(0.8))
    # the tuft: a soft brush of fine filaments flaring up out of the collar, flat across the top
    H = 30 * s; Wt = 11 * s
    d.polygon(sc([(top[0] - 4 * s, top[1]), (top[0] - Wt, top[1] - H), (top[0] + Wt, top[1] - H), (top[0] + 4 * s, top[1])]), fill=TUD, outline=OL)
    d.ellipse(sc([(top[0] - Wt, top[1] - H - 4 * s), (top[0] + Wt, top[1] - H + 4 * s)]), fill=TU, outline=OL)
    for _ in range(int(60 * s)):
        u = rnd.uniform(-1, 1)
        bx = top[0] + u * 3.5 * s
        ex = top[0] + u * Wt * rnd.uniform(0.85, 1.05); ey = top[1] - H + rnd.uniform(-3.5, 3.5) * s
        d.line(sc([(bx, top[1] - 2 * s), (ex, ey)]), fill=rnd.choice([TU, TUL, TU, TUD]), width=lw(0.7))
    for _ in range(int(16 * s)):   # loose hairs over the top
        x0 = top[0] + rnd.uniform(-Wt, Wt) * 0.9; y0 = top[1] - H + rnd.uniform(-2, 2) * s
        d.line(sc([(x0, y0), (x0 + rnd.uniform(-3, 3) * s, y0 - rnd.uniform(2, 6) * s)]), fill=TUL, width=lw(0.6))
    d.line(sc([(top[0] - 5 * s, top[1] - 2 * s), (top[0] + 5 * s, top[1] - 2 * s)]), fill=SB, width=lw(3.0 * s))   # the collar where the tuft meets the stalk


def shavingbrush(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (226, 222, 210, 255), None, False, (40, 40, 44, 255))   # the barber's black and white lino
    xs = sorted(rnd.uniform(86, 170) for _ in range(rnd.randint(3, 5)))
    for x in xs:
        brush(d, x, rnd.uniform(226, 236), rnd.uniform(40, 90), rnd.uniform(-10, 10), rnd)
    return im


def shavingbrush_harvest():
    rnd = random.Random(5932)
    im = new(128); shadow(im, (16, 92, 114, 118), 128, 90, 2)
    big = new(256)
    d = ImageDraw.Draw(big)
    for k, (x, lean) in enumerate(((96, -30), (128, 0), (160, 30))):   # three brush heads in a bunch, the stalks cut short
        brush(d, x, 220, 60, lean, rnd, 1.4)
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


# ---------------- pill wrack
PW, PWD, PWL = (110, 100, 40, 255), (60, 54, 20, 255), (160, 150, 70, 255)
CAP, CAPD, CAPL = (226, 160, 50, 255), (170, 100, 20, 255), (255, 230, 160, 255)


def capsule(d, x, y, ang, L=11, W=4.6):
    ca, sa = math.cos(ang), math.sin(ang)
    p = lambda u, v: (x + u * ca - v * sa, y + u * sa + v * ca)
    pts = [p(math.cos(t) * L / 2, math.sin(t) * W) for t in [i * math.pi / 12 for i in range(24)]]
    d.polygon(sc(pts), fill=CAP, outline=OL)
    d.line(sc([p(0, -W), p(0, W)]), fill=CAPD, width=lw(0.9))   # the seam, like a gel capsule's
    d.line(sc([p(-L * 0.3, -W * 0.45), p(L * 0.2, -W * 0.45)]), fill=CAPL, width=lw(1.2))


def frond(d, x, y, ang, L, w, depth, rnd):
    ex, ey = x + math.cos(ang) * L, y + math.sin(ang) * L
    d.line(sc([(x, y), (ex, ey)]), fill=OL, width=lw(w + 1.6))
    d.line(sc([(x, y), (ex, ey)]), fill=PW, width=lw(w))
    d.line(sc([(x, y), (ex, ey)]), fill=PWD, width=lw(0.7))   # the midrib
    if depth > 0:
        mx, my = x + math.cos(ang) * L * 0.55, y + math.sin(ang) * L * 0.55
        for side in (-1, 1):   # the paired bladders, either side of the midrib
            a = ang + side * math.pi / 2
            capsule(d, mx + math.cos(a) * (w * 0.5 + 4), my + math.sin(a) * (w * 0.5 + 4), ang)
        sp = rnd.uniform(0.35, 0.55)
        frond(d, ex, ey, ang - sp, L * 0.72, w * 0.85, depth - 1, rnd)
        frond(d, ex, ey, ang + sp, L * 0.72, w * 0.85, depth - 1, rnd)
    else:
        d.ellipse(sc([(ex - w * 0.9, ey - w * 0.9), (ex + w * 0.9, ey + w * 0.9)]), fill=PWL, outline=OL)   # the swollen tip


def pillwrack(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (120, 86, 52, 255), (86, 58, 32, 255))   # the chemist's scrubbed boards
    for k in range(rnd.randint(3, 4)):
        x = rnd.uniform(100, 156)
        frond(d, x, 232, math.radians(-90 + rnd.uniform(-35, 35)), rnd.uniform(34, 46), 7.5, 2, rnd)
    return im


def pillwrack_harvest():
    rnd = random.Random(5933)
    big = new(256); shadow(big, (32, 184, 228, 236), 256, 90, 2)
    d = ImageDraw.Draw(big)
    for a in (-160, -125, -55, -20):   # fronds laid in a heap
        frond(d, 128, 210, math.radians(a), 50, 8, 1, rnd)
    for _ in range(5):   # and some loose bladders, like a spilled bottle of pills
        capsule(d, rnd.uniform(70, 190), rnd.uniform(196, 226), rnd.uniform(0, math.pi), 16, 7)
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


# ---------------- pincushion weed
PC, PCD, PCL = (60, 110, 56, 255), (34, 70, 34, 255), (110, 160, 90, 255)
HEADS = [(220, 40, 40, 255), (240, 200, 40, 255), (60, 120, 230, 255), (245, 245, 240, 255), (230, 110, 180, 255), (40, 40, 40, 255)]


def cushion(im, cx, cy, r, rnd, pins=14):
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - r, cy - r * 0.8), (cx + r, cy + r * 0.8)]), fill=PC, outline=OL, width=lw(1.4))
    for _ in range(int(r * 4)):   # the velvet nap
        x, y = cx + rnd.uniform(-r, r) * 0.85, cy + rnd.uniform(-r, r) * 0.65
        d.point(sc([(x, y)]), fill=rnd.choice([PCD, PCL]))
        d.ellipse(sc([(x - 0.7, y - 0.7), (x + 0.7, y + 0.7)]), fill=rnd.choice([PCD, PCL, PCD]))
    sh = new(256); ImageDraw.Draw(sh).ellipse(sc([(cx - r * 0.7, cy - r * 0.65), (cx + r * 0.1, cy - r * 0.1)]), fill=(200, 240, 180, 90))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(r * 0.2 * S)))
    d = ImageDraw.Draw(im)
    heads = []
    for _ in range(pins):   # the polyps, stuck in like pins
        a = rnd.uniform(math.pi * 1.05, math.pi * 1.95)
        px, py = cx + math.cos(a) * r * rnd.uniform(0.2, 0.8), cy + math.sin(a) * r * 0.6 * rnd.uniform(0.2, 0.9)
        L = rnd.uniform(8, 16); tilt = rnd.uniform(-0.5, 0.5)
        hx, hy = px + math.sin(tilt) * L, py - math.cos(tilt) * L
        heads.append((hy, px, py, hx, rnd.choice(HEADS)))
    for hy, px, py, hx, col in sorted(heads):
        d.line(sc([(px, py), (hx, hy)]), fill=(200, 200, 196, 255), width=lw(1.1))
        d.ellipse(sc([(hx - 3.4, hy - 3.4), (hx + 3.4, hy + 3.4)]), fill=col, outline=OL, width=lw(0.9))
        d.ellipse(sc([(hx - 1.6, hy - 1.8), (hx - 0.4, hy - 0.8)]), fill=(255, 255, 255, 220))


def pincushion(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (150, 116, 80, 255), (110, 80, 50, 255))   # the tailor's cutting-room boards
    for _ in range(2):   # a loose thread trailing across the floor
        x = rnd.uniform(70, 110); col = rnd.choice(HEADS[:5])
        d.line(sc(spline([(x, 236), (x + 30, 228), (x + 60, 240), (x + 100, 232)], 8)), fill=col, width=lw(1.0))
    balls = [(rnd.uniform(96, 160), rnd.uniform(196, 220), rnd.uniform(20, 34)) for _ in range(rnd.randint(2, 3))]
    for x, y, r in sorted(balls, key=lambda b: b[1]):
        cushion(im, x, y, r, rnd, int(r * 0.55))
    return im


def pincushion_harvest():
    rnd = random.Random(5934)
    big = new(256); shadow(big, (32, 184, 228, 236), 256, 90, 2)
    cushion(big, 110, 186, 52, rnd, 26)
    cushion(big, 168, 206, 30, rnd, 12)
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


for i, L in enumerate('ABC'):
    save_plant(wafercone(6310 + i), 'WaferConeWeed', L)
    save_plant(shavingbrush(6320 + i), 'ShavingBrushWeed', L)
    save_plant(pillwrack(6330 + i), 'PillWrack', L)
    save_plant(pincushion(6340 + i), 'PincushionWeed', L)
save_harvest(wafercone_harvest(), 'WaferConeWeed')
save_harvest(shavingbrush_harvest(), 'ShavingBrushWeed')
save_harvest(pillwrack_harvest(), 'PillWrack')
save_harvest(pincushion_harvest(), 'PincushionWeed')
