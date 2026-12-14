# The stratum's new life, XXXVI (14 Dec): four new creatures of the cesspit, all by night.
#   Fish_Pit_FeejeeMermaid    a feejee mermaid of the drowned menagerie: a shrivelled grinning monkey's top half, hands up
#                             by its face, sewn to a silver fish's back half with big black stitches; side on, and from above
#   Fish_Pit_SafelightShrimp  a safelight shrimp of the drowned studio: a little shrimp glowing the deep red of a darkroom
#                             safelight, long feelers, a red haze round it; side on, and from above
#   Fish_Pit_TurndownRay      a turndown ray of the drowned hotel: a broad white ray with one front corner folded back
#                             like a turned-down sheet, a foil-wrapped mint on its back, a thin tail; two ways from above
#   Fish_Pit_RailPipefish     a rail pipefish of the drowned rink: long and thin and pink, ringed, a tube snout, a little
#                             fan of a fin, its tail tip curled to hold the rail; side on, and from above
import sys, os, math, random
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



# ---- the feejee mermaid
FS, FSD, MB, MD, MF = (178, 186, 196, 255), (120, 130, 142, 255), (120, 84, 56, 255), (80, 54, 36, 255), (176, 140, 110, 255)


def stitches(d, pts, n):
    for k in range(n):
        x, y = pts[int(k * (len(pts) - 1) / max(1, n - 1))]
        d.line(sc([(x - 3, y - 4), (x + 3, y + 4)]), fill=OL, width=int(1.6 * S))


def mermaid_side():
    im = new(); d = ImageDraw.Draw(im)
    rnd = random.Random(3601)
    d.polygon(sc(spline([(46, 120), (14, 92), (24, 120), (14, 150), (46, 126)], 8)), fill=FSD)                       # the tail fin
    fishb = spline([(44, 122), (70, 104), (110, 96), (128, 100), (130, 146), (108, 148), (70, 140), (44, 124)], 12)
    d.polygon(sc(fishb), fill=FS)
    g = new(); gd = ImageDraw.Draw(g)
    for x in range(48, 132, 8):
        for y in range(94, 150, 7):
            gd.arc(sc([(x + (y % 14) * 0.3, y), (x + 8 + (y % 14) * 0.3, y + 8)]), 200, 340, fill=FSD, width=int(0.8 * S))
    im.alpha_composite(clip_to(g, fishb))
    d = ImageDraw.Draw(im)
    # the monkey: a hunched brown torso, a wrinkled head, thin arms up by its face
    torso = spline([(124, 98), (140, 76), (164, 70), (180, 82), (184, 110), (172, 140), (140, 150), (124, 146)], 12)
    d.polygon(sc(torso), fill=MB)
    mottle(im, torso, rnd, 40, [MD, (140, 100, 70, 255)], 2, 4)
    d = ImageDraw.Draw(im)
    for k in range(5): d.arc(sc([(140, 92 + k * 9), (176, 104 + k * 9)]), 20, 160, fill=MD, width=int(1 * S))          # the ribs showing
    head = blob(188, 66, 22, 20)
    d.polygon(sc(head), fill=MB)
    d.polygon(sc(blob(196, 72, 13, 11)), fill=MF)                                                                    # the face
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    stitches(od, spline([(126, 96), (124, 120), (128, 146)], 8), 6)                                                 # the seam
    od.line(sc(spline([(126, 96), (124, 120), (128, 146)], 8)), fill=(60, 40, 30, 255), width=int(0.8 * S))
    for s in (0, 1):                                                                                                 # the thin arms, hands up by the face
        arm = [(160 + s * 10, 96), (176 + s * 12, 106), (190 + s * 10, 88)]
        od.line(sc(arm), fill=OL, width=int(4.4 * S), joint='curve'); od.line(sc(arm), fill=MB, width=int(2.8 * S), joint='curve')
        hx, hy = arm[-1]
        for k in range(3): od.line(sc([(hx, hy), (hx - 2 + k * 2, hy - 5)]), fill=OL, width=int(1.2 * S))
    # the grin
    od.polygon(sc([(194, 78), (212, 76), (208, 84), (198, 84)]), fill=(40, 20, 20, 255), outline=OL)
    for k in range(5): od.rectangle(sc([(196 + k * 3, 77), (198 + k * 3, 80)]), fill=(236, 226, 190, 255))
    eye(od, 194, 64, 3.4, iris=(20, 14, 10, 255)); eye(od, 206, 64, 3.0, iris=(20, 14, 10, 255))
    od.line(sc([(186, 56), (212, 56)]), fill=MD, width=int(1 * S))                                                     # the wrinkled brow
    for k in range(6): od.line(sc([(176 + k * 5, 46), (178 + k * 5, 40)]), fill=MD, width=int(1 * S))               # wisps of hair
    return out


