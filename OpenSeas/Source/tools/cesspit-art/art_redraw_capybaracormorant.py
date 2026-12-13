# Redraw: the lifeguard capybara (Fish_Pit_Lifeguard) and the barker cormorant (Fish_Pit_BarkerShark). Both were flat:
# the capybara a block of orange, the cormorant a dark shape with a beak.
#   Fish_Pit_Lifeguard     a great red-brown capybara of the drowned lido: a barrel of coarse fur, a deep blunt muzzle with
#                          a bare dark snout, small round ears, heavy calm eyes, webbed feet, and the lifeguard's silver
#                          whistle on a red cord round its neck
#   Fish_Pit_BarkerShark   a great cormorant of the drowned fairground: glossy green-black, sitting low in the water with
#                          its neck snaking up, bronze wing feathers edged black like scales, a shaggy crest, a white
#                          cheek, the red throat pouch it barks from, a long hooked beak and a jade eye
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_capybaracormorant.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageChops

T = sys.argv[1]
S = 4
W = 224
OL = (10, 12, 14, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (W * S, W * S), (0, 0, 0, 0))


def outlined(im, w=1.8):
    # a thick dark outline round everything drawn, under it
    a = im.split()[3].point(lambda v: 255 if v > 40 else 0)
    k = int(w * S) * 2 + 1
    grown = a.filter(ImageFilter.MaxFilter(k if k % 2 else k + 1))
    out = Image.new('RGBA', im.size, OL)
    out.putalpha(grown)
    out.alpha_composite(im)
    return out


