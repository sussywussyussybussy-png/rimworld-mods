# The Fleeceworm (PitFleeceworm.cs), the sulphur springs' leviathan: a Pompeii worm the length of a whale, in pale
# pinkish rings, its back grown over with a thick white fleece flecked with sulphur, and a crown of blood-red feathered
# gill plumes at its head. Its crown as a trophy (dried stiff as coral on a block of travertine), and its two dishes:
# plume sashimi on shaved ice, and spring-boiled rings in their broth.
#   python art_fleeceworm.py <OpenSeas Textures>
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



# ---- the Vesper
MAN, MANL, MAND = (74, 20, 30, 255), (132, 44, 56, 255), (34, 10, 16, 255)
WEB, WEBL = (42, 12, 20, 255), (96, 30, 42, 255)
SPN, TIPB, LITE = (236, 226, 220, 255), (14, 10, 12, 255), (110, 170, 255)


GL, GLL, GLD = (222, 234, 242, 225), (248, 252, 255, 240), (168, 190, 206, 230)
BONE = (128, 156, 184, 220)
FINC = (228, 238, 246, 195)
DARKFIN = (84, 92, 104, 235)


BODY, BODYL, BODYD = (214, 178, 166, 255), (238, 214, 202, 255), (158, 118, 110, 255)
FLEECE, FLEECED = (246, 244, 236, 255), (200, 196, 182, 255)
RED, REDL, REDD = (196, 36, 40, 255), (236, 90, 80, 255), (120, 16, 24, 255)
YEL = (236, 210, 70, 255)


def plume(d, base, ang, length, rnd, w=2.2):
    # one feathered gill plume: a curved rachis with barbs down both sides
    pts = []
    bend = rnd.uniform(-0.5, 0.5)
    for k in range(13):
        t = k / 12
        a = ang + bend * t * t
        pts.append((base[0] + math.cos(a) * length * t + math.cos(a + math.pi / 2) * bend * 6 * t * t,
                    base[1] + math.sin(a) * length * t + math.sin(a + math.pi / 2) * bend * 6 * t * t))
    for k in range(1, 12):
        x, y = pts[k]; x0, y0 = pts[k - 1]
        a = math.atan2(y - y0, x - x0)
        bl = (1 - k / 13) * 5.5 + 1.5
        for s in (-1, 1):
            d.line(sc([(x, y), (x + math.cos(a + s * 1.0) * bl, y + math.sin(a + s * 1.0) * bl)]), fill=REDL if s > 0 else RED, width=max(1, int(0.9 * S)))
    d.line(sc(pts), fill=REDD, width=int(w * S))


def fleece(im, top_edge, rnd, cover, thick=7, n=260, ys=None):
    # the white fleece: soft lumps along the back, spilling over the edge, a few sulphur flecks in it
    fl = new(); fd = ImageDraw.Draw(fl)
    base = [(x, y - thick * 0.5) for x, y in top_edge] + [(x, y + thick) for x, y in top_edge[::-1]]
    fd.polygon(sc(base), fill=FLEECED)
    for k in range(n):
        x, y = top_edge[rnd.randrange(len(top_edge))]
        y += rnd.uniform(-thick * 0.6, thick)
        r = rnd.uniform(2.2, 4.6)
        c = FLEECE if rnd.random() < 0.7 else FLEECED
        fd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=c)
    fl = fl.filter(ImageFilter.GaussianBlur(0.7 * S))
    im.alpha_composite(outlined(fl, 0.6))
    d = ImageDraw.Draw(im)
    for k in range(24):
        x, y = top_edge[rnd.randrange(len(top_edge))]
        y += rnd.uniform(-2, 5)
        d.ellipse(sc([(x - 0.9, y - 0.9), (x + 0.9, y + 0.9)]), fill=YEL)