def mermaid_top():
    im = new(); d = ImageDraw.Draw(im)
    rnd = random.Random(3602)
    cx = 112
    d.polygon(sc(spline([(cx, 168), (cx - 26, 210), (cx, 196), (cx + 26, 210), (cx, 168)], 6)), fill=FSD)
    fishb = spline([(cx - 22, 110), (cx + 22, 110), (cx + 18, 150), (cx, 174), (cx - 18, 150), (cx - 22, 110)], 10)
    d.polygon(sc(fishb), fill=FS)
    torso = spline([(cx - 24, 112), (cx - 28, 76), (cx - 14, 56), (cx + 14, 56), (cx + 28, 76), (cx + 24, 112)], 10)
    d.polygon(sc(torso), fill=MB)
    mottle(im, torso, rnd, 30, [MD], 2, 4)
    d = ImageDraw.Draw(im)
    d.polygon(sc(blob(cx, 40, 20, 18)), fill=MB)
    d.polygon(sc(blob(cx, 30, 11, 8)), fill=MF)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    stitches(od, [(cx - 22 + k * 4.4, 112) for k in range(11)], 7)
    for s in (-1, 1):
        arm = [(cx + s * 22, 70), (cx + s * 30, 52), (cx + s * 12, 30)]
        od.line(sc(arm), fill=OL, width=int(4.4 * S), joint='curve'); od.line(sc(arm), fill=MB, width=int(2.8 * S), joint='curve')
        eye(od, cx + s * 7, 36, 3.0, iris=(20, 14, 10, 255))
    od.line(sc([(cx - 8, 26), (cx + 8, 26)]), fill=(236, 226, 190, 255), width=int(1.6 * S))
    return out


# ---- the safelight shrimp
SR, SRD, SRL = (196, 40, 30, 255), (130, 20, 16, 255), (255, 120, 90, 255)


def shrimp_side():
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(40, 140), (60, 120), (90, 104), (130, 100), (170, 108), (196, 118)], 10)
    n = len(spine)
    ws = [8 + 26 * math.sin(min(1, i / (n - 1) * 1.3) * math.pi * 0.5) for i in range(n)]
    top, bot = tube(spine, ws)
    body = poly(top, bot)
    d.polygon(sc(spline([(44, 136), (22, 128), (26, 150), (40, 158)], 6)), fill=SR)                                  # the tail fan
    d.polygon(sc(body), fill=SR)
    g = new(); gd = ImageDraw.Draw(g)
    for i in range(8, n - 10, 7):
        x, y = spine[i]; gd.line(sc([(x - 4, y - 20), (x + 2, y + 20)]), fill=SRD, width=int(1.4 * S))                  # the segments
    gd.polygon(sc(spline([(60, 118), (130, 88), (196, 108), (130, 100)], 8)), fill=SRL)
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(1 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for k in range(5):                                                                                               # the legs
        x = 100 + k * 16
        od.line(sc([(x, 116), (x - 4, 134), (x + 2, 146)]), fill=SRD, width=int(1.6 * S), joint='curve')
    for k, dy in enumerate((-30, -40)):                                                                              # the long feelers
        od.line(sc(spline([(192, 110), (214, 100 + dy * 0.3), (220, 70 + dy), (200, 40 + dy)], 8)), fill=SRL, width=int(1.0 * S))
    od.line(sc([(196, 116), (218, 118)]), fill=SR, width=int(2 * S))                                                    # the rostrum
    eye(od, 186, 104, 3.6, iris=(30, 0, 0, 255))
    glow = glow_of(out, (255, 40, 30), 10, 1.4)
    glow.alpha_composite(out)
    return glow


def shrimp_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    spine = [(cx, 40 + k * 8) for k in range(19)]
    ws = [20, 26, 30, 32, 32, 30, 28, 26, 24, 22, 20, 18, 16, 14, 13, 12, 11, 10, 9]
    top, bot = tube(spine, ws)
    body = poly(top, bot)
    d.polygon(sc(spline([(cx, 180), (cx - 22, 206), (cx, 198), (cx + 22, 206), (cx, 180)], 6)), fill=SR)
    d.polygon(sc(body), fill=SR)
    g = new(); gd = ImageDraw.Draw(g)
    for y in range(86, 180, 12): gd.line(sc([(cx - 20, y), (cx + 20, y + 2)]), fill=SRD, width=int(1.4 * S))
    gd.rectangle(sc([(cx - 4, 40), (cx + 4, 180)]), fill=SRL)
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(1 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):
        for k in range(5): od.line(sc([(cx + s * 14, 70 + k * 12), (cx + s * 30, 76 + k * 12)]), fill=SRD, width=int(1.6 * S))
        od.line(sc(spline([(cx + s * 6, 36), (cx + s * 20, 16), (cx + s * 40, 8)], 8)), fill=SRL, width=int(1 * S))
        eye(od, cx + s * 10, 42, 3.2, iris=(30, 0, 0, 255))
    glow = glow_of(out, (255, 40, 30), 10, 1.4)
    glow.alpha_composite(out)
    return glow


# ---- the turndown ray
RW, RWD, RU, FOIL = (238, 236, 230, 255), (196, 194, 188, 255), (214, 196, 196, 255), (120, 200, 150, 255)


def ray(cx, cy, ang):
    im = new(); d = ImageDraw.Draw(im)
    def R(pts): return [(cx + (x - 112) * math.cos(ang) - (y - 112) * math.sin(ang), cy + (x - 112) * math.sin(ang) + (y - 112) * math.cos(ang)) for x, y in pts]
    tail = R(spline([(112, 150), (114, 180), (110, 206), (114, 222)], 8))
    d.line(sc(tail), fill=OL, width=int(3.4 * S)); d.line(sc(tail), fill=RWD, width=int(2 * S))
    # the disc, head to the top, its front right corner folded back
    disc = R([(112, 30), (150, 70), (196, 108), (150, 132), (112, 150), (74, 132), (28, 108), (70, 64)])
    d.polygon(sc(disc), fill=RW)
    g = new(); gd = ImageDraw.Draw(g)
    gd.polygon(sc(R([(112, 40), (112, 150), (40, 108)])), fill=RWD)
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(10 * S)), disc))
    d = ImageDraw.Draw(im)
    fold = R([(150, 70), (196, 108), (150, 132)])                                                                    # the turned-down corner
    flap = R([(150, 70), (150, 132), (118, 98)])
    d.polygon(sc(flap), fill=RU, outline=OL)
    d.line(sc([fold[0], fold[2]]), fill=OL, width=int(1.0 * S))
    d.polygon(sc(R([(150, 70), (196, 108), (150, 132)])), fill=(0, 0, 0, 0))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    # the mint on its pillow
    mint = R([(92, 96), (110, 90), (114, 104), (96, 110)])
    od.polygon(sc(mint), fill=FOIL, outline=OL)
    for t in (R([(92, 96), (86, 92)]), R([(114, 104), (120, 108)])): od.line(sc(t), fill=FOIL, width=int(2 * S))
    od.line(sc(R([(98, 96), (108, 104)])), fill=(230, 255, 240, 255), width=int(0.8 * S))
    for s in (-1, 1): eye(od, *R([(112 + s * 12, 56)])[0], r=3.0, iris=(30, 30, 40, 255))
    return out


