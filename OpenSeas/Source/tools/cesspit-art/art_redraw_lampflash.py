# Redraw: two of the plainest creatures of the pit, given their character.
#   Fish_Pit_Flashlightfish  the glass forest, at night: was a lone black blob. Now a little shoal of them, deep-bodied
#                            and black with a white-edged fin, each with its great bean of a light under the eye
#                            glowing blue-green, and the dark lid that blinks it: one half shut, one shut, the rest lit
#   Fish_Pit_PitchLamprey    the tar pits, at night: was a thin black line. Now a thick lamprey in an S, black with a
#                            tarry sheen, the round sucking disc of a mouth open with its rings of yellow teeth, the row
#                            of seven gill pores, the low fins running into the tail, and tar dripping off it
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_lampflash.py "<mod>/Textures/OpenSeas"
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






def body_poly(top, bot):
    return top + bot[::-1]


# ---------------------------------------------------------------- the flashlightfish
FB, FB2, GL = (30, 32, 42, 255), (50, 54, 70, 255), (120, 240, 230)


def flash_one(d, im, glows, x, y, L, lid, flip=False):
    # one fish, head to the left: deep body, forked tail, the light under the eye
    k = -1 if flip else 1
    spine = [(x - L * 0.52, y + 1), (x - L * 0.47, y), (x - L * 0.38, y - 1), (x - L * 0.2, y - 1), (x, y), (x + L * 0.28, y + 1), (x + L * 0.4, y + 1)]
    top, bot = tubei(spine, [L * 0.06, L * 0.24, L * 0.36, L * 0.44, L * 0.4, L * 0.16, L * 0.08])
    tx = x + L * 0.4
    d.polygon(sc([(tx - 2, y + 1), (tx + L * 0.16, y - L * 0.18), (tx + L * 0.1, y + 1), (tx + L * 0.16, y + L * 0.2)]), fill=FB2, outline=OL)
    d.polygon(sc(smooth([(x - L * 0.05, y - L * 0.2), (x + L * 0.12, y - L * 0.33), (x + L * 0.28, y - L * 0.1)], 4)), fill=FB2, outline=OL)
    d.polygon(sc(smooth([(x - L * 0.02, y + L * 0.2), (x + L * 0.14, y + L * 0.3), (x + L * 0.28, y + L * 0.08)], 4)), fill=FB2, outline=OL)
    poly = body_poly(top, bot)
    d.polygon(sc(poly), fill=FB, outline=OL)
    # the white edge of the dorsal and the line of the side
    d.line(sc(smooth([(x - L * 0.05, y - L * 0.2), (x + L * 0.12, y - L * 0.33), (x + L * 0.28, y - L * 0.1)], 4)), fill=(200, 206, 220, 255), width=int(0.8 * S))
    d.line(sc([(x - L * 0.2, y - 1), (x + L * 0.36, y + 1)]), fill=(70, 76, 96, 255), width=int(0.6 * S))
    # the eye, and under it the bean of light, lit or lidded
    ex, ey = x - L * 0.36, y - L * 0.08
    eye(d, ex, ey, L * 0.06, (10, 10, 16, 255))
    lx, ly, lw, lh = ex, ey + L * 0.11, L * 0.12, L * 0.06
    d.ellipse(sc([(lx - lw, ly - lh), (lx + lw, ly + lh)]), fill=(200, 255, 248, 255) if lid < 1 else (20, 20, 26, 255), outline=OL)
    if lid > 0:
        # the black lid pulled up over it, half or all the way
        d.chord(sc([(lx - lw, ly - lh), (lx + lw, ly + lh)]), 0, 180 if lid >= 1 else 0, fill=(18, 18, 24, 255)) if lid >= 1 else d.pieslice(sc([(lx - lw, ly - lh), (lx + lw, ly + lh)]), 0, 180, fill=(18, 18, 24, 255))
    if lid < 1: glows.append((lx, ly, lw * (2.0 if lid == 0 else 1.3)))


