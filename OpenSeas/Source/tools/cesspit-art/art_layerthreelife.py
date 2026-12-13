# Layer three's new life (PitLayerThreeLife.cs): four creatures, one for each of the third layer's seasons.
#   Fish_Pit_DumboOctopus    a soft pale-pink octopus the size of a fist, a dome of a mantle with two ear fins, a webbed
#                            skirt of arms with a scalloped rim, a big dark eye
#   Fish_Pit_BlanketOctopus  a small magenta octopus trailing a vast cape of violet and blue with dark eyespots, holding
#                            two stolen blue jelly threads
#   Fish_Pit_Placodus        a stout paddle-legged reptile, olive-brown with amber bands and a row of bony knobs down its
#                            back, blunt head with the front teeth sticking out
#   Fish_Pit_Narwhal         a mottled grey whale with one long spiral tusk, a rounded melon, small flippers, flukes
#   FishAnimal/<def>_{east,north,south}.png 224x224 (east side view facing right, north top view head up, south flipped)
#   Cesspit/Fish/<def>.png 128x128 (the side view)
#   python art_layerthreelife.py "<mod>/Textures/OpenSeas"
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


def save_all(name, east, north):
    e, n = fit(east), fit(north)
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


# ---------------------------------------------------------------- the dumbo octopus
DP, DP2, DP3 = (240, 186, 190, 255), (214, 140, 156, 255), (250, 222, 220, 255)


def dumbo_side():
    im = new(); d = ImageDraw.Draw(im)
    # the far ear fin, darker, behind
    d.polygon(sc(blob(80, 66, 22, 14, wob=lambda a: 1 + 0.15 * math.sin(3 * a))), fill=DP2)
    # the webbed skirt of arms below the mantle, its rim scalloped, arm tips curling
    skirt = []
    for i in range(61):
        t = i / 60
        x = 40 + 144 * t
        y = 150 + 26 * math.sin(math.pi * t) + 5 * math.sin(t * math.pi * 8)
        skirt.append((x, y))
    d.polygon(sc([(56, 112)] + skirt + [(168, 112)]), fill=DP2)
    for k in range(8):
        x = 44 + k * 19
        y = 150 + 26 * math.sin(math.pi * (x - 40) / 144)
        d.line(sc(curve((x, y), (x + 4, y + 12), (x - 3, y + 16), 10)), fill=DP2, width=int(3 * S), joint='curve')
    # the dome of the mantle
    mantle = blob(112, 98, 58, 54, wob=lambda a: 1 - 0.08 * max(0, math.sin(a)))
    d.polygon(sc(mantle), fill=DP)
    shade(im, mask_of(blob(96, 74, 28, 24)), DP3[:3] + (200,), 8)
    # rows of pale cirri under the web
    for k in range(7):
        x = 58 + k * 18
        d.line(sc([(x, 134), (x, 146)]), fill=DP3, width=int(1.2 * S))
    # the near ear fin, flapping up
    d.polygon(sc(blob(150, 54, 26, 15, wob=lambda a: 1 + 0.12 * math.sin(3 * a))), fill=DP, outline=OL)
    d.line(sc(curve((132, 60), (150, 48), (170, 52), 12)), fill=DP2, width=int(1.4 * S), joint='curve')
    # the big dark eye low on the mantle
    d.ellipse(sc([(136, 104), (160, 126)]), fill=OL)
    d.ellipse(sc([(138, 106), (158, 124)]), fill=(30, 20, 34, 255))
    d.ellipse(sc([(142, 108), (149, 115)]), fill=(240, 230, 240, 230))
    # freckles
    random.seed(5)
    for _ in range(28):
        x, y = 70 + random.random() * 80, 60 + random.random() * 70
        if (x - 112) ** 2 / 58 ** 2 + (y - 98) ** 2 / 54 ** 2 < 0.8:
            r = 0.8 + random.random() * 1.2
            d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(200, 120, 140, 200))
    return outlined(im, 1.4)


