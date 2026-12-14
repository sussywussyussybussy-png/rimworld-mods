# Round 593 of the perfect cesspit: the glass forest's frost ferns, chime spires, stag rubbings and dropped panes
# (PitPlacesG.cs, the end of GlassLayout).
#   FrostFerns   pale stones on the cold stream's dark silt, fronds of ice-glass feathered over them like frost
#   ChimeSpire   a slender glass spire, its branches hung on threads with offcuts of glass of every length
#   StagRubbing  a spire scored white from the floor to a stag's height, a heap of velvet and glass flakes at its foot
#   DroppedPane  a pane smashed in a fan on the path, the pieces catching the light, a glove beside it
#   128x128 each, drawn at 4x and brought down.
#   python art_glass593.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_dark574.py')).read()
exec(src[src.index("import sys"):src.index("def chalkline(")])

GL, GLD, GLL = (196, 226, 240, 210), (120, 160, 190, 240), (240, 252, 255, 240)


def spline(ps, n=8):
    out = []
    for i in range(len(ps) - 1):
        p0 = ps[max(0, i - 1)]; p1 = ps[i]; p2 = ps[i + 1]; p3 = ps[min(len(ps) - 1, i + 2)]
        for k in range(n):
            t = k / n
            out.append(tuple(0.5 * ((2 * p1[j]) + (-p0[j] + p2[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t * t + (-p0[j] + 3 * p1[j] - 3 * p2[j] + p3[j]) * t ** 3) for j in range(2)))
    out.append(ps[-1])
    return out


def blob(cx, cy, rx, ry, rnd, n=12, j=0.18):
    return [(cx + math.cos(t) * rx * rnd.uniform(1 - j, 1 + j), cy + math.sin(t) * ry * rnd.uniform(1 - j, 1 + j)) for t in [k * 2 * math.pi / n for k in range(n)]]


def frond(d, pts, rnd, w=1.2, col=(226, 246, 255, 235)):
    sp = spline(pts, 6)
    d.line(sc(sp), fill=col, width=lw(w))
    for i in range(1, len(sp) - 1):
        x0, y0 = sp[i - 1]; x1, y1 = sp[i + 1]
        a = math.atan2(y1 - y0, x1 - x0)
        L = 4.5 * (1 - i / len(sp)) + 1.2
        for side in (-1, 1):
            b = a + side * 1.0
            d.line(sc([sp[i], (sp[i][0] + math.cos(b) * L, sp[i][1] + math.sin(b) * L)]), fill=col, width=lw(w * 0.6))


def ferns():
    rnd = random.Random(5931)
    im = new()
    im.alpha_composite(rockpatch(rnd, (8, 30, 120, 118), (36, 44, 58)))   # the stream's dark silt
    d = ImageDraw.Draw(im)
    stones = []
    for _ in range(5):
        x, y = rnd.uniform(26, 102), rnd.uniform(50, 100); r = rnd.uniform(9, 15)
        pts = blob(x, y, r, r * 0.7, rnd)
        d.polygon(sc(pts), fill=(120, 128, 140, 255), outline=OL)
        d.polygon(sc(blob(x - r * 0.2, y - r * 0.25, r * 0.5, r * 0.3, rnd)), fill=(160, 168, 180, 255))
        stones.append((x, y, r))
    g = new(); gd = ImageDraw.Draw(g)
    for x, y, r in stones:   # the frost fronds feathered over each stone
        for k in range(3):
            a = rnd.uniform(-math.pi, 0)
            pts = [(x + rnd.uniform(-3, 3), y + rnd.uniform(-2, 2))]
            for s in range(3):
                pts.append((pts[-1][0] + math.cos(a + rnd.uniform(-0.4, 0.4)) * r * 0.5, pts[-1][1] + math.sin(a + rnd.uniform(-0.4, 0.4)) * r * 0.45))
            frond(gd, pts, rnd)
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(3 * S)).point(lambda v: v))
    im.alpha_composite(g)
    return im


def spire(d, x, y0, y1, w0, w1, col=GL):
    poly = [(x - w0, y0), (x - w1, y1), (x, y1 - 4), (x + w1, y1), (x + w0, y0)]
    d.polygon(sc(poly), fill=col, outline=OL)
    d.line(sc([(x - w0 * 0.4, y0 - 2), (x - w1 * 0.3, y1 + 4)]), fill=GLL, width=lw(1.6))