def add_glow(out, glows, a=200):
    # the glow under the fish, too faint to count as body; the bright bean itself is drawn on the fish
    g = Image.new('RGBA', out.size, GL + (0,)); gd = ImageDraw.Draw(g)
    for lx, ly, r in glows:
        gd.ellipse(sc([(lx - r * 1.4, ly - r * 1.1), (lx + r * 1.4, ly + r * 1.1)]), fill=GL + (a,))
    g = g.filter(ImageFilter.GaussianBlur(4 * S))
    g.putalpha(g.split()[3].point(lambda v: min(v, 38)))
    g.alpha_composite(out)
    return g


def flash_side():
    im = new(); d = ImageDraw.Draw(im)
    glows = []
    for (x, y, L, lid) in ((80, 74, 70, 0), (150, 96, 66, 1), (88, 140, 74, 0), (156, 160, 62, 0.5)):
        flash_one(d, im, glows, x, y, L, lid)
    return add_glow(outlined(im), glows)


def flash_top():
    im = new(); d = ImageDraw.Draw(im)
    glows = []
    for (x, y, L) in ((80, 96, 70), (144, 70, 64), (140, 156, 70)):
        spine = [(x, y - L * 0.5), (x, y - L * 0.25), (x, y + L * 0.1), (x, y + L * 0.38)]
        top, bot = tubei(spine, [L * 0.16, L * 0.22, L * 0.16, L * 0.06])
        d.polygon(sc([(x, y + L * 0.36), (x - L * 0.14, y + L * 0.54), (x, y + L * 0.47), (x + L * 0.14, y + L * 0.54)]), fill=FB2, outline=OL)
        d.polygon(sc(body_poly(top, bot)), fill=FB, outline=OL)
        d.line(sc([(x, y - L * 0.2), (x, y + L * 0.3)]), fill=(200, 206, 220, 255), width=int(0.8 * S))
        for s in (-1, 1):
            lx, ly = x + s * L * 0.1, y - L * 0.36
            d.ellipse(sc([(lx - L * 0.04, ly - L * 0.07), (lx + L * 0.04, ly + L * 0.07)]), fill=(200, 255, 248, 255), outline=OL)
            glows.append((lx, ly, L * 0.12))
            eye(d, x + s * L * 0.09, y - L * 0.44, L * 0.04, (10, 10, 16, 255))
    return add_glow(outlined(im), glows)


# ---------------------------------------------------------------- the pitch lamprey
LB, LS = (26, 22, 20, 255), (120, 104, 80)


def lam_spine(cx, cy, L, amp, n=40):
    # an S, head to the left
    return [(cx - L / 2 + L * i / n, cy + math.sin(i / n * math.pi * 2.0) * amp) for i in range(n + 1)]