def dumbo_top():
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 112
    # the web spread out round it, scalloped
    d.polygon(sc(blob(cx, cy + 6, 72, 72, n=160, wob=lambda a: 1 + 0.06 * math.cos(8 * a))), fill=DP2)
    for k in range(8):
        a = 2 * math.pi * k / 8 + math.pi / 8
        d.line(sc([(cx + 20 * math.cos(a), cy + 6 + 20 * math.sin(a)), (cx + 66 * math.cos(a), cy + 6 + 66 * math.sin(a))]), fill=(190, 110, 130, 255), width=int(1.4 * S))
    # ear fins out to the sides
    for sgn in (-1, 1):
        d.polygon(sc(blob(cx + sgn * 56, cy - 26, 24, 14, wob=lambda a: 1 + 0.1 * math.sin(3 * a))), fill=DP, outline=OL)
    # the mantle
    d.ellipse(sc([(cx - 44, cy - 52), (cx + 44, cy + 34)]), fill=DP, outline=OL)
    shade(im, mask_of(blob(cx - 10, cy - 26, 22, 20)), DP3[:3] + (210,), 7)
    for sgn in (-1, 1):
        d.ellipse(sc([(cx + sgn * 38 - 7, cy - 4), (cx + sgn * 38 + 7, cy + 12)]), fill=OL)
        d.ellipse(sc([(cx + sgn * 38 - 5, cy - 2), (cx + sgn * 38 + 5, cy + 10)]), fill=(30, 20, 34, 255))
    return outlined(im, 1.4)


# ---------------------------------------------------------------- the blanket octopus
BM, BM2, CAPE1, CAPE2, THREAD = (200, 70, 120, 255), (150, 40, 90, 255), (150, 90, 220), (60, 110, 230), (110, 170, 255, 255)


def cape_layer(pts, top_y, bot_y, spots):
    # the cape: a sheet fading from violet at the body to blue at the hem, see-through towards the edge
    lay = new()
    ImageDraw.Draw(lay).polygon(sc(pts), fill=(255, 255, 255, 255))
    a = lay.split()[3]
    grad = Image.new('RGBA', lay.size)
    gd = ImageDraw.Draw(grad)
    for x in range(W):
        t = x / (W - 1)
        c = tuple(int(CAPE2[i] * (1 - t) + CAPE1[i] * t) for i in range(3))
        gd.rectangle([x * S, 0, (x + 1) * S, W * S], fill=c + (int(150 + 90 * t),))
    d = ImageDraw.Draw(grad)
    for (x, y, r) in spots:
        d.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=(40, 30, 90, 200))
        d.ellipse(sc([(x - r * 0.45, y - r * 0.3), (x + r * 0.45, y + r * 0.3)]), fill=(200, 220, 255, 200))
    grad.putalpha(ImageChops.multiply(grad.split()[3], a))
    return grad


def blanket_side():
    im = new()
    # the cape billowing back and up from the arms, far longer than she is, its hem rippling
    top = curve((156, 92), (90, 22), (8, 40), 40)
    hem = []
    for k in range(41):
        t = k / 40
        x = 8 + 148 * t
        y = 40 + 84 * math.sin(math.pi * min(1.0, t * 1.6) / 2) - 18 * t * t + 7 * math.sin(t * math.pi * 6)
        hem.append((x, y))
    pts = top + hem
    cape = cape_layer(pts, 40, 140, [(36, 78, 6), (66, 96, 6), (98, 104, 5), (40, 110, 4), (120, 88, 4)])
    im.alpha_composite(cape)
    bands = new(); bd = ImageDraw.Draw(bands)
    for off in (0.3, 0.55, 0.8):
        pts2 = [(top[k][0], top[k][1] + (hem[40 - k][1] - top[k][1]) * off) for k in range(41)]
        bd.line(sc(pts2), fill=(90, 60, 180, 150), width=int(1.0 * S), joint='curve')
    bands.putalpha(ImageChops.multiply(bands.split()[3], mask_of(pts)))
    im.alpha_composite(bands)
    d = ImageDraw.Draw(im)
    d.line(sc(top), fill=(70, 40, 140, 255), width=int(1.2 * S))
    # the body: a small round mantle, magenta, and arms forward
    d.ellipse(sc([(150, 70), (196, 108)]), fill=BM, outline=OL)
    shade(im, mask_of(blob(166, 80, 12, 8)), (255, 170, 200, 200), 4)
    d = ImageDraw.Draw(im)
    for k in range(3):
        d.line(sc(curve((176, 104), (196 + k * 4, 118), (204 + k * 6, 130 - k * 4), 12)), fill=OL, width=int(4.2 * S), joint='curve')
        d.line(sc(curve((176, 104), (196 + k * 4, 118), (204 + k * 6, 130 - k * 4), 12)), fill=BM2, width=int(2.6 * S), joint='curve')
    d.ellipse(sc([(180, 84), (192, 96)]), fill=OL)
    d.ellipse(sc([(182, 86), (190, 94)]), fill=(250, 210, 90, 255))
    d.rectangle(sc([(183.5, 89.3), (188.5, 90.7)]), fill=(20, 10, 10, 255))
    # the stolen threads: two blue strings of stinging beads, held out like whips
    for path in (curve((206, 126), (214, 150), (200, 176), 16), curve((214, 122), (224, 140), (220, 168), 16)):
        d.line(sc(path), fill=THREAD, width=int(1.3 * S), joint='curve')
        for j in range(0, 17, 3):
            x, y = path[j]
            d.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=(70, 120, 240, 255))
    return outlined(im, 1.2)


