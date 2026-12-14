# The Pitch Wyrm (Design/PitLeviathans.md), the tar pits' leviathan, and its trophy and two dishes.
#   Fish_Pit_PitchWyrm            (redrawn with fins for legs in art_redraw588.py) a wyrm as black and glossy as pitch: a long salamander body in an S, a low rough
#                                 ridge down its back, stubby legs, red feathery frills behind a blunt head, a round
#                                 hagfish mouth ringed with teeth, eyes like coals, pitch hanging off its belly in drips
#   Cesspit/PitPitchWyrmSkull     its trophy: a long low skull black as jet on a block of asphalt, a coal in each eye
#   Cooking/SignaturePitchWyrm    black sashimi: slices black above and white below fanned on black rice, wasabi
#   Cooking/SignatureWyrmKabayaki kabayaki: lacquered dark fillets over rice in a red-and-black lacquer box, sansho
#   python art_pitchwyrm.py "<mod>/Textures/OpenSeas"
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






def poly(top, bot): return top + bot[::-1]


def rot90(im): return im.rotate(90, resample=Image.BICUBIC, expand=False)



def clip_to(layer, body):
    layer.putalpha(ImageChops.multiply(layer.split()[3], mask_of(body)))
    return layer


def lerpc(a, b, t): return tuple(int(a[k] + (b[k] - a[k]) * t) for k in range(3)) + (255,)


GLS, GLSD, GLSL, RIM = (196, 232, 240, 255), (130, 176, 194, 255), (236, 250, 252, 255), (255, 255, 255, 255)
SPEC = [(255, 90, 90), (255, 160, 60), (255, 230, 80), (110, 240, 110), (90, 190, 255), (120, 110, 255), (220, 110, 255)]


PITCH, PITCH2, SHEEN, FRILL, FRILLD, EMBER = (22, 20, 24, 255), (40, 36, 42, 255), (150, 150, 170, 255), (196, 54, 44, 255), (120, 24, 24, 255), (255, 140, 50, 255)


def coal_eye(d, im, x, y, r):
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(x - r * 2.2, y - r * 2.2), (x + r * 2.2, y + r * 2.2)]), fill=(255, 120, 40, 120))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(r * 0.9 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(x - r - 0.8, y - r - 0.8), (x + r + 0.8, y + r + 0.8)]), fill=OL)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(200, 60, 20, 255))
    d.ellipse(sc([(x - r * 0.6, y - r * 0.6), (x + r * 0.6, y + r * 0.6)]), fill=EMBER)
    d.ellipse(sc([(x - r * 0.25, y - r * 0.35), (x + r * 0.15, y + r * 0.05)]), fill=(255, 230, 160, 255))


def frill(d, root, ang, L, n, w):
    # a feathery external gill: a stalk with fine filaments down both sides
    pts = [(root[0] + math.cos(ang) * L * t, root[1] + math.sin(ang) * L * t) for t in (0, 0.5, 1.0)]
    for k in range(n):
        t = 0.15 + 0.85 * k / max(1, n - 1)
        x, y = root[0] + math.cos(ang) * L * t, root[1] + math.sin(ang) * L * t
        for s in (-1, 1):
            a2 = ang + s * 1.1
            d.line(sc([(x, y), (x + math.cos(a2) * w * (1.1 - t * 0.6), y + math.sin(a2) * w * (1.1 - t * 0.6))]), fill=FRILL, width=int(1.1 * S))
    d.line(sc(pts), fill=FRILLD, width=int(2.0 * S))


