# Round 592 of the perfect cesspit: the pressing dark's spent flares, handprints, pinned gauge and crayfish moults
# (PitPlacesG.cs, the end of DarkLayout).
#   SpentFlares     three red flare stubs stuck upright in a mound of dark silt, two black and cold, one with a red coal
#   Handprints      a strip of wall with gloved handprints in the silt on it, left, right, left, and two together flat
#   PinnedGauge     a wrist depth gauge face up on its buckled strap, the glass starred, the needle bent past the pin
#   CrayfishMoults  a drift of empty white crayfish shells, whole down to the feelers
#   128x128 each, drawn at 4x and brought down.
#   python art_dark592.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_dark574.py')).read()
exec(src[src.index("import sys"):src.index("def chalkline(")])


def spline(ps, n=8):
    out = []
    for i in range(len(ps) - 1):
        p0 = ps[max(0, i - 1)]; p1 = ps[i]; p2 = ps[i + 1]; p3 = ps[min(len(ps) - 1, i + 2)]
        for k in range(n):
            t = k / n
            out.append(tuple(0.5 * ((2 * p1[j]) + (-p0[j] + p2[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t * t + (-p0[j] + 3 * p1[j] - 3 * p2[j] + p3[j]) * t ** 3) for j in range(2)))
    out.append(ps[-1])
    return out


def flares():
    rnd = random.Random(5921)
    im = new()
    im.alpha_composite(rockpatch(rnd, (14, 54, 116, 116), (44, 40, 38)))   # a mound of dark silt
    g = new(); ImageDraw.Draw(g).ellipse(sc([(66, 10), (118, 62)]), fill=(230, 60, 30, 110))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(8 * S)))
    d = ImageDraw.Draw(im)
    for k, (x, h, lit) in enumerate(((36, 40, False), (62, 30, False), (90, 46, True))):
        y = 86 - k * 2
        d.ellipse(sc([(x - 10, y - 3), (x + 10, y + 5)]), fill=(30, 28, 26, 200))   # silt heaped round its foot
        d.rectangle(sc([(x - 5, y - h), (x + 5, y)]), fill=(176, 30, 30, 255), outline=OL, width=lw(1.0))
        d.rectangle(sc([(x - 5, y - 10), (x + 5, y - 4)]), fill=(236, 224, 190, 255), outline=OL)   # the label band
        d.line(sc([(x - 3, y - 8), (x + 3, y - 8)]), fill=(140, 30, 30, 255), width=lw(0.8))
        d.polygon(sc([(x - 5, y - h), (x + 5, y - h), (x + 3, y - h - 6), (x - 3, y - h - 6)]), fill=(30, 26, 24, 255), outline=OL)   # burned down to the stub
        if lit:
            d.ellipse(sc([(x - 3.6, y - h - 9), (x + 3.6, y - h - 2)]), fill=(255, 120, 40, 255))
            d.ellipse(sc([(x - 1.6, y - h - 7), (x + 1.6, y - h - 4)]), fill=(255, 230, 160, 255))
        else:
            for _ in range(3):
                a = rnd.uniform(0, math.pi)
                d.line(sc([(x, y - h - 6), (x + math.cos(a) * 4, y - h - 6 - math.sin(a) * 8)]), fill=(70, 66, 64, 160), width=lw(0.8))
    return im


def handprint(d, x, y, ang, s, rnd, col=(196, 190, 176, 210)):
    # a gloved hand pressed flat into the silt: palm and four fingers and a thumb
    c, sn = math.cos(ang), math.sin(ang)
    def T(px, py): return (x + (px * c - py * sn) * s, y + (px * sn + py * c) * s)
    d.polygon(sc([T(px, py) for px, py in [(-6, 6), (-7, -3), (-4, -7), (4, -7), (7, -3), (6, 6), (0, 9)]]), fill=col)
    for k, fx in enumerate((-5.4, -1.8, 1.8, 5.2)):
        L = (8, 10, 10.5, 8.5)[k]
        a, b = T(fx, -6), T(fx * 1.1, -6 - L)
        d.line(sc([a, b]), fill=col, width=lw(3.0 * s))
        d.ellipse(sc([(b[0] - 1.5 * s, b[1] - 1.5 * s), (b[0] + 1.5 * s, b[1] + 1.5 * s)]), fill=col)
    a, b = T(6, 2), T(12, -4)
    d.line(sc([a, b]), fill=col, width=lw(3.0 * s))


