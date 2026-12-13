# Round 393 of the perfect cesspit: the cinema's waste ground (Graphic_Random, 128x128).
#   FilmReels/FilmReels{A,B,C}.png       film the current has pulled out of the cinema: a steel reel on its side with its
#                                        film unspooled across the ground in brown loops, sprocket holes down both edges;
#                                        an open film can with the reel half out of it; a tangle of loose film
#   MarqueeLetters/MarqueeLetters{A,B,C}.png   letters fallen off the picture house's marquee: a big red E ringed with
#                                        bulbs; a T and an H lying askew; a broken length of the marquee board reading END,
#                                        its bulbs smashed
#   python art_cinemawaste.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


FILM, FILM2, FILMHI = (96, 60, 34, 230), (60, 38, 22, 255), (190, 140, 90, 200)
STEEL, STEEL2, STEELHI = (150, 156, 166, 255), (96, 100, 110, 255), (210, 216, 224, 255)


def film_strip(im, pts, w=7):
    # a strip of film along the points: translucent brown, frames across it, sprocket holes down both edges
    lay = new(); ld = ImageDraw.Draw(lay)
    poly = ribbon(pts, w, w)
    ld.polygon(sc(poly), fill=FILM)
    n = len(pts)
    for i in range(1, n - 1):
        x0, y0 = pts[i - 1]; x1, y1 = pts[i + 1]
        a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a)
        x, y = pts[i]
        if i % 3 == 0: ld.line(sc([(x - nx * w * 0.32, y - ny * w * 0.32), (x + nx * w * 0.32, y + ny * w * 0.32)]), fill=FILM2, width=max(1, int(0.6 * S)))
        if i % 2 == 0:
            for s in (1, -1):
                hx, hy = x + nx * w * 0.4 * s, y + ny * w * 0.4 * s
                ld.ellipse(sc([(hx - 0.6, hy - 0.6), (hx + 0.6, hy + 0.6)]), fill=(230, 220, 200, 200))
    ld.line(sc(poly + [poly[0]]), fill=FILM2, width=max(1, int(0.8 * S)))
    im.alpha_composite(lay)
    hi = new(); ImageDraw.Draw(hi).line(sc(pts), fill=FILMHI, width=max(1, int(0.8 * S)))
    im.alpha_composite(hi.filter(ImageFilter.GaussianBlur(0.4 * S)))


def reel(d, cx, cy, rx, ry):
    d.ellipse(sc([(cx - rx, cy - ry), (cx + rx, cy + ry)]), fill=STEEL, outline=OL, width=int(1.1 * S))
    d.ellipse(sc([(cx - rx * 0.7, cy - ry * 0.7), (cx + rx * 0.7, cy + ry * 0.7)]), fill=FILM2)
    for k in range(3):
        a = k * 2 * math.pi / 3
        d.polygon(sc([(cx + math.cos(a - 0.3) * rx * 0.3, cy + math.sin(a - 0.3) * ry * 0.3), (cx + math.cos(a - 0.35) * rx * 0.66, cy + math.sin(a - 0.35) * ry * 0.66), (cx + math.cos(a + 0.35) * rx * 0.66, cy + math.sin(a + 0.35) * ry * 0.66), (cx + math.cos(a + 0.3) * rx * 0.3, cy + math.sin(a + 0.3) * ry * 0.3)]), fill=(40, 30, 24, 255))
    d.ellipse(sc([(cx - rx * 0.16, cy - ry * 0.16), (cx + rx * 0.16, cy + ry * 0.16)]), fill=STEEL2, outline=OL)
    d.arc(sc([(cx - rx + 2, cy - ry + 2), (cx + rx - 2, cy + ry - 2)]), 200, 300, fill=STEELHI, width=int(1 * S))


def film_reels(seed, kind):
    rnd = random.Random(seed)
    im = new()
    if kind == 'reel':
        shadow(im, 46, 62, 26, 18)
        loops = spline([(56, 62), (78, 50), (100, 60), (92, 82), (70, 84), (82, 100), (110, 98)], 10)
        film_strip(im, loops)
        d = ImageDraw.Draw(im)
        reel(d, 42, 58, 26, 18)
    elif kind == 'can':
        shadow(im, 60, 70, 40, 24)
        d = ImageDraw.Draw(im)
        # the can and its lid, knocked off
        d.ellipse(sc([(14, 54), (66, 88)]), fill=STEEL2, outline=OL, width=int(1.1 * S))
        d.ellipse(sc([(16, 52), (64, 84)]), fill=(70, 72, 80, 255), outline=OL)
        d.ellipse(sc([(70, 32), (118, 62)]), fill=STEEL, outline=OL, width=int(1.1 * S))
        d.ellipse(sc([(78, 38), (110, 56)]), outline=STEEL2, width=int(1 * S))
        d.rectangle(sc([(86, 44), (102, 50)]), fill=(220, 200, 120, 255), outline=OL)       # the label
        reel(d, 46, 64, 22, 14)
        film_strip(im, spline([(60, 70), (76, 80), (96, 76), (108, 90), (90, 104)], 10))
    else:
        shadow(im, 64, 68, 44, 26)
        for k in range(4):
            cx, cy = 64 + rnd.uniform(-10, 10), 66 + rnd.uniform(-6, 6)
            pts = [(cx + math.cos(t) * rnd.uniform(18, 40), cy + math.sin(t) * rnd.uniform(10, 24)) for t in [rnd.uniform(0, 6.28) + j * 1.3 for j in range(6)]]
            film_strip(im, spline(pts, 8), 6)
    return im