def blanket_top():
    im = new()
    cx = 112
    # the cape spreading down behind her like a fan
    left = curve((cx - 10, 60), (cx - 60, 120), (cx - 74, 214), 30)
    right = curve((cx + 74, 214), (cx + 60, 120), (cx + 10, 60), 30)
    hem = [(cx - 74 + 148 * i / 30, 214 + 7 * math.sin(i / 30 * math.pi * 5)) for i in range(31)]
    lay = new()
    ImageDraw.Draw(lay).polygon(sc(left + hem + right), fill=(255, 255, 255, 255))
    a = lay.split()[3]
    grad = Image.new('RGBA', lay.size)
    gd = ImageDraw.Draw(grad)
    for y in range(W):
        t = max(0.0, min(1.0, (y - 60) / 154))
        c = tuple(int(CAPE1[i] * (1 - t) + CAPE2[i] * t) for i in range(3))
        gd.rectangle([0, y * S, W * S, (y + 1) * S], fill=c + (int(240 - 90 * t),))
    grad.putalpha(ImageChops.multiply(grad.split()[3], a))
    gd = ImageDraw.Draw(grad)
    for (x, y, r) in ((cx - 30, 150, 6), (cx + 26, 140, 6), (cx - 8, 186, 5), (cx + 44, 190, 4), (cx - 50, 196, 4)):
        gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(40, 30, 90, 200))
        gd.ellipse(sc([(x - r * 0.45, y - r * 0.45), (x + r * 0.45, y + r * 0.45)]), fill=(200, 220, 255, 200))
    im.alpha_composite(grad)
    d = ImageDraw.Draw(im)
    for k in (-1, 0, 1):
        d.line(sc(curve((cx + k * 8, 70), (cx + k * 30, 140), (cx + k * 50, 210), 20)), fill=(90, 60, 180, 140), width=int(1.0 * S), joint='curve')
    # her mantle and arms forward
    d.ellipse(sc([(cx - 18, 40), (cx + 18, 82)]), fill=BM, outline=OL)
    for sgn in (-1, 1):
        d.line(sc(curve((cx + sgn * 8, 40), (cx + sgn * 22, 24), (cx + sgn * 16, 6), 12)), fill=OL, width=int(4 * S), joint='curve')
        d.line(sc(curve((cx + sgn * 8, 40), (cx + sgn * 22, 24), (cx + sgn * 16, 6), 12)), fill=BM2, width=int(2.4 * S), joint='curve')
        path = curve((cx + sgn * 16, 8), (cx + sgn * 40, 4), (cx + sgn * 54, 22), 14)
        d.line(sc(path), fill=THREAD, width=int(1.3 * S), joint='curve')
        for j in range(0, 15, 3):
            x, y = path[j]
            d.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=(70, 120, 240, 255))
    for sgn in (-1, 1):
        d.ellipse(sc([(cx + sgn * 12 - 4, 46), (cx + sgn * 12 + 4, 54)]), fill=(250, 210, 90, 255), outline=OL)
    return outlined(im, 1.2)