def wyrm_side():
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(204, 104), (182, 100), (156, 112), (126, 124), (96, 114), (66, 102), (40, 110), (14, 120)], 10)
    n = len(spine)
    ws = []
    for i in range(n):
        t = i / (n - 1)
        ws.append(8 + 42 * min(1.0, (t + 0.02) / 0.12) ** 0.4 * (1 - t) ** 0.5)
    bot, top = tube(spine, ws)       # the spine runs right to left, so tube's first side is the belly
    body = poly(top, bot)
    # legs, under the body (two pairs, short, splayed, three toes)
    lg = new(); ld = ImageDraw.Draw(lg)
    for (i0, back) in ((int(n * 0.2), 1), (int(n * 0.5), 0)):
        x, y = bot[i0]
        for k, dx in enumerate((-6, 5)):
            fx, fy = x + dx + (k - 0.5) * 6, y + 14
            ld.line(sc([(x + dx * 0.4, y - 6), (x + dx, y + 6), (fx, fy)]), fill=PITCH2, width=int(7 * S), joint='curve')
            for t in (-1, 0, 1):
                ld.line(sc([(fx, fy), (fx + t * 4 + 2, fy + 3)]), fill=PITCH2, width=int(2.0 * S))
    im.alpha_composite(lg)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=PITCH)
    # a low ragged ridge down the back, bumped like set asphalt
    rg = new(); rd = ImageDraw.Draw(rg)
    for i in range(6, n - 4, 3):
        x, y = top[i]
        h = 3.5 + 2.5 * math.sin(i * 1.7) ** 2
        rd.polygon(sc([(x - 3, y + 1.5), (x - 0.5, y - h), (x + 2.5, y - h * 0.6), (x + 3.5, y + 1.5)]), fill=PITCH2)
    im.alpha_composite(rg)
    # the sheen: a long glossy highlight along the upper flank, broken
    sh = new(); shd = ImageDraw.Draw(sh)
    for a, b in ((4, 18), (22, 40), (44, 60), (63, 70)):
        seg = [(top[i][0] * 0.62 + spine[i][0] * 0.38, top[i][1] * 0.62 + spine[i][1] * 0.38) for i in range(a, min(b, n - 1))]
        if len(seg) > 1: shd.line(sc(seg), fill=SHEEN[:3] + (200,), width=int(1.6 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(0.6 * S)), body))
    rf = new(); rfd = ImageDraw.Draw(rf)                                                                    # warm reflected light below
    rfd.line(sc([(x, y - 2) for x, y in bot[3:n - 6]]), fill=(120, 60, 30, 170), width=int(3 * S))
    im.alpha_composite(clip_to(rf.filter(ImageFilter.GaussianBlur(1.6 * S)), body))
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    # pitch hanging off the belly in drips
    rnd = random.Random(5261)
    for i in range(8, n - 10, 5):
        x, y = bot[i]
        L = rnd.uniform(4, 10)
        od.line(sc([(x, y - 1), (x, y + L)]), fill=PITCH, width=int(2.2 * S))
        od.ellipse(sc([(x - 1.8, y + L - 1.6), (x + 1.8, y + L + 2)]), fill=PITCH)
        od.ellipse(sc([(x - 0.6, y + L - 0.6), (x + 0.3, y + L + 0.6)]), fill=SHEEN)
    # the frills, behind the head
    hx, hy = spine[4]
    for k, a in enumerate((-2.0, -2.5, -2.95)):
        frill(od, (hx - 2 + k * 2, hy - 12 + k * 8), a, 26 - k * 3, 7, 8)
    # the head: blunt, the round mouth ringed with teeth
    mx, my = spine[0][0] - 1, spine[0][1] + 2
    od.ellipse(sc([(mx - 5, my - 9), (mx + 4, my + 9)]), fill=(120, 30, 30, 255), outline=OL)
    for k in range(7):
        a = -1.3 + k * 0.43
        tx, ty = mx + math.cos(a) * 4, my + math.sin(a) * 8
        od.polygon(sc([(tx, ty), (tx - 2.6, ty - 0.8), (tx - 2.6, ty + 0.8)]), fill=(240, 226, 196, 255))
    for s in (-1, 1):                                                                                      # barbels
        od.line(sc(spline([(mx - 2, my + s * 6), (mx + 6, my + s * 10), (mx + 10, my + s * 9)], 6)), fill=PITCH2, width=int(1.4 * S))
    coal_eye(od, out, spine[1][0] - 3, spine[1][1] - 10, 5.0)
    return out


