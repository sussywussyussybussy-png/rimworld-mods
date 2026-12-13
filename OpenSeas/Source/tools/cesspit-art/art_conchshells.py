# Round 329 of the perfect cesspit: conch shells on the jellyfish bloom's pink silt, three ways (Graphic_Random). 1x1.
#   ConchShells/ConchShellsA.png  one big conch lying on its side, the knobbed spire and the flared lip, pink as a mouth inside.
#   ConchShells/ConchShellsB.png  two smaller ones, a hermit crab's legs and claw out of the mouth of one.
#   ConchShells/ConchShellsC.png  a conch broken open by the sea, the spiral pillar inside showing, and pieces of it round about.
#   python art_conchshells.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'ConchShells')
S = 4
OL = (52, 36, 32, 255)
SH1, SH2, SH3 = (226, 206, 178, 255), (244, 232, 210, 255), (190, 164, 132, 255)
BAND = (176, 120, 88, 255)
PK1, PK2, PK3 = (236, 150, 150, 255), (250, 200, 190, 255), (206, 110, 116, 255)
CRAB, CRAB2 = (200, 84, 56, 255), (232, 128, 90, 255)
SHADOW = (0, 0, 0, 60)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def T(x0, y0, ang, k):
    ca, sa = math.cos(ang), math.sin(ang)
    return lambda px, py: (x0 + (px * ca - py * sa) * k, y0 + (px * sa + py * ca) * k)


def conch(d, x0, y0, ang, k, crab=False, rnd=None):
    """a conch lying with its spire pointing along ang: body whorl, knobbed shoulder, the spire's steps, the flared lip"""
    P = T(x0, y0, ang, k)
    d.ellipse(sc([(x0 - 30 * k, y0 + 4 * k), (x0 + 30 * k, y0 + 18 * k)]), fill=SHADOW)
    body = [P(-22, 2), P(-14, -12), P(0, -16), P(14, -12), P(24, -4), P(30, 0), P(24, 4), P(10, 12), P(-8, 14), P(-20, 10)]
    lip = [P(-16, -6), P(-30, -2), P(-38, 8), P(-32, 18), P(-16, 22), P(2, 20), P(16, 10), P(4, 8), P(-12, 4)]
    inner = [P(-18, 0), P(-30, 6), P(-28, 15), P(-14, 18), P(0, 16), P(8, 11), P(-6, 8)]
    spire = [P(24, -4), P(34, -6), P(42, -3), P(46, 0), P(42, 3), P(34, 4), P(30, 0)]
    for poly in (lip, body, spire):
        d.polygon(sc(poly), fill=OL)
        d.line(sc(poly + [poly[0]]), fill=OL, width=int(3.2 * S))
    d.polygon(sc(lip), fill=PK1)
    d.polygon(sc(inner), fill=PK3)
    d.line(sc([P(-30, -2), P(-38, 8), P(-32, 18), P(-16, 22)]), fill=PK2, width=int(1.8 * S))
    d.polygon(sc(body), fill=SH1)
    d.polygon(sc([P(-14, -12), P(0, -16), P(14, -12), P(10, -6), P(-8, -6)]), fill=SH2)
    for t in (-8, 4, 14):
        d.line(sc([P(t - 2, -14), P(t + 2, 10)]), fill=BAND, width=int(1.4 * S))
    # where the body meets the lip: the edge of the opening, pink showing under it
    d.line(sc([P(-20, 9), P(-6, 13), P(10, 11)]), fill=OL, width=int(1.6 * S))
    d.polygon(sc(spire), fill=SH3)
    for t in (32, 38, 43):
        d.line(sc([P(t, -5), P(t, 4)]), fill=OL, width=int(1.0 * S))
    # the spikes on the shoulder
    for t in (-12, -3, 6, 15):
        b0, b1, tip = P(t - 3.5, -12.5), P(t + 3.5, -13), P(t + 1, -21)
        d.polygon(sc([b0, tip, b1]), fill=OL)
        d.line(sc([b0, tip, b1]), fill=OL, width=int(2.6 * S))
        d.polygon(sc([P(t - 2.2, -13), P(t + 0.8, -19), P(t + 2.2, -13.4)]), fill=SH2)
    if crab:
        mx, my = P(-6, 18)
        for (dx, dy) in ((-10, 6), (-6, 10), (2, 11)):
            d.line(sc([(mx, my), (mx + dx * k, my + dy * k)]), fill=OL, width=int(3.4 * S))
            d.line(sc([(mx, my), (mx + dx * k, my + dy * k)]), fill=CRAB, width=int(1.8 * S))
        cx, cy = mx - 12 * k, my + 2 * k
        d.ellipse(sc([(cx - 4.4 * k, cy - 3.4 * k), (cx + 4.4 * k, cy + 3.4 * k)]), fill=OL)
        d.ellipse(sc([(cx - 3.4 * k, cy - 2.4 * k), (cx + 3.4 * k, cy + 2.4 * k)]), fill=CRAB2)
        for ex in (-1.6, 1.6):
            d.line(sc([(mx + ex * k, my - 1 * k), (mx + ex * k, my - 5 * k)]), fill=OL, width=int(1.2 * S))
            d.ellipse(sc([(mx + ex * k - 1.2, my - 6.4 * k), (mx + ex * k + 1.2, my - 4.2 * k)]), fill=OL)


