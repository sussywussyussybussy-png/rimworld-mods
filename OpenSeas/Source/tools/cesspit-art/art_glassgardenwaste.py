# Round 394 of the perfect cesspit: the glass garden's open sand (Graphic_Random, 128x128).
#   GlassSeedheads/GlassSeedheads{A,B,C}.png   glass flowers gone to seed between the petal beds: a round clock of clear
#                                        glass seeds on fine threads atop a glass stem, its fallen cup beside it; two, one
#                                        half blown, its seeds drifting off; a clump of three short ones
#   FallenPanes/FallenPanes{A,B,C}.png   panes the glasshouses lost, dropped on the sand beyond the ring walk: a whole
#                                        sheet lying flat, green at the edges, a reflection across it; one propped
#                                        against a stone and cracked corner to corner; three slid apart like dealt cards
#                                        in a scrap of their iron glazing bars
#   python art_glassgardenwaste.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops

ROOT = sys.argv[1]
S = 4
W = 128 * S
OL = (28, 26, 24, 255)


def save(im, folder, name):
    os.makedirs(os.path.join(ROOT, folder), exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(ROOT, folder, name + '.png'))


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (W, W), (0, 0, 0, 0))


def lerp(a, b, t):
    t = max(0.0, min(1.0, t))
    return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(len(a)))


def blurred(im, fn, r):
    lay = new(); fn(ImageDraw.Draw(lay)); im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(r * S)))


def shadow(im, cx, cy, rx, ry, a=110):
    blurred(im, lambda d: d.ellipse(sc([(cx - rx + 2, cy - ry + 3), (cx + rx + 2, cy + ry + 3)]), fill=(30, 26, 18, a)), 2)


def spline(ps, n=10):
    out = []
    P = [ps[0]] + list(ps) + [ps[-1]]
    for i in range(1, len(P) - 2):
        p0, p1, p2, p3 = P[i - 1], P[i], P[i + 1], P[i + 2]
        for k in range(n):
            t = k / n; t2, t3 = t * t, t * t * t
            out.append(tuple(0.5 * ((2 * p1[j]) + (-p0[j] + p2[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t2 + (-p0[j] + 3 * p1[j] - 3 * p2[j] + p3[j]) * t3) for j in (0, 1)))
    out.append(ps[-1])
    return out


def ribbon(pts, w0, w1):
    top, bot = [], []
    n = len(pts)
    for i in range(n):
        x0, y0 = pts[max(0, i - 1)]; x1, y1 = pts[min(n - 1, i + 1)]
        a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a)
        t = i / max(1, n - 1); w = (w0 + (w1 - w0) * t) / 2
        top.append((pts[i][0] - nx * w, pts[i][1] - ny * w)); bot.append((pts[i][0] + nx * w, pts[i][1] + ny * w))
    return top + bot[::-1]





GLASS, GLASSE, HI = (200, 236, 232, 96), (120, 190, 170, 230), (255, 255, 255, 220)


def stem(im, pts, w=1.6):
    d = ImageDraw.Draw(im)
    d.line(sc(pts), fill=(90, 150, 140, 200), width=int((w + 1) * S))
    d.line(sc(pts), fill=(220, 250, 246, 230), width=int(w * S))


def clock(im, rnd, cx, cy, r, blown=0.0):
    # a dandelion clock blown in glass: threads out from the middle, a clear seed bead on every end
    halo = new(); hd = ImageDraw.Draw(halo)
    if not blown: hd.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), fill=(220, 250, 250, 46))
    im.alpha_composite(halo.filter(ImageFilter.GaussianBlur(1.4 * S)))
    d = ImageDraw.Draw(im)
    n = 34
    for k in range(n):
        a = k * 2 * math.pi / n + rnd.uniform(-0.08, 0.08)
        if blown and math.cos(a - 0.6) > 1 - 2 * blown: continue
        rr = r * rnd.uniform(0.86, 1.0)
        x, y = cx + math.cos(a) * rr, cy + math.sin(a) * rr
        d.line(sc([(cx, cy), (x, y)]), fill=(236, 252, 250, 170), width=max(1, int(0.45 * S)))
        d.ellipse(sc([(x - 1.3, y - 1.3), (x + 1.3, y + 1.3)]), fill=(210, 244, 240, 220), outline=(110, 170, 160, 200))
        d.ellipse(sc([(x - 0.5, y - 0.8), (x + 0.1, y - 0.2)]), fill=HI)
    d.ellipse(sc([(cx - 2.6, cy - 2.6), (cx + 2.6, cy + 2.6)]), fill=(150, 210, 196, 255), outline=(80, 130, 120, 255))
    d.ellipse(sc([(cx - 1.2, cy - 1.6), (cx, cy - 0.6)]), fill=HI)


