# Redraws (14 Dec): two more of the plainest drawings in the cesspit, done again.
#   Fish_Pit_DeadLetterShark  the dead-letter shark of the sea's post office, an electric ray: a round grey-blue disc
#                             with the two pale kidneys of its electric organs either side of the head, honeycombed; a
#                             short thick tail with two little dorsals and a round paddle of a fin; and across its back,
#                             like a postmark, the dark wavy cancellation lines and a red spot like a wax seal; from
#                             above, both ways
#   Fish_Pit_SeaElephant      the sea elephant of the drowned menagerie: a vast old bull elephant seal, grey-brown and
#                             blubbery, the drooping trunk of a nose, a chest shield pink with old scars, folds of
#                             wrinkles, a fore flipper and the hind flippers trailing; side on, and from above
#   python art_redraw_deadletter_seaelephant.py "<mod>/Textures/OpenSeas"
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


# ---- the dead-letter shark (an electric ray), seen from above; head to the right in the east view
DB, DBD, DBL, DK, DW = (110, 128, 148, 255), (72, 86, 104, 255), (150, 168, 186, 255), (178, 196, 206, 255), (196, 40, 36, 255)


def ray(head_right):
    im = new(); d = ImageDraw.Draw(im)
    rnd = random.Random(5201)
    # drawn head up (north), turned for east at the end
    cx, cy = 112, 92
    d.polygon(sc(spline([(cx - 7, 150), (cx - 9, 186), (cx, 194), (cx + 9, 186), (cx + 7, 150)], 6)), fill=DBD)            # the thick tail
    d.polygon(sc(spline([(cx - 14, 198), (cx - 12, 186), (cx, 182), (cx + 12, 186), (cx + 14, 198), (cx, 214), (cx - 14, 198)], 6)), fill=DB)   # the round paddle
    for s_ in (-1, 1): d.polygon(sc(spline([(cx + s_ * 10, 136), (cx + s_ * 28, 146), (cx + s_ * 24, 160), (cx + s_ * 8, 154)], 6)), fill=DBD)   # the pelvic lobes
    disc = spline([(cx, 34), (cx + 40, 42), (cx + 62, 80), (cx + 56, 124), (cx + 26, 148), (cx, 152), (cx - 26, 148), (cx - 56, 124), (cx - 62, 80), (cx - 40, 42), (cx, 34)], 10)
    d.polygon(sc(disc), fill=DB)
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(cx - 40, 56), (cx + 40, 132)]), fill=DBL)
    gd.polygon(sc(disc), outline=DBD, width=int(10 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(7 * S)), disc))
    k = new(); kd = ImageDraw.Draw(k)                                                                                       # the electric organs
    for s_ in (-1, 1):
        ox = cx + s_ * 30
        kid = spline([(ox, 52), (ox + s_ * 14, 64), (ox + s_ * 16, 92), (ox + s_ * 8, 112), (ox - s_ * 2, 104), (ox - s_ * 4, 80), (ox, 52)], 6)
        kd.polygon(sc(kid), fill=DK)
        for yy in range(58, 110, 5):
            for xx in range(-4, 18, 5):
                px, py = ox + s_ * (xx + (yy // 5 % 2) * 2.5), yy
                kd.ellipse(sc([(px - 1.4, py - 1.4), (px + 1.4, py + 1.4)]), outline=DBL[:3] + (220,), width=max(1, int(0.6 * S)))
    im.alpha_composite(clip_to(k, disc))
    pm = new(); pd = ImageDraw.Draw(pm)                                                                                     # the postmark across the back
    for j in range(5):
        y0 = 70 + j * 9
        pd.line(sc([(cx - 34 + t * 4, y0 + math.sin(t * 0.9) * 2.6) for t in range(0, 18)]), fill=(44, 52, 66, 190), width=int(1.4 * S))
    pd.ellipse(sc([(cx + 16, 64), (cx + 40, 88)]), outline=(44, 52, 66, 200), width=int(1.4 * S))
    pd.ellipse(sc([(cx + 20, 68), (cx + 36, 84)]), outline=(44, 52, 66, 140), width=int(0.8 * S))
    im.alpha_composite(clip_to(pm, disc))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s_ in (-1, 1):                                                                                                      # the two little dorsals on the tail
        pass
    od.polygon(sc([(cx - 3, 160), (cx, 152), (cx + 3, 160), (cx, 168)]), fill=DBD, outline=OL)
    od.polygon(sc([(cx - 3, 172), (cx, 165), (cx + 3, 172), (cx, 179)]), fill=DBD, outline=OL)
    od.ellipse(sc([(cx - 8, 112), (cx + 8, 128)]), fill=DW, outline=OL)                                                    # the wax seal
    od.ellipse(sc([(cx - 4, 116), (cx + 4, 124)]), outline=(130, 20, 20, 255), width=int(0.9 * S))
    for s_ in (-1, 1):
        eye(od, cx + s_ * 9, 50, 3.0, iris=(20, 20, 24, 255))
        od.ellipse(sc([(cx + s_ * 10 - 2, 56), (cx + s_ * 10 + 2, 60)]), fill=(40, 44, 54, 255))                                # the spiracles
    if head_right: out = out.rotate(-90, resample=Image.BICUBIC)
    return out


# ---- the sea elephant
SE, SED, SEL, SP = (126, 108, 92, 255), (84, 70, 60, 255), (162, 146, 128, 255), (206, 150, 140, 255)


def seal_side():
    im = new(); d = ImageDraw.Draw(im)
    body = spline([(20, 132), (40, 118), (80, 96), (130, 82), (166, 80), (188, 90), (196, 110), (190, 134), (170, 150), (120, 158), (70, 156), (36, 148), (20, 134)], 12)
    d.polygon(sc(spline([(26, 132), (6, 116), (2, 126), (10, 140), (2, 152), (8, 158), (28, 142)], 6)), fill=SED)        # the hind flippers
    d.polygon(sc(body), fill=SE)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc(spline([(30, 128), (90, 98), (170, 86)], 10)), fill=SEL, width=int(12 * S))
    gd.line(sc(spline([(40, 152), (110, 160), (180, 146)], 10)), fill=SED, width=int(14 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(7 * S)), body))
    sh = new(); sd = ImageDraw.Draw(sh)                                                                                   # the chest shield and its scars
    sd.ellipse(sc([(146, 98), (198, 156)]), fill=SP[:3] + (95,))
    rnd = random.Random(5211)
    for k in range(9):
        x, y = rnd.uniform(152, 190), rnd.uniform(104, 148)
        a = rnd.uniform(-0.8, 0.8)
        sd.line(sc([(x - math.cos(a) * 6, y - math.sin(a) * 6), (x + math.cos(a) * 6, y + math.sin(a) * 6)]), fill=(236, 196, 186, 255), width=int(1.4 * S))
    for k in range(6):                                                                                                    # the folds
        x = 120 + k * 9
        sd.arc(sc([(x - 8, 90), (x + 8, 160)]), 250, 290, fill=SED[:3] + (200,), width=int(1.2 * S))
    im.alpha_composite(clip_to(sh, body))
    d = ImageDraw.Draw(im)
    head = spline([(166, 84), (188, 80), (204, 92), (208, 112), (202, 126), (186, 130)], 8)
    d.polygon(sc(head), fill=lerpc(SE, SEL, 0.2))
    nose = spline([(194, 86), (208, 82), (217, 92), (220, 112), (218, 132), (211, 146), (202, 144), (206, 128), (202, 112), (194, 104)], 8)        # the trunk of a nose, drooping over the mouth
    d.polygon(sc(nose), fill=lerpc(SE, SED, 0.2))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for k in range(5): od.arc(sc([(202, 90 + k * 9), (220, 102 + k * 9)]), 150, 230, fill=SED, width=int(1.0 * S))
    od.ellipse(sc([(207, 138), (213, 144)]), fill=(40, 30, 28, 255))                                                   # the nostril at the end        # the wrinkles on the nose
    od.polygon(sc(spline([(120, 146), (138, 168), (128, 178), (108, 160)], 6)), fill=SED, outline=OL)                    # the fore flipper
    for k in range(4): od.line(sc([(126 + k * 3, 172 - k * 2), (130 + k * 3, 178 - k * 2)]), fill=OL, width=int(0.8 * S))   # its claws
    od.ellipse(sc([(184, 96), (195, 107)]), fill=(24, 18, 16, 255), outline=OL)                                           # the big dark eye
    od.ellipse(sc([(186, 98), (189, 101)]), fill=(255, 255, 255, 230))
    od.line(sc([(190, 132), (200, 136)]), fill=OL, width=int(1.2 * S))                                                    # the mouth under the nose
    for k in range(5): od.point(((188 + k * 3) * S, (120 + (k % 2) * 2) * S), fill=OL)                                     # whisker spots
    return out