def hands():
    rnd = random.Random(5922)
    im = new()
    l = new(); ld = ImageDraw.Draw(l)
    pts = [(2, 8)] + [(x, 110 + rnd.uniform(-5, 5)) for x in range(6, 126, 10)] + [(126, 8)]
    ld.polygon(sc(pts), fill=(50, 52, 58, 240))
    for _ in range(60):   # silt on the rock
        x, y = rnd.uniform(6, 122), rnd.uniform(12, 104); r = rnd.uniform(1, 4)
        ld.ellipse(sc([(x - r, y - r * 0.6), (x + r, y + r * 0.6)]), fill=(70, 70, 74, 200))
    im.alpha_composite(l.filter(ImageFilter.GaussianBlur(0.8 * S)))
    d = ImageDraw.Draw(im)
    for k, (x, y) in enumerate(((20, 62), (44, 54), (68, 64), (100, 56))):
        if k == 2:   # two together, flat, where somebody rested their head
            handprint(d, x - 7, y, -0.15, 0.95, rnd); handprint(d, x + 9, y, 0.15, 0.95, rnd)
            d.ellipse(sc([(x - 4, y + 16), (x + 6, y + 26)]), fill=(150, 146, 136, 120))
        else:
            handprint(d, x, y, (-0.3 if k % 2 else 0.25), 1.0, rnd)
    for _ in range(4):   # older prints, half gone
        x, y = rnd.uniform(14, 114), rnd.uniform(78, 96)
        handprint(d, x, y, rnd.uniform(-0.4, 0.4), 0.8, rnd, (120, 118, 112, 110))
    return im


def gauge():
    rnd = random.Random(5923)
    im = new()
    sh = new(); ImageDraw.Draw(sh).ellipse(sc([(20, 24), (112, 116)]), fill=(0, 0, 0, 90))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    # the strap, buckled in a loop, lying under it
    d.ellipse(sc([(14, 30), (114, 104)]), outline=OL, width=lw(9))
    d.ellipse(sc([(14, 30), (114, 104)]), outline=(40, 40, 44, 255), width=lw(7))
    for k in range(5): d.ellipse(sc([(22 + k * 3, 60 + k * 4), (25 + k * 3, 63 + k * 4)]), fill=(90, 90, 96, 255))
    d.rectangle(sc([(96, 58), (112, 76)]), outline=(200, 170, 90, 255), width=lw(2))   # the buckle
    # the brass case and dial
    d.ellipse(sc([(36, 34), (94, 92)]), fill=(196, 160, 80, 255), outline=OL, width=lw(1.4))
    d.ellipse(sc([(42, 40), (88, 86)]), fill=(232, 228, 214, 255), outline=(120, 96, 50, 255))
    cx, cy = 65, 63
    for k in range(12):   # the numbers round the dial, as ticks
        a = math.radians(-225 + k * 25)
        d.line(sc([(cx + math.cos(a) * 18, cy + math.sin(a) * 18), (cx + math.cos(a) * 21, cy + math.sin(a) * 21)]), fill=(40, 40, 40, 255), width=lw(1.2 if k % 3 == 0 else 0.7))
    d.arc(sc([(cx - 21, cy - 21), (cx + 21, cy + 21)]), 40, 70, fill=(190, 40, 40, 255), width=lw(2))   # the red band past the last number
    pin = (cx + math.cos(math.radians(80)) * 19, cy + math.sin(math.radians(80)) * 19)
    d.ellipse(sc([(pin[0] - 1.4, pin[1] - 1.4), (pin[0] + 1.4, pin[1] + 1.4)]), fill=OL)
    # the needle, gone all the way round and bent against the pin
    d.line(sc([(cx, cy), (cx + math.cos(math.radians(70)) * 16, cy + math.sin(math.radians(70)) * 16), (pin[0] - 3, pin[1] + 1)]), fill=(20, 20, 24, 255), width=lw(1.6), joint='curve')
    d.ellipse(sc([(cx - 2.4, cy - 2.4), (cx + 2.4, cy + 2.4)]), fill=OL)
    for _ in range(7):   # the glass starred with cracks
        a = rnd.uniform(0, 2 * math.pi); L = rnd.uniform(10, 22)
        x0, y0 = cx - 8, cy - 9
        pts = [(x0, y0)]
        for i in range(3): pts.append((pts[-1][0] + math.cos(a + rnd.uniform(-0.4, 0.4)) * L / 3, pts[-1][1] + math.sin(a + rnd.uniform(-0.4, 0.4)) * L / 3))
        d.line(sc(pts), fill=(255, 255, 255, 200), width=lw(0.6))
    d.arc(sc([(44, 42), (86, 84)]), 200, 250, fill=(255, 255, 255, 170), width=lw(1.6))
    return im