def drifting(im, rnd, cx, cy, n):
    d = ImageDraw.Draw(im)
    for _ in range(n):
        x, y = cx + rnd.uniform(4, 36), cy + rnd.uniform(-26, 6)
        d.line(sc([(x, y), (x - 3, y + 3)]), fill=(236, 252, 250, 170), width=max(1, int(0.45 * S)))
        d.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=(210, 244, 240, 220), outline=(110, 170, 160, 200))


def fallen_cup(im, x, y, ang):
    # the flower's glass cup, dropped: a tulip of clear glass lying on its side, dark where its light was
    cup = new(); cd = ImageDraw.Draw(cup)
    pts = [(-6, -5), (0, -7), (6, -5), (8, 0), (5, 6), (0, 8), (-5, 6), (-8, 0)]
    ca, sa = math.cos(ang), math.sin(ang)
    P = [(x + px * ca - py * sa, y + px * sa + py * ca) for px, py in pts]
    cd.polygon(sc(P), fill=GLASS, outline=GLASSE)
    cd.ellipse(sc([(x - 2.2, y - 2.2), (x + 2.2, y + 2.2)]), fill=(70, 80, 84, 160))
    im.alpha_composite(cup)


def seedheads(seed, kind):
    rnd = random.Random(seed)
    im = new()
    if kind == 'one':
        shadow(im, 70, 96, 22, 7, 80)
        stem(im, spline([(66, 98), (64, 80), (62, 62), (60, 46)], 8), 1.8)
        clock(im, rnd, 60, 40, 22)
        fallen_cup(im, 88, 94, 0.5)
    elif kind == 'two':
        shadow(im, 64, 98, 30, 8, 80)
        stem(im, spline([(48, 100), (46, 80), (40, 58)], 8), 1.5)
        stem(im, spline([(76, 100), (78, 84), (84, 64)], 8), 1.5)
        clock(im, rnd, 40, 50, 17)
        clock(im, rnd, 84, 56, 17, blown=0.45)
        drifting(im, rnd, 90, 42, 9)
    else:
        shadow(im, 64, 96, 30, 9, 80)
        for (x, y, h, r) in ((44, 96, 22, 12), (64, 98, 30, 14), (84, 96, 18, 11)):
            stem(im, [(x, y), (x + rnd.uniform(-2, 2), y - h)], 1.4)
            clock(im, rnd, x, y - h - r * 0.6, r, blown=0.25 if x == 84 else 0.0)
        d = ImageDraw.Draw(im)
        for x in (40, 70, 92):
            d.polygon(sc([(x - 3, 98), (x, 90), (x + 3, 98)]), fill=(150, 210, 196, 200), outline=(80, 130, 120, 220))
    return im


