# Round 340 of the perfect cesspit: bitten oars in the black maw's lanes, three ways (Graphic_Random). 1x1.
#   BittenOars/BittenOarsA.png  a pair of oars bitten off clean, the blades lying crossed, the stumps of the looms by them.
#   BittenOars/BittenOarsB.png  an oar bitten through, its rowlock still on it, and a length of thwart with a bite out of it.
#   BittenOars/BittenOarsC.png  a painted blade with a half moon bitten out of it, the loom lying apart.
#   python art_bittenoars.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'BittenOars')
S = 4
OL = (26, 20, 16, 255)
WD, WDH, WDD = (184, 146, 98, 255), (214, 184, 136, 255), (136, 104, 70, 255)
PAINT = [((174, 62, 52, 255), (214, 104, 88, 255)), ((70, 104, 146, 255), (112, 148, 188, 255))]
RAW = (232, 210, 170, 255)                  # the fresh wood in the bite
IRON = (84, 86, 92, 255)
SH = (0, 0, 0, 60)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def bite_edge(P, u0, w, n=4, depth=2.6, flip=1):
    """a ragged bitten end across a piece of width w at u0: a row of tooth notches"""
    pts = []
    for k in range(n * 2 + 1):
        v = -w / 2 + w * k / (n * 2)
        du = (depth if k % 2 else 0) * flip
        pts.append(P(u0 + du, v))
    return pts


def oar_piece(d, x, y, ang, kind, length, paint=0, bite_at=None):
    """kind 'blade': a blade and a short bit of loom, bitten across the loom; 'loom': a handle and loom, bitten at the end"""
    ca, sa = math.cos(ang), math.sin(ang)
    def P(u, v): return (x + ca * u - sa * v, y + sa * u + ca * v)
    lw = 6.0
    if kind == 'blade':
        bl = length * 0.55
        # the loom stub, bitten at u=0
        loom = bite_edge(P, 0, lw, 2, 2.2, -1) + [P(length - bl, lw / 2), P(length - bl, -lw / 2)]
        loom = [loom[-1]] + bite_edge(P, 0, lw, 2, 2.2, -1)[::-1][::-1] + [P(length - bl, lw / 2)]
        stub = [P(length - bl, -lw / 2)] + bite_edge(P, 0, lw, 2, 3.0, -1) + [P(length - bl, lw / 2)]
        blade = [P(length - bl, -lw / 2), P(length - bl * 0.75, -8.6), P(length - 1.5, -9.4), P(length, -5),
                 P(length, 5), P(length - 1.5, 9.4), P(length - bl * 0.75, 8.6), P(length - bl, lw / 2)]
        for pts in (stub, blade):
            d.polygon(sc(pts), fill=OL); d.line(sc(pts + [pts[0]]), fill=OL, width=int(2.2 * S))
        d.polygon(sc(stub), fill=WD)
        d.polygon(sc(blade), fill=WD)
        # the painted tip
        c, ch = PAINT[paint]
        tip = [P(length - bl * 0.32, -9.2), P(length - 1.5, -9.4), P(length, -5), P(length, 5), P(length - 1.5, 9.4), P(length - bl * 0.32, 9.2)]
        d.polygon(sc(tip), fill=c)
        d.line(sc([P(length - bl * 0.3, -6.6), P(length - 2, -6.6)]), fill=ch, width=int(1.4 * S))
        d.line(sc([P(2, -lw * 0.2), P(length - bl, -lw * 0.2)]), fill=WDH, width=int(0.9 * S))
        d.line(sc([P(length - bl * 0.8, 0), P(length - 2, 0)]), fill=WDD, width=int(0.8 * S))
        # the fresh wood showing in the bite
        d.line(sc([P(0.8, -lw / 2 + 0.6), P(0.8, lw / 2 - 0.6)]), fill=RAW, width=int(1.2 * S))
    else:
        # a handle grip, then the loom out to the bitten end at u=length
        loom = [P(0, -3.4), P(8, -3.4), P(9.5, -lw / 2)] + bite_edge(P, length, lw, 2, 3.0, 1) + [P(9.5, lw / 2), P(8, 3.4), P(0, 3.4)]
        d.polygon(sc(loom), fill=OL); d.line(sc(loom + [loom[0]]), fill=OL, width=int(2.2 * S))
        d.polygon(sc(loom), fill=WD)
        d.line(sc([P(1, -0.8), P(length - 3, -lw * 0.2)]), fill=WDH, width=int(0.9 * S))
        d.line(sc([P(length - 0.8, -lw / 2 + 0.6), P(length - 0.8, lw / 2 - 0.6)]), fill=RAW, width=int(1.2 * S))
        d.line(sc([P(0.5, -1.6), P(0.5, 1.6)]), fill=WDD, width=int(1.0 * S))
    return P


def shadow(d, x0, y0, x1, y1):
    d.ellipse(sc([(x0, y0), (x1, y1)]), fill=SH)


def a():
    im, d = new()
    shadow(d, 10, 48, 118, 108)
    oar_piece(d, 14, 96, -0.42, 'loom', 44)
    oar_piece(d, 58, 104, -0.12, 'loom', 40)
    oar_piece(d, 22, 58, 0.32, 'blade', 80, 0)
    oar_piece(d, 34, 94, -0.5, 'blade', 80, 0)
    return im