def turndown_side(): return ray(112, 112, math.pi / 2)
def turndown_top(): return ray(112, 112, 0.0)


# ---- the rail pipefish
PP, PPD, PPL = (232, 140, 170, 255), (176, 90, 120, 255), (255, 200, 216, 255)


def pipe_side():
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(26, 150), (24, 132), (38, 128), (60, 122), (110, 114), (160, 110), (190, 108)], 12)
    n = len(spine)
    ws = [3 + 9 * min(1, i / (n * 0.6)) for i in range(n)]
    top, bot = tube(spine, ws)
    body = poly(top, bot)
    d.polygon(sc(body), fill=PP)
    g = new(); gd = ImageDraw.Draw(g)
    for i in range(10, n, 4):
        x, y = spine[i]; gd.line(sc([(x, y - 8), (x, y + 8)]), fill=PPD, width=int(1.2 * S))
    gd.line(sc([(x0, y0 - 2) for x0, y0 in spine[10:]]), fill=PPL, width=int(1.6 * S))
    im.alpha_composite(clip_to(g, body))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(186, 104), (222, 106), (222, 110), (186, 113)]), fill=PP)                                           # the tube snout
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.polygon(sc(spline([(120, 108), (130, 96), (144, 96), (148, 106)], 6)), fill=PPL, outline=OL)                     # the little fan of a fin
    eye(od, 180, 106, 3.0, iris=(40, 20, 30, 255))
    return out


def pipe_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    spine = spline([(cx, 22), (cx, 60), (cx + 2, 120), (cx - 2, 170), (cx + 8, 200), (cx + 18, 196), (cx + 14, 186)], 12)
    n = len(spine)
    ws = [3 if i < 3 else 10 - 7 * max(0, (i - n * 0.4) / (n * 0.6)) for i in range(n)]
    top, bot = tube(spine, ws)
    body = poly(top, bot)
    d.polygon(sc(body), fill=PP)
    g = new(); gd = ImageDraw.Draw(g)
    for i in range(4, n, 4):
        x, y = spine[i]; gd.line(sc([(x - 8, y), (x + 8, y)]), fill=PPD, width=int(1.2 * S))
    im.alpha_composite(clip_to(g, body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 5, 34, 2.4, iris=(40, 20, 30, 255))
    return out


save_all('Fish_Pit_FeejeeMermaid', mermaid_side(), mermaid_top())
save_all('Fish_Pit_SafelightShrimp', shrimp_side(), shrimp_top())
save_all('Fish_Pit_TurndownRay', turndown_side(), turndown_top())
save_all('Fish_Pit_RailPipefish', pipe_side(), pipe_top())
print('ok')