def wyrm_top():
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(112, 14), (106, 40), (124, 74), (128, 110), (100, 146), (96, 176), (118, 212)], 10)
    n = len(spine)
    ws = [10 + 38 * min(1.0, (i / (n - 1) + 0.02) / 0.12) ** 0.4 * (1 - i / (n - 1)) ** 0.5 for i in range(n)]
    top, bot = tube(spine, ws)
    body = poly(top, bot)
    lg = new(); ld = ImageDraw.Draw(lg)
    for i0 in (int(n * 0.22), int(n * 0.52)):
        for side in (top, bot):
            x, y = side[i0]; cx, cy = spine[i0]
            dx, dy = x - cx, y - cy; m = math.hypot(dx, dy) or 1
            fx, fy = x + dx / m * 12, y + dy / m * 12 + 4
            ld.line(sc([(cx, cy), (fx, fy)]), fill=PITCH2, width=int(5.5 * S))
            for t in (-1, 0, 1): ld.line(sc([(fx, fy), (fx + dx / m * 4 + t * 2.5, fy + dy / m * 4 + t * 2.5)]), fill=PITCH2, width=int(2 * S))
    im.alpha_composite(lg)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=PITCH)
    sh = new(); shd = ImageDraw.Draw(sh)
    shd.line(sc([(x - 3, y) for x, y in spine[4:n - 6]]), fill=SHEEN[:3] + (170,), width=int(2.0 * S))
    rg = ImageDraw.Draw(sh)
    for i in range(6, n - 4, 3):
        x, y = spine[i]
        rg.ellipse(sc([(x - 2, y - 2), (x + 2, y + 2)]), fill=PITCH2)
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(0.6 * S)), body))
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    hx, hy = spine[3]
    for s in (-1, 1):
        for k in range(3):
            a = (0.05 + 0.4 * k) if s > 0 else (math.pi - 0.05 - 0.4 * k)
            frill(od, (hx + s * 15, hy + k * 6 - 4), a, 22 - k * 3, 6, 7)
    mx, my = spine[0]
    od.ellipse(sc([(mx - 8, my - 2), (mx + 8, my + 8)]), fill=(120, 30, 30, 255), outline=OL)
    for s in (-1, 1): coal_eye(od, out, mx + s * 11, my + 12, 4.2)
    return out