def seal_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    for s_ in (-1, 1):
        d.polygon(sc(spline([(cx + s_ * 10, 186), (cx + s_ * 30, 212), (cx + s_ * 18, 218), (cx + s_ * 2, 196)], 6)), fill=SED)    # the hind flippers
        d.polygon(sc(spline([(cx + s_ * 30, 76), (cx + s_ * 56, 96), (cx + s_ * 52, 106), (cx + s_ * 28, 96)], 6)), fill=SED)       # the fore flippers
    body = spline([(cx, 20), (cx + 22, 34), (cx + 34, 70), (cx + 38, 110), (cx + 28, 160), (cx + 12, 192), (cx, 198), (cx - 12, 192), (cx - 28, 160), (cx - 38, 110), (cx - 34, 70), (cx - 22, 34), (cx, 20)], 10)
    d.polygon(sc(body), fill=SE)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc([(cx, 30), (cx, 190)]), fill=SEL, width=int(14 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(7 * S)), body))
    f = new(); fd = ImageDraw.Draw(f)
    for k in range(6):
        y = 60 + k * 9
        fd.arc(sc([(cx - 34, y - 6), (cx + 34, y + 6)]), 20, 160, fill=SED[:3] + (180,), width=int(1.2 * S))
    im.alpha_composite(clip_to(f, body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.polygon(sc(spline([(cx - 9, 22), (cx, 8), (cx + 9, 22), (cx + 6, 32), (cx - 6, 32)], 6)), fill=lerpc(SE, SED, 0.2), outline=OL)   # the nose
    for s_ in (-1, 1): eye(od, cx + s_ * 13, 34, 3.6, iris=(24, 18, 16, 255))
    return out


save_all('Fish_Pit_DeadLetterShark', ray(True), ray(False))
# redrawn in art_redraw591.py: save_all('Fish_Pit_SeaElephant', seal_side(), seal_top())
print('ok')