def fit(im, pad=6):
    bb = im.getbbox()
    x0, y0, x1, y1 = bb
    side = max(x1 - x0, y1 - y0) + pad * 2 * S
    out = Image.new('RGBA', (side, side), (0, 0, 0, 0))
    out.alpha_composite(im.crop(bb), ((side - (x1 - x0)) // 2, (side - (y1 - y0)) // 2))
    return out.resize((W * S, W * S), Image.LANCZOS)


def save_all(name, east, north, flip=False):
    # east must face right (head to the right); flip=True for a side view drawn head to the left
    e, n = fit(east), fit(north)
    if flip: e = e.transpose(Image.FLIP_LEFT_RIGHT)
    e.resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', name + '_east.png'))
    n.resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', name + '_north.png'))
    n.transpose(Image.FLIP_TOP_BOTTOM).resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', name + '_south.png'))
    e.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cesspit', 'Fish', name + '.png'))


def shade(im, mask, col, blur):
    # a soft tone laid over the drawing, kept inside it
    g = Image.new('RGBA', im.size, col[:3] + (0,))
    m = mask.filter(ImageFilter.GaussianBlur(blur * S))
    m = ImageChops.multiply(m, im.split()[3])
    g.putalpha(m.point(lambda v: int(v * col[3] / 255)))
    im.alpha_composite(g)


def eye(d, x, y, r, iris=(40, 30, 20, 255)):
    d.ellipse(sc([(x - r - 0.8, y - r - 0.8), (x + r + 0.8, y + r + 0.8)]), fill=OL)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(236, 226, 170, 255))
    d.ellipse(sc([(x - r * 0.62, y - r * 0.62), (x + r * 0.62, y + r * 0.62)]), fill=iris)
    d.ellipse(sc([(x - r * 0.55, y - r * 0.75), (x - r * 0.1, y - r * 0.3)]), fill=(255, 255, 255, 230))

def seg_body(d, spine, widths, fills, outline_w=0.9, bands=None):
    """A shrimp's abdomen as a tube along a spine of points (tail first), its width given at each point, with a line
    across at every joint and the plates shaded alternately."""
    top, bot = [], []
    for i in range(len(spine)):
        x0, y0 = spine[max(0, i - 1)]; x1, y1 = spine[min(len(spine) - 1, i + 1)]
        a = math.atan2(y1 - y0, x1 - x0)
        nx, ny = -math.sin(a), math.cos(a)
        w = widths[i] / 2.0
        top.append((spine[i][0] - nx * w, spine[i][1] - ny * w)); bot.append((spine[i][0] + nx * w, spine[i][1] + ny * w))
    for i in range(len(spine) - 1):
        d.polygon(sc([top[i], top[i + 1], bot[i + 1], bot[i]]), fill=fills[i % len(fills)])
    d.line(sc(top), fill=OL, width=int(outline_w * S), joint='curve')
    d.line(sc(bot), fill=OL, width=int(outline_w * S), joint='curve')
    d.line(sc([top[0], bot[0]]), fill=OL, width=int(outline_w * S))
    for i in range(1, len(spine) - 1):
        d.line(sc([top[i], bot[i]]), fill=(0, 0, 0, 90), width=int(0.8 * S))
    return top, bot


def feeler(d, pts, col, w=1.2):
    d.line(sc(pts), fill=OL, width=int((w + 1.0) * S), joint='curve')
    d.line(sc(pts), fill=col, width=int(w * S), joint='curve')


def curve(p0, p1, p2, n=24):
    out = []
    for i in range(n + 1):
        t = i / n
        out.append(((1 - t) ** 2 * p0[0] + 2 * (1 - t) * t * p1[0] + t * t * p2[0], (1 - t) ** 2 * p0[1] + 2 * (1 - t) * t * p1[1] + t * t * p2[1]))
    return out


def blob(cx, cy, rx, ry, n=90, wob=None):
    pts = []
    for i in range(n):
        a = 2 * math.pi * i / n
        k = 1.0 if wob is None else wob(a)
        pts.append((cx + rx * math.cos(a) * k, cy + ry * math.sin(a) * k))
    return pts


def mask_of(pts):
    m = Image.new('L', (W * S, W * S), 0)
    ImageDraw.Draw(m).polygon(sc(pts), fill=255)
    return m


def smooth(ps, n=6):
    out = []
    for i in range(len(ps) - 1):
        out += curve(ps[i], ((ps[i][0] + ps[i + 1][0]) / 2, (ps[i][1] + ps[i + 1][1]) / 2), ps[i + 1], n)
    return out


def tube(spine, widths):
    # the outline of a body along a spine of points, its width given at each
    top, bot = [], []
    for i in range(len(spine)):
        x0, y0 = spine[max(0, i - 1)]; x1, y1 = spine[min(len(spine) - 1, i + 1)]
        a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a)
        top.append((spine[i][0] - nx * widths[i] / 2, spine[i][1] - ny * widths[i] / 2))
        bot.append((spine[i][0] + nx * widths[i] / 2, spine[i][1] + ny * widths[i] / 2))
    return top, bot


def mottle(im, body_pts, rnd, n, cols, rmin, rmax, blur=1.2):
    m = new(); md = ImageDraw.Draw(m)
    xs = [p[0] for p in body_pts]; ys = [p[1] for p in body_pts]
    for _ in range(n):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        r = rnd.uniform(rmin, rmax)
        md.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=rnd.choice(cols))
    m = m.filter(ImageFilter.GaussianBlur(blur * S))
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body_pts)))
    im.alpha_composite(m)


def tubei(spine, ws):
    # tube() with the widths given at a few points and spread along the spine
    n = len(spine)
    out = []
    for i in range(n):
        f = i / max(1, n - 1) * (len(ws) - 1); k = min(int(f), len(ws) - 2)
        out.append(ws[k] + (ws[k + 1] - ws[k]) * (f - k))
    return tube(spine, out)


def glow_of(im, col, blur, gain=1.0):
    a = im.split()[3].filter(ImageFilter.GaussianBlur(blur * S)).point(lambda v: min(255, int(v * gain)))
    g = Image.new('RGBA', im.size, col[:3] + (0,))
    g.putalpha(a)
    return g