def skull_trophy():
    R = 128
    im = Image.new('RGBA', (R * S, R * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse(sc([(14, 104), (116, 122)]), fill=(0, 0, 0, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2.5 * S)))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(20, 98), (30, 84), (100, 84), (110, 98), (104, 112), (26, 112)]), fill=(46, 42, 40, 255), outline=OL)   # the asphalt block
    d.polygon(sc([(30, 84), (100, 84), (110, 98), (20, 98)]), fill=(64, 58, 56, 255), outline=OL)
    rnd = random.Random(5262)
    for k in range(30):
        x, y = rnd.uniform(26, 104), rnd.uniform(86, 110)
        d.point((x * S, y * S), fill=(110, 104, 96, 255))
    # the skull: long and low, wide flat snout, the sockets on top
    sk = [(14, 70), (20, 56), (44, 46), (78, 44), (104, 50), (116, 62), (114, 76), (96, 84), (40, 86), (18, 80)]
    d.polygon(sc(sk), fill=(20, 18, 22, 255), outline=OL)
    g = Image.new('RGBA', im.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(g)
    gd.line(sc([(24, 58), (46, 50), (78, 48), (100, 54)]), fill=(170, 170, 190, 220), width=int(2.2 * S))   # the gloss
    gd.line(sc([(30, 78), (90, 80)]), fill=(110, 110, 130, 160), width=int(1.4 * S))
    m = Image.new('L', im.size, 0); ImageDraw.Draw(m).polygon(sc(sk), fill=255)
    g = g.filter(ImageFilter.GaussianBlur(0.8 * S)); g.putalpha(ImageChops.multiply(g.split()[3], m)); im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    for k in range(9):                                                                                      # the teeth along the jaw
        x = 22 + k * 9
        d.polygon(sc([(x, 82), (x + 2.5, 90), (x + 5, 82)]), fill=(226, 214, 190, 255), outline=OL)
    d.line(sc([(18, 80), (100, 82)]), fill=OL, width=int(1.2 * S))
    for x, y in ((70, 58), (92, 60)):                                                                       # the coals in the sockets
        d.ellipse(sc([(x - 8, y - 6), (x + 8, y + 6)]), fill=(10, 8, 10, 255), outline=OL)
        gl = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(gl).ellipse(sc([(x - 9, y - 8), (x + 9, y + 8)]), fill=(255, 110, 30, 150))
        im.alpha_composite(gl.filter(ImageFilter.GaussianBlur(3 * S)))
        d = ImageDraw.Draw(im)
        d.ellipse(sc([(x - 4.5, y - 3.5), (x + 4.5, y + 3.5)]), fill=(220, 70, 20, 255))
        d.ellipse(sc([(x - 2.5, y - 2), (x + 1.5, y + 1)]), fill=(255, 200, 110, 255))
    for x0, y0 in ((36, 60), (48, 56)):                                                                      # nostrils
        d.ellipse(sc([(x0 - 2.5, y0 - 1.5), (x0 + 2.5, y0 + 1.5)]), fill=(6, 6, 8, 255))
    return im.resize((R, R), Image.LANCZOS)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def black_sashimi():
    rnd = random.Random(5263)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(14, 30), (118, 118)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.rounded_rectangle(sc([(8, 28), (118, 108)]), radius=10 * S, fill=(210, 200, 186, 255), outline=OL, width=int(1.3 * S))   # a pale stone plate
    d.rounded_rectangle(sc([(12, 32), (114, 104)]), radius=8 * S, fill=(226, 218, 204, 255))
    rice = dnew(); rd = ImageDraw.Draw(rice)                                                                # black rice
    rd.ellipse(sc([(22, 52), (98, 98)]), fill=(40, 28, 44, 255))
    for k in range(320):
        x, y = rnd.uniform(24, 96), rnd.uniform(54, 96)
        if ((x - 60) / 38) ** 2 + ((y - 75) / 23) ** 2 > 1: continue
        a = rnd.uniform(0, 3.14)
        rd.line(sc([(x, y), (x + math.cos(a) * 1.6, y + math.sin(a) * 1.0)]), fill=rnd.choice([(70, 46, 80, 255), (90, 60, 100, 255), (30, 22, 34, 255)]), width=int(0.9 * S))
    im.alpha_composite(rice)
    d = ImageDraw.Draw(im)
    for k in range(6):                                                                                       # the slices, fanned
        a = math.radians(-150 + k * 22)
        cx, cy = 62 + math.cos(a) * 12, 76 + math.sin(a) * 8
        ex, ey = 62 + math.cos(a) * 36, 76 + math.sin(a) * 24
        nx, ny = -math.sin(a), math.cos(a)
        sl = [(cx - nx * 5, cy - ny * 5), (ex - nx * 6, ey - ny * 6), (ex + nx * 6, ey + ny * 6), (cx + nx * 5, cy + ny * 5)]
        d.polygon(sc(sl), fill=(246, 242, 236, 255), outline=OL)
        sk = [(cx - nx * 5, cy - ny * 5), (ex - nx * 6, ey - ny * 6), (ex - nx * 2.4, ey - ny * 2.4), (cx - nx * 2, cy - ny * 2)]
        d.polygon(sc(sk), fill=PITCH)
        d.line(sc([(cx - nx * 4.2, cy - ny * 4.2), (ex - nx * 5, ey - ny * 5)]), fill=SHEEN, width=int(0.7 * S))
        d.line(sc([(cx + nx * 2.5, cy + ny * 2.5), (ex + nx * 3, ey + ny * 3)]), fill=(255, 214, 204, 255), width=int(0.6 * S))
    d.ellipse(sc([(88, 40), (104, 52)]), fill=(120, 176, 70, 255), outline=OL, width=int(0.9 * S))         # wasabi
    d.ellipse(sc([(91, 42), (97, 46)]), fill=(170, 214, 110, 255))
    d.polygon(sc([(18, 44), (40, 36), (46, 46), (24, 52)]), fill=(70, 130, 60, 255), outline=OL)           # a leaf
    d.line(sc([(20, 47), (44, 41)]), fill=(140, 190, 110, 255), width=int(0.7 * S))
    dsave(im, 'SignaturePitchWyrm')


def kabayaki():
    rnd = random.Random(5264)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).rounded_rectangle(sc([(12, 34), (122, 118)]), radius=6 * S, fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.rounded_rectangle(sc([(8, 26), (118, 110)]), radius=6 * S, fill=(26, 18, 20, 255), outline=OL, width=int(1.3 * S))       # the lacquer box, black outside
    d.rounded_rectangle(sc([(13, 31), (113, 105)]), radius=4 * S, fill=(160, 30, 30, 255))                                       # red inside
    d.line(sc([(14, 30), (112, 30)]), fill=(120, 110, 110, 255), width=int(1.0 * S))
    d.rounded_rectangle(sc([(17, 35), (109, 101)]), radius=3 * S, fill=(246, 242, 232, 255))                                    # the rice
    for k in range(200):
        x, y = rnd.uniform(18, 108), rnd.uniform(36, 100)
        d.point((x * S, y * S), fill=(226, 220, 206, 255))
    for k, y in enumerate((40, 62, 80)):                                                                     # the glazed fillets
        fl = [(20, y), (106, y - 2), (106, y + 18), (20, y + 20)]
        d.polygon(sc(fl), fill=(108, 52, 22, 255), outline=OL)
        g = dnew(); gd = ImageDraw.Draw(g)
        gd.polygon(sc([(22, y + 2), (104, y), (104, y + 7), (22, y + 9)]), fill=(196, 120, 50, 180))
        m = Image.new('L', g.size, 0); ImageDraw.Draw(m).polygon(sc(fl), fill=255)
        g = g.filter(ImageFilter.GaussianBlur(2 * S)); g.putalpha(ImageChops.multiply(g.split()[3], m)); im.alpha_composite(g)
        d = ImageDraw.Draw(im)
        for j in range(8):                                                                                   # charred grill marks
            x = 26 + j * 10.5
            d.line(sc([(x, y + 1), (x + 4, y + 17)]), fill=(46, 20, 10, 255), width=int(1.3 * S))
        d.line(sc([(24, y + 3), (100, y + 1)]), fill=(255, 220, 150, 255), width=int(0.9 * S))              # the lacquer shine
        d.line(sc([(20, y + 19), (106, y + 16)]), fill=(30, 26, 30, 255), width=int(1.6 * S))               # the black skin underneath
    for k in range(22):                                                                                      # sansho
        x, y = rnd.uniform(24, 104), rnd.uniform(40, 98)
        d.ellipse(sc([(x - 0.7, y - 0.7), (x + 0.7, y + 0.7)]), fill=(90, 120, 50, 255))
    dsave(im, 'SignatureWyrmKabayaki')


save_all('Fish_Pit_PitchWyrm', wyrm_side(), wyrm_top())
skull_trophy().save(os.path.join(T, 'Cesspit', 'PitPitchWyrmSkull.png'))
black_sashimi()
kabayaki()
print('ok')