def lam_side():
    rnd = random.Random(4131)
    im = new(); d = ImageDraw.Draw(im)
    sp = lam_spine(118, 112, 168, 22)
    ws = [20, 24, 24, 23, 21, 18, 14, 9, 4]
    top, bot = tubei(sp, ws)
    poly = body_poly(top, bot)
    # the low fins along the back half, running into the tail
    fin_t, _ = tubei(sp[22:], [6, 9, 10, 8, 4])
    _, fin_b = tubei(sp[30:], [6, 8, 6, 3])
    d.polygon(sc(fin_t + [p for p in sp[22:]][::-1]), fill=(52, 44, 38, 255), outline=OL)
    d.polygon(sc(fin_b + [p for p in sp[30:]][::-1]), fill=(52, 44, 38, 255), outline=OL)
    d.polygon(sc(poly), fill=LB, outline=OL)
    # the tarry sheen: long soft highlights along the top of each curve
    sheen = new(); sd = ImageDraw.Draw(sheen)
    for a, b in ((2, 12), (16, 26), (28, 36)):
        sd.line(sc([(p[0], p[1] - ws[min(8, int(i / 40 * 8))] * 0.25) for i, p in enumerate(sp) if a <= i <= b]), fill=LS + (190,), width=int(1.6 * S), joint='curve')
    sheen = sheen.filter(ImageFilter.GaussianBlur(0.8 * S))
    sheen.putalpha(ImageChops.multiply(sheen.split()[3], mask_of(poly)))
    im.alpha_composite(sheen)
    d = ImageDraw.Draw(im)
    # the seven gill pores behind the eye
    for k in range(7):
        i = 4 + k
        px, py = sp[i][0], sp[i][1] - 1
        d.ellipse(sc([(px - 1.3, py - 1.3), (px + 1.3, py + 1.3)]), fill=(90, 70, 60, 255), outline=OL)
    eye(d, sp[2][0], sp[2][1] - 5, 2.8, (30, 20, 10, 255))
    # the sucking disc of a mouth, turned to us, rings of yellow teeth
    mx, my = sp[0][0] - 4, sp[0][1] + 2
    d.ellipse(sc([(mx - 9, my - 12), (mx + 7, my + 12)]), fill=(120, 60, 60, 255), outline=OL)
    d.ellipse(sc([(mx - 5, my - 7), (mx + 4, my + 7)]), fill=(40, 14, 16, 255), outline=OL)
    for ring, (rx, ry, n) in enumerate(((7, 10, 14), (4.4, 6.0, 9))):
        for k in range(n):
            a = 2 * math.pi * k / n
            tx, ty = mx - 1 + math.cos(a) * rx, my + math.sin(a) * ry
            d.polygon(sc([(tx - 0.9, ty), (tx + 0.9, ty), (mx - 1 + math.cos(a) * rx * 0.8, my + math.sin(a) * ry * 0.8)]), fill=(240, 210, 110, 255))
    out = outlined(im)
    # tar dripping off its belly
    d = ImageDraw.Draw(out)
    for i in (9, 18, 27):
        px, py = bot[i * len(bot) // 41][0], bot[i * len(bot) // 41][1]
        L = rnd.uniform(5, 9)
        d.line(sc([(px, py), (px, py + L)]), fill=(20, 16, 14, 255), width=int(1.6 * S))
        d.ellipse(sc([(px - 2, py + L - 1), (px + 2, py + L + 3)]), fill=(20, 16, 14, 255))
        d.ellipse(sc([(px - 0.8, py + L), (px + 0.2, py + L + 1)]), fill=(150, 130, 100, 255))
    return out


def lam_top():
    im = new(); d = ImageDraw.Draw(im)
    sp = [(112 + math.sin(i / 40 * math.pi * 2.0) * 22, 28 + 168 * i / 40) for i in range(41)]
    ws = [22, 24, 24, 22, 20, 17, 13, 8, 4]
    top, bot = tubei(sp, ws)
    poly = body_poly(top, bot)
    d.polygon(sc(poly), fill=LB, outline=OL)
    sheen = new(); sd = ImageDraw.Draw(sheen)
    sd.line(sc([(p[0] - 3, p[1]) for p in sp[2:34]]), fill=LS + (170,), width=int(1.8 * S), joint='curve')
    sheen = sheen.filter(ImageFilter.GaussianBlur(0.9 * S))
    sheen.putalpha(ImageChops.multiply(sheen.split()[3], mask_of(poly)))
    im.alpha_composite(sheen)
    d = ImageDraw.Draw(im)
    d.line(sc(sp[24:]), fill=(52, 44, 38, 255), width=int(2.4 * S))      # the fin, seen edge on
    for s in (-1, 1):
        eye(d, sp[3][0] + s * 7, sp[3][1], 2.6, (30, 20, 10, 255))
        for k in range(7):
            i = 5 + k
            d.ellipse(sc([(sp[i][0] + s * 9 - 1.1, sp[i][1] - 1.1), (sp[i][0] + s * 9 + 1.1, sp[i][1] + 1.1)]), fill=(90, 70, 60, 255), outline=OL)
    # the disc at the front, seen from above as a rounded hood
    d.ellipse(sc([(sp[0][0] - 12, sp[0][1] - 10), (sp[0][0] + 12, sp[0][1] + 6)]), fill=(120, 60, 60, 255), outline=OL)
    for k in range(9):
        a = math.pi + math.pi * k / 8
        tx, ty = sp[0][0] + math.cos(a) * 9, sp[0][1] - 2 + math.sin(a) * 6
        d.ellipse(sc([(tx - 0.9, ty - 0.9), (tx + 0.9, ty + 0.9)]), fill=(240, 210, 110, 255))
    return outlined(im)


save_all('Fish_Pit_Flashlightfish', flash_side(), flash_top(), flip=True)
save_all('Fish_Pit_PitchLamprey', lam_side(), lam_top(), flip=True)
print('done')