# ---------------------------------------------------------------- the placodus
PO, PO2, PB, PA, KN = (112, 104, 70, 255), (80, 72, 50, 255), (200, 186, 150, 255), (196, 140, 60, 255), (150, 136, 96, 255)


def paddle(d, root, tip, w, col):
    # a flipper: narrow at the root, broadening to a rounded blade, then a blunt tip
    ax, ay = root; bx, by = tip
    a = math.atan2(by - ay, bx - ax); nx, ny = -math.sin(a), math.cos(a)
    L = math.hypot(bx - ax, by - ay)
    side1, side2 = [], []
    for k in range(21):
        t = k / 20
        half = w * (0.35 + 0.65 * math.sin(math.pi * min(1.0, t * 0.9 + 0.1)) ** 0.7) * (1 - 0.6 * t ** 6) / 2
        x, y = ax + math.cos(a) * L * t, ay + math.sin(a) * L * t
        side1.append((x + nx * half, y + ny * half)); side2.append((x - nx * half, y - ny * half))
    tipcap = [(bx + math.cos(a) * w * 0.3, by + math.sin(a) * w * 0.3)]
    d.polygon(sc(side1 + tipcap + side2[::-1]), fill=col, outline=OL)
    for k in (0.45, 0.7):
        x, y = ax + math.cos(a) * L * k, ay + math.sin(a) * L * k
        d.line(sc([(x + nx * w * 0.3, y + ny * w * 0.3), (x - nx * w * 0.3, y - ny * w * 0.3)]), fill=(0, 0, 0, 70), width=int(0.8 * S))


def placodus_side():
    im = new(); d = ImageDraw.Draw(im)
    # far legs
    paddle(d, (150, 124), (170, 152), 12, PO2)
    paddle(d, (70, 124), (48, 150), 12, PO2)
    # tail, body, neck, head as one stout shape along a spine
    spine = [(6, 104), (30, 108), (56, 112), (90, 112), (124, 110), (156, 106), (180, 100), (204, 100)]
    widths = [4, 12, 26, 40, 42, 34, 22, 26]
    top, bot = [], []
    for i in range(len(spine)):
        x0, y0 = spine[max(0, i - 1)]; x1, y1 = spine[min(len(spine) - 1, i + 1)]
        a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a)
        top.append((spine[i][0] - nx * widths[i] / 2, spine[i][1] - ny * widths[i] / 2)); bot.append((spine[i][0] + nx * widths[i] / 2, spine[i][1] + ny * widths[i] / 2))
    # smooth it
    def smooth(ps):
        out = []
        for i in range(len(ps) - 1):
            out += curve(ps[i], ((ps[i][0] + ps[i + 1][0]) / 2, (ps[i][1] + ps[i + 1][1]) / 2), ps[i + 1], 6)
        return out
    body = smooth(top) + [(214, 100)] + smooth(bot)[::-1]
    d.polygon(sc(body), fill=PO)
    # the pale belly
    shade(im, mask_of(smooth([(p[0], p[1] - 8) for p in bot]) + smooth(bot)[::-1]), PB[:3] + (230,), 3)
    # amber bands across the back
    bands = new(); bd = ImageDraw.Draw(bands)
    for x in (40, 66, 92, 118, 144):
        bd.polygon(sc([(x, 80), (x + 9, 80), (x + 4, 124), (x - 5, 124)]), fill=PA[:3] + (170,))
    bands.putalpha(ImageChops.multiply(bands.split()[3], mask_of(body).filter(ImageFilter.GaussianBlur(1))))
    im.alpha_composite(bands)
    d = ImageDraw.Draw(im)
    # the knobs of bone down the back
    for i in range(1, len(top) - 2):
        for t in (0.0, 0.5):
            x = top[i][0] + (top[i + 1][0] - top[i][0]) * t; y = top[i][1] + (top[i + 1][1] - top[i][1]) * t
            d.ellipse(sc([(x - 2.6, y - 2.4), (x + 2.6, y + 2.0)]), fill=KN, outline=OL)
    d.polygon(sc(body), outline=OL, width=int(1.0 * S))
    # the blunt head: the front teeth jutting, the mouth line, the eye up high
    d.polygon(sc([(212, 104), (222, 106), (220, 110), (210, 109)]), fill=(236, 226, 200, 255), outline=OL)
    d.line(sc(curve((186, 108), (198, 110), (212, 107), 8)), fill=OL, width=int(1.0 * S))
    eye(d, 196, 94, 3.2, iris=(60, 40, 10, 255))
    # near legs, paddles
    paddle(d, (152, 116), (180, 144), 14, PO)
    paddle(d, (68, 116), (40, 142), 14, PO)
    return outlined(im, 1.4)