def worm_side():
    im = new(); rnd = random.Random(5461)
    spine = spline([(196, 96), (170, 104), (140, 112), (110, 108), (80, 96), (52, 92), (28, 102), (10, 116)], 8)
    top, bot = tubei(spine, [34, 36, 36, 34, 30, 24, 16, 8])
    if sum(y for x, y in top) > sum(y for x, y in bot): top, bot = bot, top      # top is the upper edge, the back
    body = poly(top, bot)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=BODY)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc(bot), fill=BODYL, width=int(10 * S)); gd.line(sc(top), fill=BODYD, width=int(8 * S))
    for k in range(4, len(spine) - 2, 3):                        # the rings
        gd.line(sc([top[k], bot[k]]), fill=BODYD, width=int(1.2 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(1.6 * S)), body))
    # the little parapodia along the belly
    for k in range(3, len(bot) - 3, 3):
        x, y = bot[k]
        d.line(sc([(x, y), (x - 1, y + 4)]), fill=BODYD, width=int(1.2 * S))
    im = outlined(im, 1.0)
    fleece(im, top[2:-6], rnd, body, thick=6, n=330)
    # the crown of plumes, fanned forward and up from the head
    cr = new(); cd = ImageDraw.Draw(cr)
    head = spine[0]
    for k in range(16):
        a = math.radians(-120 + k * 10) + rnd.uniform(-0.05, 0.05)
        plume(cd, (head[0] + 4, head[1] - 4), a, rnd.uniform(22, 34), rnd)
    im.alpha_composite(outlined(cr, 0.5))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(head[0] - 6, head[1] - 10), (head[0] + 10, head[1] + 10)]), fill=BODYD, outline=OL)   # the head under the crown
    for s in (-1, 1): d.line(sc([(head[0] + 8, head[1] + 4), (head[0] + 18, head[1] + 8 + s * 3)]), fill=BODYD, width=int(1.4 * S))   # palps
    return im


def worm_top():
    im = new(); rnd = random.Random(5462)
    spine = spline([(112, 40), (118, 70), (108, 110), (102, 150), (112, 186), (116, 214)], 8)
    top, bot = tubei(spine, [40, 42, 40, 34, 24, 12])
    body = poly(top, bot)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=BODY)
    im = outlined(im, 1.0)
    # fleece over the whole back, edges spilling over
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc(poly(*tubei(spine, [44, 46, 44, 38, 26, 12]))), fill=FLEECED)
    for k in range(700):
        t = rnd.random()
        i = int(t * (len(spine) - 1)); x0, y0 = spine[i]
        a, b = top[i], bot[i]
        u = rnd.uniform(-0.15, 1.15)
        x = a[0] + (b[0] - a[0]) * u; y = a[1] + (b[1] - a[1]) * u + rnd.uniform(-2, 2)
        r = rnd.uniform(2.2, 4.4)
        if i > len(spine) - 6: r *= 0.7
        fd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=FLEECE if rnd.random() < 0.7 else FLEECED)
    fl = fl.filter(ImageFilter.GaussianBlur(0.7 * S))
    im.alpha_composite(outlined(fl, 0.6))
    d = ImageDraw.Draw(im)
    for k in range(4, len(spine) - 6, 4):                        # the rings, showing as dips in the fleece
        d.line(sc([top[k], bot[k]]), fill=(176, 170, 156, 200), width=int(1.4 * S))
    for k in range(40):
        i = rnd.randrange(len(spine) - 4); x, y = spine[i]
        x += rnd.uniform(-14, 14)
        d.ellipse(sc([(x - 0.9, y - 0.9), (x + 0.9, y + 0.9)]), fill=YEL)
    cr = new(); cd = ImageDraw.Draw(cr)
    hx, hy = spine[0]
    for k in range(22):
        a = math.radians(-90 + (k - 10.5) * 13) + rnd.uniform(-0.05, 0.05)
        plume(cd, (hx, hy), a, rnd.uniform(24, 34), rnd)
    im.alpha_composite(outlined(cr, 0.5))
    ImageDraw.Draw(im).ellipse(sc([(hx - 9, hy - 6), (hx + 9, hy + 8)]), fill=BODYD, outline=OL)
    return im