# ---------------------------------------------------------------- the marquee's fallen letters
RED, RED2, REDHI = (204, 40, 44, 255), (130, 20, 24, 255), (246, 120, 110, 255)
BULB, BULBX = (250, 236, 170, 255), (120, 110, 90, 255)


def letter_shape(ch, x, y, s):
    # blocky marquee letters as lists of rectangles (in a 5x7 grid, s a cell)
    g = {'E': [(0, 0, 5, 1), (0, 0, 1, 7), (0, 3, 4, 4), (0, 6, 5, 7)],
         'T': [(0, 0, 5, 1), (2, 0, 3, 7)],
         'H': [(0, 0, 1, 7), (4, 0, 5, 7), (0, 3, 5, 4)],
         'N': [(0, 0, 1, 7), (4, 0, 5, 7), (1, 1, 2, 3), (2, 3, 3, 4), (3, 4, 4, 6)],
         'D': [(0, 0, 1, 7), (0, 0, 4, 1), (0, 6, 4, 7), (4, 1, 5, 6)]}[ch]
    return [[(x + a * s, y + b * s), (x + c * s, y + b * s), (x + c * s, y + e * s), (x + a * s, y + e * s)] for (a, b, c, e) in g]


def draw_letter(im, ch, x, y, s, ang, rnd, bulbs=True):
    lay = new(); ld = ImageDraw.Draw(lay)
    rects = letter_shape(ch, x, y, s)
    cx, cy = x + 2.5 * s, y + 3.5 * s
    ca, sa = math.cos(ang), math.sin(ang)
    R = lambda p: (cx + (p[0] - cx) * ca - (p[1] - cy) * sa, cy + (p[0] - cx) * sa + (p[1] - cy) * ca)
    for r in rects:
        ld.polygon(sc([(px + 1.5, py + 2.5) for px, py in map(R, r)]), fill=(20, 16, 14, 110))
    for r in rects:
        ld.polygon(sc([R(p) for p in r]), fill=RED, outline=OL)
    for r in rects:
        a, b = R(r[0]), R(r[1])
        ld.line(sc([a, b]), fill=REDHI, width=max(1, int(0.8 * S)))
    if bulbs:
        for r in rects:
            for t in (0.25, 0.75):
                px = r[0][0] + (r[1][0] - r[0][0]) * t; py = (r[0][1] + r[2][1]) / 2
                bx, by = R((px, py))
                lit = rnd.random() < 0.6
                ld.ellipse(sc([(bx - 1.3, by - 1.3), (bx + 1.3, by + 1.3)]), fill=BULB if lit else BULBX, outline=OL)
    im.alpha_composite(lay)


def marquee(seed, kind):
    rnd = random.Random(seed)
    im = new()
    if kind == 'E':
        draw_letter(im, 'E', 40, 30, 9, 0.35, rnd)
        d = ImageDraw.Draw(im)
        for _ in range(5):
            x, y = rnd.uniform(20, 108), rnd.uniform(90, 108)
            d.polygon(sc([(x, y), (x + 2, y - 1.5), (x + 3, y + 1)]), fill=(230, 240, 250, 200))     # broken bulb glass
    elif kind == 'TH':
        draw_letter(im, 'T', 14, 26, 7, -0.25, rnd)
        draw_letter(im, 'H', 62, 44, 7, 0.4, rnd)
    else:
        board = [(10, 46), (116, 34), (120, 78), (14, 92)]
        lay = new(); ImageDraw.Draw(lay).polygon(sc([(x + 2, y + 3) for x, y in board]), fill=(20, 16, 14, 110))
        im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(2 * S)))
        d = ImageDraw.Draw(im)
        d.polygon(sc(board), fill=(236, 228, 206, 255), outline=OL, width=int(1.2 * S))
        d.line(sc([(10, 46), (116, 34)]), fill=(140, 40, 40, 255), width=int(3 * S))
        d.line(sc([(14, 92), (120, 78)]), fill=(140, 40, 40, 255), width=int(3 * S))
        for k in range(14):
            t = k / 13
            for (ax, ay, bx2, by2) in ((10, 46, 116, 34), (14, 92, 120, 78)):
                x, y = ax + (bx2 - ax) * t, ay + (by2 - ay) * t
                lit = rnd.random() < 0.4
                d.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=BULB if lit else BULBX, outline=OL)
        for i, ch in enumerate('END'):
            draw_letter(im, ch, 30 + i * 26, 46 - i * 3, 4.6, -0.11, rnd, bulbs=False)
        d = ImageDraw.Draw(im)
        d.polygon(sc([(100, 36), (120, 34), (124, 60), (108, 52)]), fill=(0, 0, 0, 0))
        d.line(sc([(98, 38), (106, 56), (102, 70), (110, 82)]), fill=OL, width=int(1 * S))          # the crack where it broke
    return im


F = 'FilmReels'
save(film_reels(1, 'reel'), F, F + 'A'); save(film_reels(2, 'can'), F, F + 'B'); save(film_reels(3, 'tangle'), F, F + 'C')
F = 'MarqueeLetters'
save(marquee(4, 'E'), F, F + 'A'); save(marquee(5, 'TH'), F, F + 'B'); save(marquee(6, 'END'), F, F + 'C')
print('ok')