def b():
    im, d = new()
    shadow(d, 8, 46, 120, 112)
    # the length of thwart, a bite out of its end
    T = lambda u, v: (14 + u * 1.3, 56 + v * 1.4 + u * 0.16)
    th = [T(0, -4), T(56, -4)] + [T(56 + (2.6 if k % 2 else 0) + (6 - abs(k - 4)) * 0.0, -4 + k) for k in range(9)][1:] + [T(56, 4), T(0, 4)]
    # carve a half-moon bite out of the end
    th = [T(0, -4), T(52, -4)]
    for k in range(9):
        a = -math.pi / 2 + math.pi * k / 8
        th.append(T(58 - math.cos(a) * 6 + (1.2 if k % 2 else 0), math.sin(a) * 4.2))
    th += [T(52, 4), T(0, 4)]
    d.polygon(sc(th), fill=OL); d.line(sc(th + [th[0]]), fill=OL, width=int(2.2 * S))
    d.polygon(sc(th), fill=WDD)
    d.line(sc([T(2, -2.6), T(48, -2.6)]), fill=WD, width=int(1.4 * S))
    for k in range(9):
        a = -math.pi / 2 + math.pi * k / 8
        if 2 <= k <= 6:
            q = T(58 - math.cos(a) * 6 + (1.2 if k % 2 else 0) - 0.8, math.sin(a) * 4.2)
            d.ellipse(sc([(q[0] - 0.7, q[1] - 0.7), (q[0] + 0.7, q[1] + 0.7)]), fill=RAW)
    P = oar_piece(d, 14, 86, -0.18, 'loom', 56)
    # the rowlock still on the loom: an iron horseshoe round it
    rx, ry = P(36, 0)
    d.arc(sc([(rx - 6.4, ry - 7.4), (rx + 6.4, ry + 4.4)]), 180, 360, fill=OL, width=int(4.2 * S))
    d.arc(sc([(rx - 6.4, ry - 7.4), (rx + 6.4, ry + 4.4)]), 180, 360, fill=IRON, width=int(2.0 * S))
    d.line(sc([(rx, ry + 3.4), (rx, ry + 10)]), fill=OL, width=int(3.6 * S))
    d.line(sc([(rx, ry + 3.4), (rx, ry + 10)]), fill=IRON, width=int(1.8 * S))
    oar_piece(d, 52, 108, -0.34, 'blade', 66, 1)
    return im


def c():
    im, d = new()
    shadow(d, 10, 48, 118, 108)
    oar_piece(d, 14, 62, 0.1, 'loom', 56)
    # the blade, a half moon bitten out of its side
    x, y, ang, length = 26, 98, -0.24, 84
    ca, sa = math.cos(ang), math.sin(ang)
    def P(u, v): return (x + ca * u - sa * v, y + sa * u + ca * v)
    bl = length * 0.55
    stub = [P(length - bl, -3)] + [P(0 + (3.0 if k % 2 else 0) * -1, -3 + 6 * k / 4) for k in range(5)] + [P(length - bl, 3)]
    blade = [P(length - bl, -3), P(length - bl * 0.75, -8.6)]
    # the bite on the -v side, between u = length-bl*0.6 and length-bl*0.1
    u0, u1 = length - bl * 0.62, length - bl * 0.12
    for k in range(11):
        t = k / 10
        u = u0 + (u1 - u0) * t
        v = -9.2 + math.sin(math.pi * t) * 10.5 + (1.2 if k % 2 else 0)
        blade.append(P(u, v))
    blade += [P(length - 1.5, -9.4), P(length, -5), P(length, 5), P(length - 1.5, 9.4), P(length - bl * 0.75, 8.6), P(length - bl, 3)]
    for pts in (stub, blade):
        d.polygon(sc(pts), fill=OL); d.line(sc(pts + [pts[0]]), fill=OL, width=int(2.2 * S))
    d.polygon(sc(stub), fill=WD)
    d.polygon(sc(blade), fill=WD)
    c0, ch = PAINT[1]
    tip = [P(length - bl * 0.12, -9.2), P(length - 1.5, -9.4), P(length, -5), P(length, 5), P(length - 1.5, 9.4), P(length - bl * 0.32, 9.2), P(length - bl * 0.32, 3)]
    d.polygon(sc(tip), fill=c0)
    for k in range(1, 10):
        t = k / 10
        u = u0 + (u1 - u0) * t
        v = -9.2 + math.sin(math.pi * t) * 10.5 + (1.2 if k % 2 else 0) + 1.1
        q = P(u, v)
        d.ellipse(sc([(q[0] - 0.8, q[1] - 0.8), (q[0] + 0.8, q[1] + 0.8)]), fill=RAW)
    d.line(sc([P(2, -1.2), P(length - bl, -1.2)]), fill=WDH, width=int(1.1 * S))
    return im


save(a(), 'BittenOarsA')
save(b(), 'BittenOarsB')
save(c(), 'BittenOarsC')
print('ok')