def chime():
    rnd = random.Random(5932)
    im = new()
    im.alpha_composite(rockpatch(rnd, (24, 96, 104, 122), (70, 76, 88)))
    d = ImageDraw.Draw(im)
    spire(d, 64, 116, 6, 9, 2)
    branches = [((64, 40), (30, 26)), ((64, 54), (102, 40)), ((64, 72), (28, 62)), ((64, 30), (96, 14))]
    for (x0, y0), (x1, y1) in branches:
        d.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=lw(4.0))
        d.line(sc([(x0, y0), (x1, y1)]), fill=GL, width=lw(2.4))
        n = 4
        for k in range(1, n + 1):   # threads and offcuts, every length
            t = k / (n + 0.5)
            hx, hy = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t
            L = rnd.uniform(6, 22)
            d.line(sc([(hx, hy), (hx, hy + L)]), fill=(220, 210, 180, 200), width=lw(0.6))
            sw = rnd.uniform(1.6, 3.2); sh = rnd.uniform(5, 12)
            piece = [(hx - sw, hy + L), (hx + sw, hy + L), (hx + sw * 0.6, hy + L + sh), (hx - sw * 0.8, hy + L + sh * 0.8)]
            d.polygon(sc(piece), fill=rnd.choice([GL, (210, 236, 250, 220), (190, 214, 240, 220)]), outline=GLD)
            d.line(sc([(hx - sw * 0.4, hy + L + 1), (hx - sw * 0.2, hy + L + sh * 0.6)]), fill=GLL, width=lw(0.8))
    return im


def rubbing():
    rnd = random.Random(5933)
    im = new()
    im.alpha_composite(rockpatch(rnd, (16, 84, 112, 122), (70, 72, 80)))
    d = ImageDraw.Draw(im)
    spire(d, 64, 112, 4, 16, 6)
    for _ in range(22):   # the scoring, white strokes through to the frosted core
        y = rnd.uniform(40, 104); x = rnd.uniform(52, 76)
        d.line(sc([(x, y), (x + rnd.uniform(-3, 3), y - rnd.uniform(8, 18))]), fill=(250, 252, 255, 230), width=lw(rnd.uniform(0.8, 1.8)))
    # the heap at its foot: brown velvet strips curled, and glass dust
    for _ in range(14):
        x, y = rnd.uniform(34, 94), rnd.uniform(104, 120)
        a = rnd.uniform(0, math.pi)
        pts = spline([(x, y), (x + math.cos(a) * 5, y + math.sin(a) * 2 - 2), (x + math.cos(a) * 9, y + 1)], 4)
        d.line(sc(pts), fill=(70, 44, 30, 255), width=lw(3.0))
        d.line(sc(pts), fill=(146, 104, 70, 255), width=lw(1.8))
    for _ in range(60):
        x, y = rnd.uniform(30, 98), rnd.uniform(102, 122)
        d.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=(236, 246, 255, 220))
    return im


def pane():
    rnd = random.Random(5934)
    im = new()
    d = ImageDraw.Draw(im)
    cx, cy = 50, 66
    # the fan of pieces, bigger near where it struck
    for k in range(18):
        a = rnd.uniform(-1.2, 1.5); r = rnd.uniform(6, 46)
        x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.8
        s = max(3, 16 - r * 0.25) * rnd.uniform(0.6, 1.1)
        pts = [(x + math.cos(t) * s * rnd.uniform(0.4, 1.0), y + math.sin(t) * s * rnd.uniform(0.4, 1.0)) for t in [rnd.uniform(0, 2 * math.pi) for _ in range(3)] + [0]]
        pts = sorted(pts, key=lambda q: math.atan2(q[1] - y, q[0] - x))
        d.polygon(sc(pts), fill=(186, 220, 240, 150), outline=(240, 252, 255, 240))
        d.line(sc([pts[0], pts[1]]), fill=(255, 255, 255, 255), width=lw(0.8))
    for _ in range(40):
        a = rnd.uniform(-1.4, 1.7); r = rnd.uniform(2, 56)
        x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.8
        d.ellipse(sc([(x - 0.7, y - 0.7), (x + 0.7, y + 0.7)]), fill=(240, 252, 255, 220))
    # the glove beside it
    g = [(18, 100), (22, 90), (30, 88), (40, 92), (42, 100), (36, 108), (24, 108)]
    d.polygon(sc(g), fill=(120, 80, 50, 255), outline=OL)
    for k in range(4): d.line(sc([(25 + k * 4, 90), (19 + k * 6, 80)]), fill=OL, width=lw(3.4)); d.line(sc([(25 + k * 4, 90), (19 + k * 6, 80)]), fill=(140, 96, 60, 255), width=lw(2.2))
    d.line(sc([(20, 104), (38, 104)]), fill=(90, 60, 36, 255), width=lw(1.4))
    return im


save(ferns(), 'FrostFerns')
save(chime(), 'ChimeSpire')
save(rubbing(), 'StagRubbing')
save(pane(), 'DroppedPane')
