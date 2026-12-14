# The stratum's new life, LVIII (PitStratumLifeLVIII.cs): the tincture seahorse of the drowned chemist's shop (a
# seahorse of brown medicine-bottle glass lit amber through, its insides shadows, a cork coronet, a long snout ending in
# a red rubber dropper bulb), the pinstripe goby of the drowned tailor's shop (a charcoal goby with fine chalk
# pinstripes, a chalk cross on its flank and a yellow dorsal fin ticked like a tape measure), the bandsman cornetfish of
# the drowned bandstand (a long thin red cornetfish braided gold, brass buttons down its side, its tube snout flared at
# the end like a cornet's bell, a long tasselled tail filament) and the line catfish of the drowned telephone exchange
# (a glossy black Bakelite catfish with a row of little amber lamps down its side and four long coiled cream telephone
# cords for barbels, brass jacks on their ends).
#   python art_stratumlife58.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_stratumlife54.py')).read()
exec(src[src.index("import sys"):src.index("BL, BLB, BLL =")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def lw(w): return max(1, int(w * S))


def layer_poly(pts, col):
    l = new(); ImageDraw.Draw(l).polygon(sc(pts), fill=col); return l


# ---------------- the tincture seahorse
AM, AMD, AML = (196, 116, 40, 230), (120, 60, 18, 255), (250, 196, 110, 255)
CORK, CORKD = (206, 168, 116, 255), (140, 104, 64, 255)
BULB = (200, 50, 46, 255)


def seahorse_outline():
    # head to the right, upright: the snout out right, the coronet up top, the belly round, the tail curling under
    spine = [(122, 52), (128, 66), (126, 84), (118, 104), (116, 124), (122, 142), (132, 156), (136, 170), (128, 182), (116, 182), (112, 172), (120, 166)]
    ws = [22, 26, 30, 36, 38, 34, 24, 16, 11, 8, 6, 4]
    pts = spline(spine, 6)
    n = len(pts)
    w = [ws[min(len(ws) - 1, int(i / (n - 1) * (len(ws) - 1)))] for i in range(n)]
    top, bot = tube(pts, w)
    return pts, poly(top, bot)


def seahorse_side():
    im = new()
    pts, body = seahorse_outline()
    # the dorsal fin, glassy and rayed, on its back
    d0 = [(104, 118), (92, 110), (90, 124), (96, 138), (106, 134)]
    fl = new(); ImageDraw.Draw(fl).polygon(sc(d0), fill=(230, 170, 90, 200))
    im.alpha_composite(outlined(fl, 0.8))
    for k in range(5):
        ImageDraw.Draw(im).line(sc([(106, 122 + k * 3), (92, 112 + k * 6)]), fill=AMD, width=lw(0.7))
    b = layer_poly(body, AM)
    out = outlined(b, 1.0)
    # lit through: a glow down the middle, the insides as shadows, a highlight like bottle glass
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc(pts[6:40]), fill=(255, 210, 120, 200), width=int(12 * S))
    out.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(5 * S)), body))
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.ellipse(sc([(112, 100), (126, 130)]), fill=(110, 50, 16, 120))
    sd.line(sc([(118, 70), (118, 100)]), fill=(110, 50, 16, 110), width=int(3 * S))
    out.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(1.6 * S)), body))
    hl = new(); ImageDraw.Draw(hl).line(sc([(128, 90), (132, 110), (130, 136)]), fill=(255, 250, 230, 200), width=int(2 * S))
    out.alpha_composite(clip_to(hl.filter(ImageFilter.GaussianBlur(0.6 * S)), body))
    # the ridged rings of a seahorse, faint
    rl = new(); rd = ImageDraw.Draw(rl)
    for k in range(4, len(pts) - 4, 4):
        x, y = pts[k]
        rd.line(sc([(x - 20, y + 1), (x + 20, y - 1)]), fill=(140, 72, 22, 150), width=lw(0.8))
    out.alpha_composite(clip_to(rl, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the snout: a long glass tube out right ending in a red rubber dropper bulb
    d.polygon(sc([(130, 60), (162, 64), (162, 70), (130, 72)]), fill=AM, outline=OL)
    d.line(sc([(132, 63), (160, 66)]), fill=(255, 236, 190, 230), width=lw(0.9))
    d.ellipse(sc([(158, 59), (174, 75)]), fill=BULB, outline=OL)
    d.ellipse(sc([(161, 61), (166, 66)]), fill=(240, 120, 110, 255))
    # the cork coronet
    d.polygon(sc([(113, 50), (131, 50), (129, 37), (115, 37)]), fill=CORK, outline=OL)
    for _ in range(10):
        x, y = random.uniform(116, 128), random.uniform(39, 48)
        d.ellipse(sc([(x - 0.6, y - 0.6), (x + 0.6, y + 0.6)]), fill=CORKD)
    eye(d, 128, 56, 3.2, iris=(60, 30, 10, 255))
    # the little pectoral fin behind the head
    d.polygon(sc([(118, 70), (110, 64), (108, 74)]), fill=(230, 170, 90, 220), outline=OL)
    return im


def seahorse_top(rnd):
    im = new()
    cx = 112
    # from above: a narrow upright body, the snout forward (up), the coronet, the tail curled under, showing behind
    tail = spline([(cx, 150), (cx + 10, 170), (cx, 186), (cx - 10, 176), (cx - 4, 168)], 6)
    l = new(); ld = ImageDraw.Draw(l)
    ld.line(sc(tail), fill=AM, width=int(8 * S))
    im.alpha_composite(outlined(l, 0.9))
    body = poly(*tube([(cx, 70 + t * 3) for t in range(31)], [16 + 10 * math.sin(math.pi * t / 30) for t in range(31)]))
    out = outlined(layer_poly(body, AM), 1.0)
    g = new(); ImageDraw.Draw(g).line(sc([(cx, 80), (cx, 150)]), fill=(255, 210, 120, 200), width=int(8 * S))
    out.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(4 * S)), body))
    rl = new(); rd = ImageDraw.Draw(rl)
    for k in range(10): rd.line(sc([(cx - 20, 80 + k * 7), (cx + 20, 80 + k * 7)]), fill=(140, 72, 22, 150), width=lw(0.8))
    out.alpha_composite(clip_to(rl, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1): d.polygon(sc([(cx + s * 8, 86), (cx + s * 18, 80), (cx + s * 16, 92)]), fill=(230, 170, 90, 220), outline=OL)
    d.rectangle(sc([(cx - 3, 36), (cx + 3, 72)]), fill=AM, outline=OL)
    d.ellipse(sc([(cx - 7, 26), (cx + 7, 40)]), fill=BULB, outline=OL)
    d.ellipse(sc([(cx - 9, 70), (cx + 9, 84)]), fill=CORK, outline=OL)
    for s in (-1, 1): eye(d, cx + s * 9, 76, 2.6, iris=(60, 30, 10, 255))
    return im


# ---------------- the pinstripe goby
CH, CHB, CHL = (70, 72, 80, 255), (36, 38, 44, 255), (130, 132, 140, 255)
CHALK = (236, 236, 226, 255)
TAPE, TAPED = (236, 200, 70, 255), (150, 110, 30, 255)


def goby_side():
    spine = [(44 + t * 4.8, 118) for t in range(28)]
    ws = [12, 20, 28, 34, 36, 36, 32]
    top0, bot0 = nosed2(spine, ws, 0.32)
    fx = max(q[0] for q in top0)
    tail = [(48, 112), (24, 102), (20, 118), (24, 134), (48, 124)]
    dor = [(at(top0, x)[0], at(top0, x)[1] + 3) for x in range(64, 140, 4)]
    dor = dor + [(p[0], p[1] - 4 - 10 * math.sin(math.pi * (0.1 + 0.8 * i / (len(dor) - 1))) ** 0.5) for i, p in enumerate(reversed(dor))]
    an = [(at(bot0, x)[0], at(bot0, x)[1] - 3) for x in range(64, 116, 6)]
    an = an + [(p[0], p[1] + 2 + 7 * math.sin(math.pi * (0.1 + 0.8 * i / (len(an) - 1))) ** 0.6) for i, p in enumerate(reversed(an))]
    pel = [(fx - 30, 132), (fx - 40, 144), (fx - 22, 144)]                 # the goby's fused pelvic sucker
    im, top, bot, body = side_fish2(spine, ws, CH, CHB, CHL, [tail, an, pel], (90, 92, 100, 230), nose=0.32)
    # the pinstripes, fine and chalk-white, along the body
    l = new(); ld = ImageDraw.Draw(l)
    for k in range(8):
        y = 102 + k * 4.4
        ld.line(sc([(40, y), (200, y)]), fill=(220, 220, 214, 170), width=lw(0.55))
    im.alpha_composite(clip_to(l, body))
    d = ImageDraw.Draw(im)
    # the chalk cross where it was marked for taking in
    cx, cy = 104, 118
    d.line(sc([(cx - 6, cy - 6), (cx + 6, cy + 6)]), fill=CHALK, width=lw(1.8))
    d.line(sc([(cx - 6, cy + 6), (cx + 6, cy - 6)]), fill=CHALK, width=lw(1.8))
    # the tape-measure dorsal: yellow, ticked
    d.polygon(sc(dor), fill=TAPE, outline=OL)
    for i, x in enumerate(range(66, 138, 3)):
        y = at(top0, x)[1]
        d.line(sc([(x, y - 1), (x, y - (5 if i % 4 == 0 else 2.6))]), fill=OL, width=lw(0.6))
    eye(d, fx - 10, 108, 3.8, iris=(40, 40, 50, 255))
    d.line(sc([(fx - 1, 122), (fx - 9, 124)]), fill=OL, width=lw(1.2))
    pec = [(fx - 26, 116)] + [(fx - 26 - math.cos(a) * 16, 122 + math.sin(a) * 9) for a in [(-0.9 + k * 0.3) for k in range(7)]] + [(fx - 26, 126)]
    d.polygon(sc(pec), fill=(110, 112, 120, 220), outline=OL)
    for k in range(5): d.line(sc([(fx - 26, 121), (fx - 26 - math.cos(-0.7 + k * 0.35) * 15, 122 + math.sin(-0.7 + k * 0.35) * 8)]), fill=CHB, width=lw(0.6))
    return im


def goby_top(rnd):
    L = 130
    fins = [[(106, 168), (96, 190), (112, 184), (128, 190), (118, 168)],
            [(102, 84), (82, 96), (86, 104), (102, 96)], [(122, 84), (142, 96), (138, 104), (122, 96)]]
    ws = [22, 26, 22, 16, 10, 5]
    im = top_fish(L, ws, CH, CHB, fins, rnd, eyes=[(103, 58, 3.4), (121, 58, 3.4)], eyecol=(40, 40, 50, 255))
    body = topbody(L, ws)
    l = new(); ld = ImageDraw.Draw(l)
    for k in range(7):
        x = 100 + k * 4
        ld.line(sc([(x, 50), (x, 180)]), fill=(220, 220, 214, 170), width=lw(0.55))
    ld.line(sc([(112, 70), (112, 160)]), fill=TAPE, width=lw(3))
    for k in range(18): ld.line(sc([(110, 72 + k * 5), (114, 72 + k * 5)]), fill=OL, width=lw(0.5))
    im.alpha_composite(clip_to(l, body))
    return im


# ---------------- the bandsman cornetfish
BR, BRB, BRL = (196, 40, 44, 255), (120, 20, 26, 255), (240, 120, 110, 255)
GOLD, BRASS = (236, 196, 80, 255), (214, 170, 60, 255)


def cornet_side():
    spine = [(40 + t * 4.4, 118) for t in range(30)]
    ws = [6, 10, 14, 16, 16, 14, 11]
    top0, bot0 = nosed2(spine, ws, 0.2)
    fx = max(q[0] for q in top0)
    tail = [(44, 114), (30, 106), (32, 118), (30, 130), (44, 122)]
    dor = [(80, at(top0, 80)[1] + 2), (92, at(top0, 92)[1] + 2), (88, at(top0, 88)[1] - 8)]
    an = [(80, at(bot0, 80)[1] - 2), (92, at(bot0, 92)[1] - 2), (88, at(bot0, 88)[1] + 8)]
    im, top, bot, body = side_fish2(spine, ws, BR, BRB, BRL, [tail, dor, an], (170, 40, 44, 230), nose=0.2)
    d = ImageDraw.Draw(im)
    # the long tail filament, a tasselled cord
    fil = spline([(32, 118), (18, 120), (8, 116), (2, 122)], 6)
    d.line(sc(fil), fill=OL, width=lw(2.4)); d.line(sc(fil), fill=GOLD, width=lw(1.2))
    for k in range(4): d.line(sc([(2, 122), (0 + k, 130)]), fill=GOLD, width=lw(0.8))
    # gold braid across its back in loops, and brass buttons down its side
    l = new(); ld = ImageDraw.Draw(l)
    for k in range(6):
        x = 96 + k * 8
        ld.arc(sc([(x - 4, 108), (x + 4, 118)]), 0, 180, fill=GOLD, width=lw(1.2))
    ld.line(sc([(60, 112), (170, 112)]), fill=GOLD, width=lw(0.9))
    im.alpha_composite(clip_to(l, body))
    d = ImageDraw.Draw(im)
    for k in range(5):
        x = 100 + k * 9
        d.ellipse(sc([(x - 1.6, 122), (x + 1.6, 125.2)]), fill=BRASS, outline=OL)
    eye(d, fx - 14, 115, 3.0, iris=(40, 20, 20, 255))
    # the long tube snout, flared into a cornet's bell
    sx = fx - 4
    d.polygon(sc([(sx, 115), (sx + 46, 116.4), (sx + 46, 119.6), (sx, 121)]), fill=BR, outline=OL)
    d.polygon(sc([(sx + 44, 116), (sx + 54, 110), (sx + 54, 126), (sx + 44, 120)]), fill=BRASS, outline=OL)
    d.ellipse(sc([(sx + 51, 110), (sx + 57, 126)]), fill=(150, 110, 30, 255), outline=OL)
    d.line(sc([(sx + 2, 116.6), (sx + 44, 117.6)]), fill=GOLD, width=lw(0.7))
    return im


def cornet_top(rnd):
    L = 150
    fins = [[(108, 188), (100, 200), (112, 196), (124, 200), (116, 188)],
            [(106, 96), (96, 104), (98, 108), (106, 102)], [(118, 96), (128, 104), (126, 108), (118, 102)]]
    ws = [10, 14, 12, 9, 6, 4]
    im = top_fish(L, ws, BR, BRB, fins, rnd, eyes=[(107, 52, 2.4), (117, 52, 2.4)], eyecol=(40, 20, 20, 255))
    out = new(); out.alpha_composite(im, (0, 14 * S))
    body = [(x, y + 14) for (x, y) in topbody(L, ws)]
    l = new(); ld = ImageDraw.Draw(l)
    for k in range(10):
        y = 80 + k * 10
        ld.arc(sc([(106, y - 4), (118, y + 4)]), 0, 180, fill=GOLD, width=lw(1.0))
    out.alpha_composite(clip_to(l, body))
    d = ImageDraw.Draw(out)
    d.rectangle(sc([(110, 8), (114, 54)]), fill=BR, outline=OL)
    d.polygon(sc([(108, 12), (104, 2), (120, 2), (116, 12)]), fill=BRASS, outline=OL)
    return out


# ---------------- the line catfish
BK, BKB, BKL = (36, 32, 30, 255), (14, 12, 12, 255), (96, 86, 80, 255)
CORD = (236, 222, 190, 255)
LAMPC = (255, 200, 90)


def coil(d, pts, col, w=1.6, loops=9, r=2.4):
    """A coiled telephone cord along a path: a run of little loops."""
    path = spline(pts, 12)
    n = len(path)
    for i in range(0, n - 1):
        t = i / float(n - 1)
        x, y = path[i]
        ph = t * loops * 2 * math.pi
        a = path[min(n - 1, i + 1)]
        dx, dy = a[0] - x, a[1] - y; L = math.hypot(dx, dy) or 1
        nx, ny = -dy / L, dx / L
        q = (x + nx * math.sin(ph) * r, y + ny * math.sin(ph) * r)
        if i > 0:
            d.line(sc([prev, q]), fill=OL, width=lw(w + 1.2))
        prev = q
    prev = None
    for i in range(0, n - 1):
        t = i / float(n - 1)
        x, y = path[i]
        ph = t * loops * 2 * math.pi
        a = path[min(n - 1, i + 1)]
        dx, dy = a[0] - x, a[1] - y; L = math.hypot(dx, dy) or 1
        nx, ny = -dy / L, dx / L
        q = (x + nx * math.sin(ph) * r, y + ny * math.sin(ph) * r)
        if prev is not None:
            d.line(sc([prev, q]), fill=col, width=lw(w))
        prev = q
    return path[-1]


def jack(d, p, ang):
    ca, sa = math.cos(ang), math.sin(ang)
    a = p; b = (p[0] + ca * 7, p[1] + sa * 7); c = (p[0] + ca * 11, p[1] + sa * 11)
    d.line(sc([a, b]), fill=OL, width=lw(4.4)); d.line(sc([a, b]), fill=(40, 36, 34, 255), width=lw(3.0))
    d.line(sc([b, c]), fill=OL, width=lw(2.6)); d.line(sc([b, c]), fill=(226, 188, 80, 255), width=lw(1.4))
    d.ellipse(sc([(c[0] - 1.4, c[1] - 1.4), (c[0] + 1.4, c[1] + 1.4)]), fill=(240, 210, 100, 255), outline=OL)


def catfish_side():
    spine = [(40 + t * 4.8, 120) for t in range(28)]
    ws = [10, 18, 26, 32, 36, 40, 42]
    top0, bot0 = nosed2(spine, ws, 0.36)
    fx = max(q[0] for q in top0)
    tail = [(44, 114), (20, 102), (26, 120), (20, 138), (44, 126)]
    d0 = at(top0, 140)
    dor = [(d0[0] + 4, d0[1] + 3), (d0[0] - 2, d0[1] - 16), (d0[0] - 12, d0[1] - 12), (d0[0] - 14, d0[1] + 3)]
    adip = [(at(top0, x)[0], at(top0, x)[1] + 2) for x in range(60, 96, 6)]
    adip = adip + [(p[0], p[1] - 4) for p in reversed(adip)]
    an = [(at(bot0, x)[0], at(bot0, x)[1] - 3) for x in range(56, 120, 6)]
    an = an + [(p[0], p[1] + 2 + 6 * math.sin(math.pi * (0.1 + 0.8 * i / (len(an) - 1))) ** 0.6) for i, p in enumerate(reversed(an))]
    im, top, bot, body = side_fish2(spine, ws, BK, BKB, BKL, [tail, dor, adip, an], (50, 46, 44, 240), nose=0.36)
    # a Bakelite gloss
    hl = new(); ImageDraw.Draw(hl).line(sc(spline([(70, 106), (120, 102), (160, 106)], 6)), fill=(200, 190, 180, 160), width=int(3 * S))
    im.alpha_composite(clip_to(hl.filter(ImageFilter.GaussianBlur(1.4 * S)), body))
    # the little amber lamps down its side, one lit
    for k in range(7):
        x = 70 + k * 12
        y = 124
        if k == 4: glowdot(im, x, y, 5, LAMPC + (170,), 2)
        d = ImageDraw.Draw(im)
        d.ellipse(sc([(x - 2.2, y - 2.2), (x + 2.2, y + 2.2)]), fill=(255, 220, 130, 255) if k == 4 else (130, 90, 40, 255), outline=OL)
    d = ImageDraw.Draw(im)
    eye(d, fx - 14, 112, 2.8, iris=(60, 40, 20, 255))
    d.line(sc([(fx - 2, 124), (fx - 14, 126)]), fill=(120, 110, 100, 255), width=lw(1.2))    # the wide mouth
    # the barbels: coiled cream cords with brass jacks
    for (start, path, ang) in (((fx - 4, 118), [(fx - 4, 118), (fx + 14, 112), (fx + 28, 100), (fx + 30, 84)], -1.4),
                               ((fx - 4, 124), [(fx - 4, 124), (fx + 16, 130), (fx + 26, 144), (fx + 20, 158)], 1.9),
                               ((fx - 10, 128), [(fx - 10, 128), (fx - 4, 146), (fx - 14, 160)], 2.2)):
        end = coil(d, path, CORD)
        jack(d, end, ang)
    pec = [(fx - 30, 130), (fx - 46, 140), (fx - 42, 146), (fx - 28, 136)]
    d.polygon(sc(pec), fill=(70, 64, 60, 240), outline=OL)
    return im


def catfish_top(rnd):
    L = 140
    fins = [[(106, 178), (92, 200), (112, 192), (132, 200), (118, 178)],
            [(98, 86), (72, 100), (76, 108), (98, 98)], [(126, 86), (152, 100), (148, 108), (126, 98)]]
    ws = [34, 36, 28, 20, 12, 6]
    im = top_fish(L, ws, BK, BKB, fins, rnd, eyes=[(100, 52, 2.6), (124, 52, 2.6)], eyecol=(60, 40, 20, 255))
    out = new(); out.alpha_composite(im, (0, 16 * S))
    d = ImageDraw.Draw(out)
    for s in (-1, 1):
        end = coil(d, [(112 + s * 12, 60), (112 + s * 30, 40), (112 + s * 44, 30), (112 + s * 50, 12)], CORD)
        jack(d, end, -1.6 + s * 0.3)
        end = coil(d, [(112 + s * 16, 66), (112 + s * 40, 64), (112 + s * 58, 70)], CORD, loops=6)
        jack(d, end, 0.2 if s > 0 else math.pi - 0.2)
    for k in range(6):
        y = 90 + k * 12
        d.ellipse(sc([(110, y - 2), (114, y + 2)]), fill=(255, 220, 130, 255) if k == 2 else (130, 90, 40, 255), outline=OL)
    return out


r = random.Random(5810)
random.seed(5811)
save_all('Fish_Pit_TinctureSeahorse', seahorse_side(), seahorse_top(r))
save_all('Fish_Pit_PinstripeGoby', goby_side(), goby_top(r))
save_all('Fish_Pit_BandsmanCornetfish', cornet_side(), cornet_top(r))
save_all('Fish_Pit_LineCatfish', catfish_side(), catfish_top(r))
print('ok')