def spline(ps, n=10):
    # a Catmull-Rom curve through the points
    out = []
    P = [ps[0]] + list(ps) + [ps[-1]]
    for i in range(1, len(P) - 2):
        p0, p1, p2, p3 = P[i - 1], P[i], P[i + 1], P[i + 2]
        for k in range(n):
            t = k / n
            t2, t3 = t * t, t * t * t
            out.append(tuple(0.5 * ((2 * p1[j]) + (-p0[j] + p2[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t2 + (-p0[j] + 3 * p1[j] - 3 * p2[j] + p3[j]) * t3) for j in (0, 1)))
    out.append(ps[-1])
    return out






# ---------------------------------------------------------------- the lifeguard capybara (the drowned lido)
CB, CBD, CBL, CBN = (150, 96, 58, 255), (96, 58, 34, 255), (196, 142, 96, 255), (60, 40, 30, 255)


def fur(im, body, rnd, n, cols, ln=6, ang=0.15):
    m = new(); md = ImageDraw.Draw(m)
    xs = [p[0] for p in body]; ys = [p[1] for p in body]
    for _ in range(n):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        a = ang + rnd.uniform(-0.3, 0.3); l = rnd.uniform(ln * 0.6, ln)
        md.line(sc([(x, y), (x + math.cos(a) * l, y + math.sin(a) * l)]), fill=rnd.choice(cols), width=max(1, int(0.7 * S)))
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body)))
    im.alpha_composite(m)


def whistle(d, pts, wx, wy):
    # a red cord round the neck and a silver whistle on it
    d.line(sc(pts), fill=(30, 10, 10, 255), width=int(2.2 * S))
    d.line(sc(pts), fill=(214, 40, 40, 255), width=int(1.2 * S))
    d.rounded_rectangle(sc([(wx - 5, wy - 3), (wx + 5, wy + 3)]), radius=2 * S, fill=(214, 220, 228, 255), outline=OL, width=int(1 * S))
    d.ellipse(sc([(wx + 1, wy - 2), (wx + 5, wy + 2)]), fill=(150, 156, 166, 255), outline=OL)


def capy_side():
    rnd = random.Random(91)
    im = new(); d = ImageDraw.Draw(im)
    # the stubby legs, webbed feet, the far ones darker
    for x, dark in ((150, True), (70, True)):
        d.polygon(sc([(x - 8, 134), (x + 8, 134), (x + 7, 160), (x - 7, 160)]), fill=CBD)
    # the barrel of a body, no tail to speak of
    body = smooth([(54, 84), (90, 66), (150, 62), (190, 76), (204, 104), (198, 132), (170, 146), (110, 150), (70, 144), (54, 120)], 8)
    d.polygon(sc(body), fill=CB)
    shade(im, mask_of(blob(130, 70, 70, 12)), CBD[:3] + (200,), 10)
    shade(im, mask_of(blob(130, 140, 60, 10)), CBL[:3] + (160,), 8)
    fur(im, body, rnd, 420, [(110, 68, 40, 160), (190, 134, 90, 140), (80, 50, 30, 140)])
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL, width=int(1.2 * S))
    # the near legs, the webbed toes
    for x in (164, 84):
        d.polygon(sc(smooth([(x - 10, 128), (x + 10, 128), (x + 8, 160), (x - 8, 160)], 4)), fill=CB, outline=OL)
        d.polygon(sc([(x - 11, 158), (x + 11, 158), (x + 12, 166), (x - 12, 166)]), fill=CBN, outline=OL)
    # the big blunt head: deep square muzzle, small round ears, eye high and back
    head = smooth([(22, 82), (30, 62), (52, 52), (76, 56), (96, 70), (100, 100), (86, 118), (50, 124), (24, 118), (14, 100)], 8)
    d.polygon(sc(head), fill=CB)
    shade(im, mask_of(blob(56, 60, 30, 8)), CBD[:3] + (200,), 6)
    shade(im, mask_of(blob(40, 112, 22, 6)), CBL[:3] + (180,), 5)
    fur(im, head, rnd, 160, [(110, 68, 40, 150), (190, 134, 90, 130)], ln=4)
    d = ImageDraw.Draw(im)
    d.polygon(sc(head), outline=OL, width=int(1.2 * S))
    d.ellipse(sc([(64, 44), (80, 60)]), fill=CBD, outline=OL); d.ellipse(sc([(68, 48), (76, 56)]), fill=(150, 90, 80, 255))
    # the snout's dark bare patch, the nostril, the cleft lip
    d.polygon(sc(smooth([(14, 86), (22, 76), (30, 80), (28, 104), (16, 104)], 4)), fill=CBN)
    d.ellipse(sc([(17, 84), (22, 89)]), fill=(20, 12, 10, 255))
    d.line(sc([(16, 104), (36, 108)]), fill=OL, width=int(1 * S))
    # the eye, heavy-lidded and calm
    eye(d, 56, 72, 4, iris=(30, 18, 12, 255))
    d.line(sc([(51, 69), (61, 68)]), fill=CBD, width=int(1.6 * S))
    # the lifeguard's whistle on its cord
    whistle(d, smooth([(90, 72), (98, 98), (92, 120), (80, 128)], 5), 78, 132)
    return outlined(im, 1.3)