def pane(im, rnd, P, tint=(196, 232, 222), crack=False, reflect=True):
    # a sheet of glass: clear with a green edge, a streak of reflection across it
    lay = new(); ld = ImageDraw.Draw(lay)
    ld.polygon(sc(P), fill=tint + (92,))
    im.alpha_composite(lay)
    if reflect:
        r = new(); rd = ImageDraw.Draw(r)
        (x0, y0), (x1, y1), (x2, y2) = P[0], P[1], P[2]
        for t, w in ((0.3, 5), (0.46, 2)):
            a = (x0 + (x1 - x0) * t, y0 + (y1 - y0) * t)
            b = (P[3][0] + (x2 - P[3][0]) * (t + 0.18), P[3][1] + (y2 - P[3][1]) * (t + 0.18))
            rd.line(sc([a, b]), fill=(255, 255, 255, 150), width=int(w * S))
        r = r.filter(ImageFilter.GaussianBlur(0.8 * S))
        m = new(); ImageDraw.Draw(m).polygon(sc(P), fill=(255, 255, 255, 255))
        r.putalpha(ImageChops.multiply(r.split()[3], m.split()[3]))
        im.alpha_composite(r)
    d = ImageDraw.Draw(im)
    d.polygon(sc(P), outline=(80, 150, 120, 240), width=int(1.4 * S))
    d.line(sc([P[0], P[1]]), fill=(170, 230, 200, 255), width=int(0.8 * S))
    if crack:
        a, b = P[0], P[2]
        pts = [a]
        for k in range(1, 7):
            t = k / 7
            pts.append((a[0] + (b[0] - a[0]) * t + rnd.uniform(-3, 3), a[1] + (b[1] - a[1]) * t + rnd.uniform(-3, 3)))
        pts.append(b)
        d.line(sc(pts), fill=(255, 255, 255, 230), width=int(0.8 * S))
        for k in (2, 4, 5):
            x, y = pts[k]
            d.line(sc([(x, y), (x + rnd.uniform(-10, 10), y + rnd.uniform(-10, 10))]), fill=(255, 255, 255, 190), width=int(0.6 * S))


def bars(im, P, rust=(120, 72, 44, 255)):
    d = ImageDraw.Draw(im)
    for a, b in zip(P, P[1:] + P[:1]):
        d.line(sc([a, b]), fill=OL, width=int(3 * S))
        d.line(sc([a, b]), fill=rust, width=int(1.8 * S))


def panes(seed, kind):
    rnd = random.Random(seed)
    im = new()
    if kind == 'flat':
        P = [(24, 40), (98, 30), (106, 92), (30, 100)]
        blurred(im, lambda d: d.polygon(sc([(p[0] + 3, p[1] + 4) for p in P]), fill=(40, 40, 30, 60)), 2)
        pane(im, rnd, P)
        d = ImageDraw.Draw(im)
        for _ in range(6):
            x, y = rnd.uniform(30, 100), rnd.uniform(98, 112)
            d.polygon(sc([(x, y), (x + 4, y + 1), (x + 1, y + 4)]), fill=(196, 232, 222, 140), outline=(80, 150, 120, 200))
    elif kind == 'propped':
        shadow(im, 46, 88, 18, 12, 150)
        d = ImageDraw.Draw(im)
        d.polygon(sc([(30, 80), (44, 70), (62, 76), (64, 92), (46, 100), (30, 94)]), fill=(120, 116, 106, 255), outline=OL)
        d.polygon(sc([(34, 82), (44, 74), (56, 78)]), fill=(150, 146, 134, 255))
        P = [(48, 26), (106, 40), (98, 104), (40, 90)]
        blurred(im, lambda d: d.polygon(sc([(p[0] + 6, p[1] + 6) for p in P]), fill=(40, 40, 30, 70)), 3)
        pane(im, rnd, P, crack=True)
    else:
        for i, off in enumerate(((0, 0), (14, 10), (26, 22))):
            P = [(18 + off[0], 26 + off[1]), (76 + off[0], 20 + off[1]), (82 + off[0], 64 + off[1]), (22 + off[0], 70 + off[1])]
            if i == 0:
                blurred(im, lambda d: d.polygon(sc([(18, 30), (110, 40), (112, 96), (48, 98)]), fill=(40, 40, 30, 60)), 3)
            pane(im, rnd, P, tint=(186 + i * 6, 228, 214), reflect=(i == 2))
            if i == 2: bars(im, [P[0], P[1]]); bars(im, [P[1], P[2]])
        d = ImageDraw.Draw(im)
        d.line(sc([(16, 24), (10, 50)]), fill=OL, width=int(3 * S)); d.line(sc([(16, 24), (10, 50)]), fill=(120, 72, 44, 255), width=int(1.8 * S))
    return im


F = 'GlassSeedheads'
save(seedheads(1, 'one'), F, F + 'A'); save(seedheads(2, 'two'), F, F + 'B'); save(seedheads(3, 'three'), F, F + 'C')
F = 'FallenPanes'
save(panes(4, 'flat'), F, F + 'A'); save(panes(5, 'propped'), F, F + 'B'); save(panes(6, 'stack'), F, F + 'C')
print('ok')