def placodus_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    for sgn in (-1, 1):
        paddle(d, (cx + sgn * 22, 76), (cx + sgn * 60, 96), 15, PO2)
        paddle(d, (cx + sgn * 22, 140), (cx + sgn * 56, 168), 15, PO2)
    body = blob(cx, 110, 30, 52)
    tail = [(cx - 12, 150), (cx, 214), (cx + 12, 150)]
    d.polygon(sc(tail), fill=PO, outline=OL)
    d.polygon(sc(body), fill=PO)
    neck = [(cx - 14, 64), (cx - 12, 40), (cx + 12, 40), (cx + 14, 64)]
    d.polygon(sc(neck), fill=PO)
    d.polygon(sc(blob(cx, 30, 15, 18)), fill=PO)
    allb = body + []
    bands = new(); bd = ImageDraw.Draw(bands)
    for y in (78, 98, 118, 138):
        bd.rectangle(sc([(cx - 40, y), (cx + 40, y + 7)]), fill=PA[:3] + (170,))
    bands.putalpha(ImageChops.multiply(bands.split()[3], mask_of(body)))
    im.alpha_composite(bands)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL, width=int(1.0 * S))
    d.polygon(sc(blob(cx, 30, 15, 18)), outline=OL, width=int(1.0 * S))
    d.line(sc([(cx - 12, 44), (cx - 14, 64)]), fill=OL, width=int(1.0 * S)); d.line(sc([(cx + 12, 44), (cx + 14, 64)]), fill=OL, width=int(1.0 * S))
    for y in range(52, 160, 9):
        for sgn in (-1, 1):
            d.ellipse(sc([(cx + sgn * 5 - 2.4, y - 2.4), (cx + sgn * 5 + 2.4, y + 2.4)]), fill=KN, outline=OL)
    d.polygon(sc([(cx - 5, 13), (cx - 3, 6), (cx + 3, 6), (cx + 5, 13)]), fill=(236, 226, 200, 255), outline=OL)
    for sgn in (-1, 1):
        eye(d, cx + sgn * 11, 30, 2.6, iris=(60, 40, 10, 255))
    return outlined(im, 1.4)


# ---------------------------------------------------------------- the narwhal
NG, NG2, NW, SPOT, TUSK = (150, 156, 160, 255), (84, 90, 98, 255), (226, 228, 226, 255), (60, 64, 72), (236, 226, 196, 255)


def mottle(im, body, seed, n, dark_above):
    random.seed(seed)
    lay = new(); ld = ImageDraw.Draw(lay)
    for _ in range(n):
        x, y = random.uniform(10, 200), random.uniform(60, 160)
        r = random.uniform(1.4, 3.6)
        a = int(200 * (1.0 if dark_above(y) else 0.35))
        ld.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=SPOT + (a,))
    lay.putalpha(ImageChops.multiply(lay.split()[3], mask_of(body)))
    im.alpha_composite(lay)


def nh(t, big):
    # the narwhal's depth along it, tail (0) to head (1): a thin stock, a deep body, the head still deep
    u = min(1.0, t / 0.6)
    return big * (math.sin(math.pi / 2 * u) ** 1.4) * (1 - 0.28 * max(0.0, (t - 0.6) / 0.4) ** 2) + 2