def shell(d, x, y, ang, L, rnd):
    c, sn = math.cos(ang), math.sin(ang)
    def T(px, py): return (x + (px * c - py * sn) * L / 40, y + (px * sn + py * c) * L / 40)
    W_, WD = (238, 236, 228, 215), (190, 186, 176, 230)
    def oval(cx_, cy_, rx, ry, **kw): d.polygon(sc([T(cx_ + math.cos(t / 16 * math.pi) * rx, cy_ + math.sin(t / 16 * math.pi) * ry) for t in range(32)]), **kw)
    for k in range(6):   # the tail plates
        px = -6 - k * 4.4; w = 6 - k * 0.5
        oval(px, 0, 3, w, fill=W_, outline=WD)
    d.polygon(sc([T(-32, -2), T(-40, -7), T(-41, 0), T(-40, 7), T(-32, 2)]), fill=W_, outline=WD)   # the tail fan
    oval(4, 0, 10, 8, fill=W_, outline=WD)   # the carapace
    d.line(sc([T(-4, 0), T(12, 0)]), fill=WD, width=lw(0.6))
    for s in (-1, 1):
        for k in range(4):   # the little legs
            d.line(sc([T(2 - k * 3, s * 7), T(-2 - k * 3, s * 13)]), fill=WD, width=lw(0.6))
        d.line(sc([T(12, s * 4), T(20, s * 10), T(26, s * 8)]), fill=WD, width=lw(1.2))   # the claws
        oval(27, s * 7, 4, 3, fill=W_, outline=WD)
        pts = [T(14, s * 1.5), T(30, s * 6), T(46, s * (4 + rnd.uniform(-6, 6))), T(60, s * rnd.uniform(0, 14))]   # the feelers
        d.line(sc(spline(pts, 5)), fill=(240, 238, 230, 200), width=lw(0.5))


def moults():
    rnd = random.Random(5924)
    im = new()
    im.alpha_composite(rockpatch(rnd, (8, 30, 122, 118), (48, 46, 50)))
    d = ImageDraw.Draw(im)
    for x, y in ((38, 56), (86, 52), (60, 80), (32, 98), (92, 96)):
        shell(d, x + rnd.uniform(-4, 4), y + rnd.uniform(-4, 4), rnd.uniform(0, 2 * math.pi), rnd.uniform(24, 30), rnd)
    for _ in range(14):   # broken bits
        x, y = rnd.uniform(16, 112), rnd.uniform(40, 110)
        d.ellipse(sc([(x - 1.6, y - 1), (x + 1.6, y + 1)]), fill=(226, 222, 212, 200))
    return im


save(flares(), 'SpentFlares')
save(hands(), 'Handprints')
save(gauge(), 'PinnedGauge')
save(moults(), 'CrayfishMoults')