def a():
    im, d = new()
    conch(d, 60, 64, -0.18, 1.35)
    return im


def b():
    im, d = new()
    conch(d, 40, 50, 0.35, 0.85)
    conch(d, 76, 84, -0.3, 0.95, crab=True)
    return im


def c():
    im, d = new(); rnd = random.Random(41)
    x0, y0, k = 62, 66, 1.25
    P = T(x0, y0, 0.12, k)
    d.ellipse(sc([(x0 - 36, y0 + 4), (x0 + 36, y0 + 22)]), fill=SHADOW)
    # the broken body: the outer wall gone on the front, the spiral pillar standing in the opening
    wall = [P(-22, 2), P(-14, -12), P(0, -16), P(14, -12), P(24, -4), P(30, 0), P(24, 4), P(14, 8), P(6, 2), P(-4, 4), P(-12, 10), P(-20, 10)]
    d.polygon(sc(wall), fill=OL); d.line(sc(wall + [wall[0]]), fill=OL, width=int(3.2 * S))
    d.polygon(sc(wall), fill=SH1)
    inside = [P(-12, 6), P(-4, 0), P(6, -2), P(14, 2), P(8, 6), P(-4, 8)]
    d.polygon(sc(inside), fill=PK3)
    col = [P(-14, 2), P(-8, -4), P(2, -6), P(12, -4), P(20, -1)]
    d.line(sc(col), fill=OL, width=int(6 * S), joint='curve')
    d.line(sc(col), fill=SH2, width=int(3.6 * S), joint='curve')
    for t in range(5):
        a, b = col[t], col[min(t + 1, 4)]
        d.line(sc([a, ((a[0] + b[0]) / 2, (a[1] + b[1]) / 2 + 2)]), fill=BAND, width=int(1.2 * S))
    spire = [P(24, -4), P(34, -6), P(42, -3), P(46, 0), P(42, 3), P(34, 4), P(30, 0)]
    d.polygon(sc(spire), fill=OL); d.line(sc(spire + [spire[0]]), fill=OL, width=int(3.2 * S))
    d.polygon(sc(spire), fill=SH3)
    # the pieces of the wall and lip lying round it
    for (fx, fy, r, pink) in ((24, 96, 7, True), (50, 102, 5, False), (98, 94, 6, True), (104, 74, 4, False), (20, 70, 4, False)):
        pts = [(fx + math.cos(t) * r * rnd.uniform(0.6, 1.1), fy + math.sin(t) * r * 0.6 * rnd.uniform(0.6, 1.1)) for t in [i * 1.26 for i in range(5)]]
        d.polygon(sc(pts), fill=OL); d.line(sc(pts + [pts[0]]), fill=OL, width=int(2.4 * S))
        d.polygon(sc(pts), fill=PK1 if pink else SH1)
    return im


save(a(), 'ConchShellsA')
save(b(), 'ConchShellsB')
save(c(), 'ConchShellsC')
print('ok')