def narwhal_side():
    im = new(); d = ImageDraw.Draw(im)
    # the flukes at the back
    d.polygon(sc([(36, 106), (12, 86), (2, 92), (14, 106), (2, 122), (12, 128), (36, 110)]), fill=NG2)
    body = [(30 + 150 * k / 90, 108 - nh(k / 90, 30)) for k in range(91)]
    under = [(30 + 150 * k / 90, 108 + nh(k / 90, 24)) for k in range(91)]
    ht, hu = nh(1, 30), nh(1, 24)
    cy, ry = 108 + (hu - ht) / 2, (ht + hu) / 2
    melon = [(180 + 20 * math.cos(a), cy + ry * math.sin(a)) for a in [-math.pi / 2 + math.pi * k / 24 for k in range(25)]]
    outline = body + melon + under[::-1]
    d.polygon(sc(outline), fill=NG)
    # pale belly, dark back, and the mottling
    shade(im, mask_of([(p[0], p[1] - 10) for p in under] + under[::-1]), NW[:3] + (230,), 4)
    shade(im, mask_of(body + [(p[0], p[1] + 14) for p in body][::-1]), NG2[:3] + (200,), 6)
    mottle(im, outline, 11, 140, lambda y: y < 104)
    d = ImageDraw.Draw(im)
    d.polygon(sc(outline), outline=OL, width=int(1.0 * S))
    # the flipper
    d.polygon(sc([(150, 116), (138, 136), (128, 138), (136, 118)]), fill=NG2, outline=OL)
    # the eye and the mouth line
    d.ellipse(sc([(178, 104), (183, 109)]), fill=OL)
    d.line(sc(curve((186, 118), (192, 119), (197, 115), 6)), fill=OL, width=int(0.9 * S))
    # the tusk: a long spiral out of the upper lip, pointing ahead
    tip, root = (240, 96), (196, 104)
    L = math.hypot(tip[0] - root[0], tip[1] - root[1])
    d.polygon(sc([(root[0], root[1] - 2.6), tip, (root[0], root[1] + 2.6)]), fill=TUSK, outline=OL)
    for k in range(1, 9):
        t = k / 9
        x, y = root[0] + (tip[0] - root[0]) * t, root[1] + (tip[1] - root[1]) * t
        w = 2.6 * (1 - t)
        d.line(sc([(x - 1.2, y - w), (x + 1.2, y + w)]), fill=(150, 130, 100, 255), width=int(0.7 * S))
    return outlined(im, 1.4)


def narwhal_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc([(cx - 4, 200), (cx - 30, 222), (cx - 24, 212), (cx, 194), (cx + 24, 212), (cx + 30, 222), (cx + 4, 200)]), fill=NG2, outline=OL)
    body = [(cx + nh(k / 90, 26), 200 - 150 * k / 90) for k in range(91)]
    hw = nh(1, 26)
    outline = body + [(cx + hw * math.cos(a), 50 - 18 * math.sin(a)) for a in [math.pi * k / 20 for k in range(21)]] + [(2 * cx - x, y) for (x, y) in body[::-1]]
    d.polygon(sc(outline), fill=NG2)
    mottle(im, outline, 12, 120, lambda y: True)
    d = ImageDraw.Draw(im)
    d.polygon(sc(outline), outline=OL, width=int(1.0 * S))
    for sgn in (-1, 1):
        d.polygon(sc([(cx + sgn * 22, 80), (cx + sgn * 44, 98), (cx + sgn * 40, 104), (cx + sgn * 20, 92)]), fill=NG2, outline=OL)
    d.polygon(sc([(cx - 5, 34), (cx - 6, -10), (cx - 1, 34)]), fill=TUSK, outline=OL)
    for k in range(1, 8):
        y = 34 - 44 * k / 8
        d.line(sc([(cx - 5.4, y + 1), (cx - 2.6, y - 1)]), fill=(150, 130, 100, 255), width=int(0.7 * S))
    return outlined(im, 1.4)


save_all('Fish_Pit_DumboOctopus', dumbo_side(), dumbo_top())
save_all('Fish_Pit_BlanketOctopus', blanket_side(), blanket_top())
save_all('Fish_Pit_Placodus', placodus_side(), placodus_top())
save_all('Fish_Pit_Narwhal', narwhal_side(), narwhal_top())