def crown_trophy():
    R = 128; rnd = random.Random(5463)
    im = Image.new('RGBA', (R * S, R * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse(sc([(22, 100), (106, 120)]), fill=(0, 0, 0, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2.5 * S)))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(34, 114), (30, 96), (40, 88), (88, 88), (98, 96), (94, 114)]), fill=(226, 214, 182, 255), outline=OL)   # the travertine block
    for y in (94, 100, 106): d.line(sc([(32, y), (96, y + 1)]), fill=(196, 182, 148, 255), width=int(0.8 * S))
    d.polygon(sc([(40, 88), (88, 88), (98, 96), (30, 96)]), fill=(240, 232, 208, 255), outline=OL)
    cr = Image.new('RGBA', im.size, (0, 0, 0, 0)); cd = ImageDraw.Draw(cr)
    for k in range(17):
        a = math.radians(-90 + (k - 8) * 9.5) + rnd.uniform(-0.04, 0.04)
        plume(cd, (64, 90), a, rnd.uniform(46, 66), rnd, w=2.6)
    im.alpha_composite(outlined(cr, 0.5))
    ImageDraw.Draw(im).ellipse(sc([(56, 84), (72, 94)]), fill=REDD, outline=OL)
    return im.resize((R, R), Image.LANCZOS)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def plume_sashimi():
    rnd = random.Random(5464)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(10, 30), (120, 120)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(8, 24), (120, 112)]), fill=(34, 34, 40, 255), outline=OL, width=int(1.3 * S))           # a black plate
    d.ellipse(sc([(16, 32), (112, 104)]), fill=(46, 46, 54, 255))
    ice = dnew(); idr = ImageDraw.Draw(ice)                                                              # a bed of shaved ice
    for k in range(260):
        x, y = 64 + rnd.uniform(-36, 36), 68 + rnd.uniform(-24, 24)
        if ((x - 64) / 38) ** 2 + ((y - 68) / 26) ** 2 > 1: continue
        r = rnd.uniform(1.4, 3.2)
        idr.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(236, 244, 250, 230))
    im.alpha_composite(ice.filter(ImageFilter.GaussianBlur(0.5 * S)))
    pl = dnew(); pd = ImageDraw.Draw(pl)
    for k in range(7):                                                                                   # the plumes, laid in a fan
        a = math.radians(-160 + k * 22)
        plume(pd, (64 + math.cos(a) * 6, 80 + math.sin(a) * 4), a, rnd.uniform(26, 32), rnd, w=2.4)
    im.alpha_composite(outlined(pl, 0.5))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(84, 84), (98, 80), (100, 90), (88, 94)]), fill=(150, 210, 90, 255), outline=OL)        # a wedge of lime
    d.polygon(sc([(86, 85), (97, 82), (98, 89), (89, 92)]), fill=(214, 240, 160, 255))
    dsave(im, 'SignatureFleeceworm')


def spring_boiled():
    rnd = random.Random(5465)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(12, 34), (120, 118)]), fill=(20, 16, 14, 100)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2.5 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(10, 30), (118, 114)]), fill=(70, 96, 120, 255), outline=OL, width=int(1.4 * S))        # a glazed bowl
    d.ellipse(sc([(16, 34), (112, 104)]), fill=(214, 196, 130, 255))                                     # the broth, yellowish
    for k in range(5):                                                                                   # thick pale rings of it
        x, y = 40 + (k % 3) * 22 + rnd.uniform(-3, 3), 56 + (k // 3) * 22 + rnd.uniform(-3, 3)
        d.ellipse(sc([(x - 13, y - 9), (x + 13, y + 9)]), fill=(242, 222, 210, 255), outline=OL)
        d.ellipse(sc([(x - 6, y - 4), (x + 6, y + 4)]), fill=(226, 196, 182, 255))
        d.arc(sc([(x - 13, y - 9), (x + 13, y + 9)]), 200, 340, fill=(200, 150, 140, 255), width=int(1.6 * S))
    for k in range(26):                                                                                  # spring onions
        x, y = rnd.uniform(26, 102), rnd.uniform(44, 96)
        d.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=(110, 170, 70, 255), outline=(60, 100, 40, 255))
    st = dnew(); sd = ImageDraw.Draw(st)
    for k in range(3): sd.ellipse(sc([(40 + k * 16, 20 - k * 3), (64 + k * 16, 48 - k * 3)]), fill=(255, 250, 220, 80))
    im.alpha_composite(st.filter(ImageFilter.GaussianBlur(5 * S)))                                        # the steam, a little yellow
    dsave(im, 'SignatureFleecewormBoiled')


save_all('Fish_Pit_Fleeceworm', worm_side(), worm_top())
crown_trophy().save(os.path.join(T, 'Cesspit', 'PitFleecewormCrown.png'))
plume_sashimi()
spring_boiled()
print('ok')