def capy_top():
    rnd = random.Random(92)
    im = new(); d = ImageDraw.Draw(im)
    for y in (70, 160):
        for s in (1, -1):
            d.ellipse(sc([(112 + s * 38 - 8, y - 7), (112 + s * 38 + 8, y + 7)]), fill=CBN, outline=OL)
    body = smooth([(112, 64), (146, 74), (154, 130), (146, 184), (112, 200), (78, 184), (70, 130), (78, 74)], 8)
    d.polygon(sc(body), fill=CB)
    shade(im, mask_of(blob(112, 130, 14, 60)), CBD[:3] + (200,), 8)
    fur(im, body, rnd, 400, [(110, 68, 40, 160), (190, 134, 90, 140)], ang=1.57)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL, width=int(1.2 * S))
    head = smooth([(112, 14), (130, 20), (138, 60), (130, 84), (112, 88), (94, 84), (86, 60), (94, 20)], 6)
    d.polygon(sc(head), fill=CB)
    fur(im, head, rnd, 120, [(110, 68, 40, 150), (190, 134, 90, 130)], ln=4, ang=1.57)
    d = ImageDraw.Draw(im)
    d.polygon(sc(head), outline=OL, width=int(1.2 * S))
    d.polygon(sc(smooth([(100, 18), (112, 12), (124, 18), (122, 28), (102, 28)], 4)), fill=CBN)
    for s in (1, -1):
        d.ellipse(sc([(112 + s * 26 - 6, 60), (112 + s * 26 + 6, 72)]), fill=CBD, outline=OL)
        eye(d, 112 + s * 18, 46, 3.2, iris=(30, 18, 12, 255))
    whistle(d, smooth([(92, 84), (112, 96), (132, 84)], 5), 112, 98)
    return outlined(im, 1.3)


# ---------------------------------------------------------------- the barker cormorant (the drowned fairground)
KB, KBD, KBG, KBZ = (34, 44, 40, 255), (14, 18, 18, 255), (70, 110, 90, 255), (140, 110, 70, 255)


def scaled_wing(im, poly, rows, rnd):
    # bronze wing feathers, each edged black, laid like scales
    d = ImageDraw.Draw(im)
    d.polygon(sc(poly), fill=KBZ)
    m = new(); md = ImageDraw.Draw(m)
    xs = [p[0] for p in poly]; ys = [p[1] for p in poly]
    for j in range(rows):
        for k in range(14):
            x = min(xs) + k * 8 + (j % 2) * 4; y = min(ys) + j * 7
            md.ellipse(sc([(x - 5, y - 4), (x + 5, y + 5)]), fill=(110 + rnd.randint(0, 30), 86, 56, 255), outline=(16, 16, 14, 255), width=int(0.9 * S))
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(poly)))
    im.alpha_composite(m)
    ImageDraw.Draw(im).polygon(sc(poly), outline=OL, width=int(1.1 * S))


