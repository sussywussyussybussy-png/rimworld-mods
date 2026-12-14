# The stratum's new life, LXII (PitStratumLifeLXII.cs): the rasp filefish of the drowned smithy (a deep, flat filefish
# of dull steel crosshatched all over like a farrier's rasp, a single tall spine of a first dorsal, a pointed little
# mouth, and its tail stalk brown and grained like the rasp's wooden handle with a brass ferrule), the hop pipefish of the
# drowned brewery (a long thin pipefish clad all over in pale green overlapping bracts like a hop cone, with a tube of a
# snout and a little tuft of a cone on its head), the spinner's gunnel of the drowned ropewalk (a long eel-like gunnel of
# hemp tan laid in spiral strands like rope, a row of dark spots along its dorsal fin, its tail end frayed out like a
# rope's end) and the honeycomb moray of the drowned apiary (a moray of honey gold netted all over in dark hexagons like
# comb, its jaws a little open, tube nostrils and a golden eye).
#   python art_stratumlife62.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_stratumlife54.py')).read()
exec(src[src.index("import sys"):src.index("BL, BLB, BLL =")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def lw(w): return max(1, int(w * S))


def finrange(line, x0, x1, step, off, h, up=True, k=0.5):
    base = [(at(line, x)[0], at(line, x)[1] + (off if up else -off)) for x in range(x0, x1, step)]
    sg = -1 if up else 1
    return base + [(p[0], p[1] + sg * (2 + h * math.sin(math.pi * (0.1 + 0.8 * i / (len(base) - 1))) ** k)) for i, p in enumerate(reversed(base))]


# ---------------- the rasp filefish
RF, RFB, RFL = (138, 144, 150, 255), (72, 76, 84, 255), (200, 204, 210, 255)
WOOD, WOODD, BRASS = (150, 100, 56, 255), (96, 62, 32, 255), (214, 170, 80, 255)


def hatch(im, body, box, col, step=4.0, w=0.7):
    h = new(); hd = ImageDraw.Draw(h)
    x0, y0, x1, y1 = box
    k = x0 - (y1 - y0)
    while k < x1:
        hd.line(sc([(k, y1), (k + (y1 - y0), y0)]), fill=col, width=lw(w))
        hd.line(sc([(k, y0), (k + (y1 - y0), y1)]), fill=col, width=lw(w))
        k += step
    im.alpha_composite(clip_to(h, body))


def rasp_side():
    spine = [(40 + t * 5.2, 124) for t in range(28)]
    ws = [8, 12, 30, 46, 48, 34, 12]
    top0, bot0 = nosed2(spine, ws, 0.18)
    fx = max(q[0] for q in top0)
    tail = [(46, 120), (22, 106), (18, 124), (22, 142), (46, 128)]
    dor = finrange(top0, 62, 106, 4, 3, 12)
    an = finrange(bot0, 62, 106, 4, 3, 12, up=False)
    im, top, bot, body = side_fish2(spine, ws, RF, RFB, RFL, [tail, dor, an], (110, 116, 124, 235), nose=0.18)
    hatch(im, body, (60, 90, fx, 160), RFB, 4.2, 0.7)
    hd = new(); hdd = ImageDraw.Draw(hd)                                   # the handle: the tail stalk, wooden, with a brass ferrule
    hdd.rectangle(sc([(36, 100), (70, 150)]), fill=WOOD)
    for k in range(5): hdd.line(sc([(36, 112 + k * 5), (70, 113 + k * 5)]), fill=WOODD, width=lw(0.7))
    hdd.rectangle(sc([(68, 100), (76, 150)]), fill=BRASS)
    hdd.line(sc([(70, 100), (70, 150)]), fill=(250, 220, 140, 255), width=lw(0.8))
    im.alpha_composite(clip_to(hd, body))
    d = ImageDraw.Draw(im)
    # the single tall spine of the first dorsal, laid back a little
    sx, sy = at(top0, fx - 44)
    d.polygon(sc([(sx - 3, sy + 3), (sx - 10, sy - 30), (sx - 6, sy - 31), (sx + 4, sy + 2)]), fill=RFB, outline=OL)
    for k in range(4): d.line(sc([(sx - 9 + k * 0.8, sy - 26 + k * 6), (sx - 5 + k * 0.8, sy - 26 + k * 6)]), fill=RFL, width=lw(0.6))
    eye(d, fx - 22, 112, 4.0, iris=(60, 70, 40, 255))
    d.ellipse(sc([(fx - 4, 122), (fx + 3, 128)]), fill=RFB, outline=OL, width=lw(0.8))       # the little pointed mouth
    d.line(sc([(fx - 30, 126), (fx - 34, 138)]), fill=RFB, width=lw(1.2))                      # the gill slit
    pf = [(fx - 36, 128)] + [(fx - 36 - 12 * math.cos(math.radians(a)), 128 + 9 * math.sin(math.radians(a))) for a in range(-20, 51, 8)]
    d.polygon(sc(pf), fill=(160, 166, 172, 220), outline=OL)
    return im


def rasp_top(rnd):
    L = 150
    fins = [[(106, 180), (94, 200), (112, 194), (130, 200), (118, 180)],
            [(104, 82), (90, 94), (94, 100), (104, 92)], [(120, 82), (134, 94), (130, 100), (120, 92)]]
    im = top_fish(L, [6, 10, 13, 13, 10, 6], RF, RFB, fins, rnd, eyes=[(106, 56, 3.0), (118, 56, 3.0)], eyecol=(60, 70, 40, 255))
    d = ImageDraw.Draw(im)
    d.rectangle(sc([(106, 150), (118, 176)]), fill=WOOD, outline=OL)
    d.rectangle(sc([(105, 146), (119, 152)]), fill=BRASS, outline=OL)
    body = topbody(L, [6, 10, 13, 13, 10, 6])
    hatch(im, body, (96, 40, 128, 146), RFB, 3.6, 0.6)
    d = ImageDraw.Draw(im)
    d.line(sc([(112, 70), (112, 84)]), fill=OL, width=lw(2.4))                                  # the spine, edge on
    return im


# ---------------- the hop pipefish
HP, HPB, HPL = (140, 178, 86, 255), (74, 104, 42, 255), (206, 226, 156, 255)


def bracts(im, body, xs, line_y, col, dark, r=5.0):
    b = new(); bd = ImageDraw.Draw(b)
    for row in (-1, 0, 1):
        for i, x in enumerate(xs):
            y = line_y(x) + row * r * 1.1
            xx = x + (r * 0.6 if row == 0 else 0)
            bd.pieslice(sc([(xx - r, y - r), (xx + r, y + r)]), 90, 270, fill=col, outline=dark, width=lw(0.6))
            bd.line(sc([(xx - r * 0.6, y), (xx, y)]), fill=dark, width=lw(0.4))
    im.alpha_composite(clip_to(b, body))


def hop_side():
    spine = [(24 + t * 5.8, 122 + math.sin(t / 27 * math.pi) * -2) for t in range(28)]
    ws = [4, 7, 9, 11, 12, 12, 11]
    top0, bot0 = nosed2(spine, ws, 0.12)
    fx = max(q[0] for q in top0)
    tail = [(30, 120), (14, 112), (12, 122), (14, 132), (30, 124)]
    dor = finrange(top0, 96, 120, 3, 2, 7)
    im, top, bot, body = side_fish2(spine, ws, HP, HPB, HPL, [tail, dor], (180, 210, 130, 220), nose=0.12)
    bracts(im, body, [34 + k * 7 for k in range(int((fx - 44) / 7))], lambda x: 122 - math.sin((x - 24) / 156 * math.pi) * 2, HPL, HPB, 5.0)
    d = ImageDraw.Draw(im)
    # the tube of a snout, and a tuft of a little cone on the head
    d.line(sc([(fx - 4, 118), (fx + 18, 117)]), fill=OL, width=lw(4.4))
    d.line(sc([(fx - 4, 118), (fx + 18, 117)]), fill=HP, width=lw(2.8))
    for k in range(3):
        x = fx - 12 + k * 3
        d.pieslice(sc([(x - 4, 108 - k * 2), (x + 4, 116 - k * 2)]), 180, 360, fill=HPL, outline=OL, width=lw(0.6))
    eye(d, fx - 4, 115, 2.6, iris=(70, 60, 20, 255))
    return im


def hop_top(rnd):
    L = 182
    fins = [[(108, 194), (100, 208), (112, 204), (124, 208), (116, 194)]]
    im = top_fish(L, [5, 7, 9, 9, 8, 5], HP, HPB, fins, rnd, eyes=[(107, 36, 2.2), (117, 36, 2.2)], eyecol=(70, 60, 20, 255))
    body = topbody(L, [5, 7, 9, 9, 8, 5])
    b = new(); bd = ImageDraw.Draw(b)
    for k in range(26):
        y = 44 + k * 5.8
        for s in (-1, 1): bd.pieslice(sc([(112 + s * 3 - 5, y - 5), (112 + s * 3 + 5, y + 5)]), 180, 360, fill=HPL, outline=HPB, width=lw(0.6))
    im.alpha_composite(clip_to(b, body))
    d = ImageDraw.Draw(im)
    d.line(sc([(112, 30), (112, 10)]), fill=OL, width=lw(4.4))
    d.line(sc([(112, 30), (112, 10)]), fill=HP, width=lw(2.8))
    return im


# ---------------- the spinner's gunnel
GU, GUB, GUL = (198, 168, 110, 255), (126, 100, 60, 255), (234, 214, 166, 255)


def gunnel_side():
    spine = [(26 + t * 6.0, 122 + math.sin(t / 27 * math.pi * 2.2) * 4) for t in range(28)]
    ws = [6, 9, 12, 14, 14, 14, 12]
    top0, bot0 = nosed2(spine, ws, 0.2)
    fx = max(q[0] for q in top0)
    dor = finrange(top0, 30, int(fx) - 24, 4, 2, 6, k=0.2)
    an = finrange(bot0, 30, int(fx) - 60, 4, 2, 5, up=False, k=0.2)
    im, top, bot, body = side_fish2(spine, ws, GU, GUB, GUL, [dor, an], (210, 186, 130, 225), nose=0.2)
    st = new(); sd = ImageDraw.Draw(st)                                    # laid in spiral strands, like rope
    x = 10
    while x < fx + 10:
        sd.line(sc([(x, 104), (x + 12, 140)]), fill=GUB, width=lw(1.6))
        sd.line(sc([(x + 1.5, 104), (x + 13.5, 140)]), fill=GUL, width=lw(0.7))
        x += 6
    im.alpha_composite(clip_to(st, body))
    d = ImageDraw.Draw(im)
    for k in range(9):                                                     # the dark spots along the dorsal
        sx = 44 + k * (fx - 80) / 8
        px, py = at(top0, sx)
        d.ellipse(sc([(px - 2.6, py - 4.6), (px + 2.6, py + 0.6)]), fill=(70, 50, 30, 255), outline=GUL, width=lw(0.5))
    # the tail end frayed out like the end of a rope
    tx, ty = spine[0]
    for k in range(9):
        a = math.radians(180 + (k - 4) * 9)
        L = 18 + (k % 3) * 4
        d.line(sc([(tx + 4, ty), (tx + 4 + L * math.cos(a), ty + L * math.sin(a) + math.sin(k) * 2)]), fill=OL, width=lw(1.6))
        d.line(sc([(tx + 4, ty), (tx + 4 + L * math.cos(a), ty + L * math.sin(a) + math.sin(k) * 2)]), fill=GUL, width=lw(0.8))
    eye(d, fx - 10, 116, 2.8, iris=(60, 40, 20, 255))
    d.line(sc([(fx - 2, 124), (fx - 8, 125)]), fill=OL, width=lw(1.0))
    pf = [(fx - 22, 126)] + [(fx - 22 - 8 * math.cos(math.radians(a)), 126 + 6 * math.sin(math.radians(a))) for a in range(-20, 51, 8)]
    d.polygon(sc(pf), fill=(214, 190, 136, 220), outline=OL)
    return im


def gunnel_top(rnd):
    L = 180
    fins = [[(110, 196), (102, 212), (112, 206), (122, 212), (114, 196)]]
    im = top_fish(L, [7, 9, 10, 10, 9, 6], GU, GUB, fins, rnd, eyes=[(107, 34, 2.4), (117, 34, 2.4)], eyecol=(60, 40, 20, 255))
    body = topbody(L, [7, 9, 10, 10, 9, 6])
    st = new(); sd = ImageDraw.Draw(st)
    for k in range(40):
        y = 20 + k * 5
        sd.line(sc([(100, y), (124, y + 8)]), fill=GUB, width=lw(1.4))
    im.alpha_composite(clip_to(st, body))
    d = ImageDraw.Draw(im)
    for k in range(10): d.ellipse(sc([(110, 50 + k * 14), (114, 54 + k * 14)]), fill=(70, 50, 30, 255))
    return im


# ---------------- the honeycomb moray
HM, HMB, HML = (226, 172, 54, 255), (74, 46, 20, 255), (250, 214, 120, 255)


def comb(im, body, box, r=4.6, col=HMB, w=1.2):
    c = new(); cd = ImageDraw.Draw(c)
    x0, y0, x1, y1 = box
    dy = r * 1.5; dx = r * math.sqrt(3)
    row = 0; y = y0
    while y < y1:
        x = x0 + (row % 2) * dx / 2
        while x < x1:
            pts = [(x + r * math.cos(math.radians(60 * k + 30)), y + r * math.sin(math.radians(60 * k + 30))) for k in range(7)]
            cd.line(sc(pts), fill=col, width=lw(w))
            x += dx
        y += dy; row += 1
    im.alpha_composite(clip_to(c, body))


def moray_side():
    spine = [(20 + t * 6.4, 124 + math.sin(t / 27 * math.pi * 1.8) * 5) for t in range(28)]
    ws = [6, 12, 16, 18, 19, 20, 19]
    top0, bot0 = nosed2(spine, ws, 0.16)
    fx = max(q[0] for q in top0)
    dor = finrange(top0, 22, int(fx) - 26, 4, 4, 4, k=0.15)
    an = finrange(bot0, 22, int(fx) - 70, 4, 4, 3, up=False, k=0.15)
    im, top, bot, body = side_fish2(spine, ws, HM, (190, 130, 40, 255), HML, [dor, an], (150, 100, 34, 235), nose=0.16)
    comb(im, body, (0, 96, fx + 4, 156))
    d = ImageDraw.Draw(im)
    eye(d, fx - 14, 116, 3.4, iris=(200, 150, 30, 255))
    # the jaws a little open, teeth, the tube nostrils
    d.polygon(sc([(fx + 2, 124), (fx - 22, 128), (fx - 2, 132)]), fill=(80, 30, 26, 255), outline=OL)
    for k in range(4): d.line(sc([(fx - 4 - k * 4, 125.5 - k * 0.6), (fx - 5 - k * 4, 128)]), fill=(250, 246, 236, 255), width=lw(0.7))
    d.line(sc([(fx - 2, 118), (fx + 4, 114)]), fill=OL, width=lw(2.2)); d.line(sc([(fx - 2, 118), (fx + 4, 114)]), fill=HML, width=lw(1.0))
    d.line(sc([(fx - 8, 114), (fx - 6, 108)]), fill=OL, width=lw(2.2)); d.line(sc([(fx - 8, 114), (fx - 6, 108)]), fill=HML, width=lw(1.0))
    return im


def moray_top(rnd):
    L = 186
    im = top_fish(L, [8, 12, 13, 13, 11, 6], HM, (190, 130, 40, 255), [], rnd, eyes=[(106, 34, 2.6), (118, 34, 2.6)], eyecol=(200, 150, 30, 255))
    body = topbody(L, [8, 12, 13, 13, 11, 6])
    comb(im, body, (90, 10, 134, 214), 4.0)
    d = ImageDraw.Draw(im)
    for s in (-1, 1): eye(d, 112 + s * 6, 34, 2.6, iris=(200, 150, 30, 255))
    d.line(sc([(112, 30), (112, 200)]), fill=(200, 150, 50, 180), width=lw(1.6))               # the long dorsal, edge on
    return im


r = random.Random(5620)
save_all('Fish_Pit_RaspFilefish', rasp_side(), rasp_top(r))
save_all('Fish_Pit_HopPipefish', hop_side(), hop_top(r))
save_all('Fish_Pit_SpinnersGunnel', gunnel_side(), gunnel_top(r))
save_all('Fish_Pit_HoneycombMoray', moray_side(), moray_top(r))
print('ok')