def corm_side():
    rnd = random.Random(93)
    im = new(); d = ImageDraw.Draw(im)
    # the stiff wedge of a tail, the webbed foot trailing
    d.polygon(sc([(176, 100), (214, 92), (216, 102), (178, 110)]), fill=KBD, outline=OL)
    d.polygon(sc([(170, 118), (196, 130), (202, 124), (206, 136), (194, 138), (168, 124)]), fill=(30, 30, 30, 255), outline=OL)
    # the long low body, sitting deep as cormorants swim
    body = smooth([(70, 104), (100, 90), (150, 88), (182, 98), (176, 116), (140, 126), (96, 124), (72, 116)], 8)
    d.polygon(sc(body), fill=KB)
    shade(im, mask_of(blob(120, 94, 50, 6)), KBG[:3] + (180,), 6)
    d = ImageDraw.Draw(im)
    scaled_wing(im, smooth([(100, 96), (140, 90), (174, 98), (150, 110), (110, 110)], 6), 3, rnd)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    # the snaking neck up to the head
    neck = spline([(84, 102), (66, 88), (58, 66), (56, 52)], 10)
    top, bot = tubei(neck, [22, 18, 15, 14])
    np_ = top + bot[::-1]
    d.polygon(sc(np_), fill=KB)
    shade(im, mask_of(blob(64, 74, 4, 16)), KBG[:3] + (200,), 4)
    d = ImageDraw.Draw(im)
    d.polygon(sc(np_), outline=OL, width=int(1.1 * S))
    head = smooth([(42, 50), (52, 40), (66, 42), (70, 54), (60, 62), (44, 60)], 6)
    d.polygon(sc(head), fill=KB, outline=OL)
    # the shaggy crest, the white cheek, the red throat pouch
    for k in range(4):
        d.line(sc([(58 + k * 2, 43), (62 + k * 2.4, 37 - k * 0.6)]), fill=KBD, width=int(1.3 * S))
    d.polygon(sc(smooth([(46, 56), (56, 54), (60, 62), (50, 66)], 4)), fill=(236, 232, 222, 255))
    d.polygon(sc(smooth([(36, 55), (46, 55), (50, 62), (42, 66), (36, 61)], 4)), fill=(220, 70, 44, 255), outline=OL)
    # the long hooked beak
    d.polygon(sc([(46, 48), (14, 52), (10, 56), (14, 55), (46, 56)]), fill=(70, 66, 60, 255), outline=OL)
    d.line(sc([(10, 56), (12, 60)]), fill=OL, width=int(1.4 * S))
    eye(d, 52, 49, 3.2, iris=(40, 200, 170, 255))
    return outlined(im, 1.3)


def corm_top():
    rnd = random.Random(94)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc([(104, 168), (100, 212), (112, 206), (124, 212), (120, 168)]), fill=KBD, outline=OL)
    body = smooth([(112, 70), (136, 84), (142, 130), (130, 170), (112, 176), (94, 170), (82, 130), (88, 84)], 8)
    d.polygon(sc(body), fill=KB)
    for s in (1, -1):
        wing = [(112 + s * 4, 90), (112 + s * 30, 100), (112 + s * 28, 150), (112 + s * 10, 168)]
        scaled_wing(im, smooth(wing + [(112 + s * 4, 90)], 5), 11, rnd)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    neck = [(112, 74), (110, 56), (112, 40)]
    d.line(sc(neck), fill=OL, width=int(13 * S)); d.line(sc(neck), fill=KB, width=int(10 * S))
    d.ellipse(sc([(102, 26), (122, 46)]), fill=KB, outline=OL)
    d.polygon(sc([(108, 28), (112, 4), (116, 28)]), fill=(70, 66, 60, 255), outline=OL)
    d.polygon(sc([(104, 38), (112, 44), (120, 38), (112, 50)]), fill=(220, 60, 40, 255))
    for s in (1, -1): eye(d, 112 + s * 7, 32, 2.6, iris=(40, 200, 170, 255))
    return outlined(im, 1.3)


save_all('Fish_Pit_Lifeguard', capy_side(), capy_top(), flip=True)
save_all('Fish_Pit_BarkerShark', corm_side(), corm_top(), flip=True)
print('ok')
