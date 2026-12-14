# The Stormwing (PitStormwing.cs), the drowned sky's leviathan: the storm ray of the cloudbanks.
#   Fish_Pit_Stormwing   a ray as wide as a cloudbank, the wings swept back to points like an eagle ray's; slate grey
#                        above, mottled darker like a storm seen from above, the white of a thunderhead heaped along the
#                        leading edges of its wings; forks of lightning in its belly showing through the skin of its
#                        back; small pale eyes either side of a blunt head; a long whip tail ending in a ridged barb with
#                        a blue spark at its point. From above, head up (north); the same turned head to the right (east)
#   Cesspit/PitStormwingBarb.png   its trophy: the barb on a stand, grey horn ridged like a lightning rod, a vein of copper
#                        up its length and a little blue light at the point, on a low plinth of black oak
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_stormwing.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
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


SLATE = (92, 102, 124); DEEP = (58, 64, 84); CLOUD = (246, 248, 252); CLOUDSH = (170, 182, 206); BOLT = (190, 215, 255)


def outline_pts(cx, top, span, length):
    # the right half, nose to tail root, then mirrored
    half = [(0, top), (8, top + 1), (13, top + 6), (15, top + 14), (22, top + 20), (34, top + 28), (58, top + 46), (span * 0.5 - 6, top + 66), (span * 0.5, top + 74),
            (span * 0.5 - 10, top + 78), (span * 0.5 - 34, top + 80), (60, top + 86), (34, top + 98), (14, top + length - 6), (6, top + length)]
    sp = spline(half, 8)
    right = [(cx + x, y) for x, y in sp]
    left = [(cx - x, y) for x, y in sp[::-1]]
    return right + left, sp


def ray(seed):
    random.seed(seed)
    rnd = random.Random(seed)
    im = new()
    cx, top, span, length = 112, 30, 206, 120
    body, half = outline_pts(cx, top, span, length)
    # the tail first, under everything: a long whip with a slight S, and the barb at its end
    tail = spline([(cx, top + length - 8), (cx + 3, top + length + 18), (cx - 4, top + length + 40), (cx + 2, top + length + 58)], 10)
    d = ImageDraw.Draw(im)
    tt, tb = tubei(tail, [5.5, 3.2, 2.2, 1.8])
    d.polygon(sc(poly(tt, tb)), fill=DEEP + (255,))
    bx, by = tail[-1]
    barb = [(bx, by + 13), (bx - 3.2, by + 2), (bx - 2, by - 2), (bx + 2, by - 2), (bx + 3.2, by + 2)]
    d.polygon(sc(barb), fill=(150, 156, 170, 255))
    for k in range(3):
        y = by + 1 + k * 3
        d.line(sc([(bx - 2.6 + k * 0.5, y), (bx + 2.6 - k * 0.5, y)]), fill=(70, 74, 88, 255), width=int(0.7 * S))
    d.line(sc([(bx, by - 1), (bx, by + 11)]), fill=(196, 120, 70, 255), width=int(0.8 * S))      # the copper vein
    # the body
    b = new(); bd = ImageDraw.Draw(b)
    bd.polygon(sc(body), fill=SLATE + (255,))
    mk = Image.new('L', (W * S, W * S), 0); ImageDraw.Draw(mk).ellipse(sc([(cx - 60, top + 22), (cx + 60, top + 76)]), fill=255)
    shade(b, mk, (142, 154, 180, 150), 10)
    mottle(b, body, rnd, 40, [DEEP + (150,), (70, 78, 100, 140), (120, 130, 154, 110)], 5, 13, blur=2.4)
    # the lightning in its belly, showing through: forks out from the middle into the wings
    lt = new(); ld = ImageDraw.Draw(lt)
    for side in (-1, 1):
        for k in range(3):
            a = math.radians(-20 + k * 28) if side > 0 else math.radians(200 - k * 28)
            x, y = cx + side * 6, top + 56
            pts = [(x, y)]
            L = rnd.uniform(60, 90) * (1.0 if k == 1 else 0.75)
            for j in range(7):
                a += rnd.uniform(-0.5, 0.5)
                x += math.cos(a) * L / 7; y += math.sin(a) * L / 7 * 0.7
                pts.append((x, y))
                if rnd.random() < 0.35:
                    fa = a + rnd.choice((-1, 1)) * rnd.uniform(0.6, 1.0)
                    ld.line(sc([(x, y), (x + math.cos(fa) * 9, y + math.sin(fa) * 7)]), fill=BOLT + (220,), width=int(0.9 * S))
            ld.line(sc(pts), fill=BOLT + (255,), width=int(1.4 * S))
            ld.line(sc(pts), fill=(250, 252, 255, 255), width=int(0.6 * S))
    glow = glow_of(lt, BOLT, 3.2, 1.6)
    b.alpha_composite(clip_to(glow, body)); b.alpha_composite(clip_to(lt, body))
    # the thunderhead's white heaped along the leading edges
    cl = new(); cd = ImageDraw.Draw(cl)
    for side in (-1, 1):
        n = len(half)
        for i in range(2, n):
            x, y = half[i]
            if y > top + 76: break
            t = i / float(n)
            r = 10.5 - 6.5 * t + rnd.uniform(-1.2, 1.2)
            px, py = cx + side * (x + 1.0), y + 1.0
            cd.ellipse(sc([(px - r, py - r * 0.85 + 1.4), (px + r, py + r * 0.85 + 1.4)]), fill=CLOUDSH + (255,))
            cd.ellipse(sc([(px - r, py - r * 0.85), (px + r, py + r * 0.85)]), fill=CLOUD + (255,))
            cd.ellipse(sc([(px - r * 0.55, py - r * 0.7), (px + r * 0.1, py - r * 0.1)]), fill=(255, 255, 255, 255))
    # rain trailing off the back edge of the wings, in wisps
    rn = new(); rd = ImageDraw.Draw(rn)
    for side in (-1, 1):
        for k in range(9):
            u = rnd.uniform(0.25, 0.92)
            i0 = int(len(half) * 0.62 + u * len(half) * 0.3)
            if i0 >= len(half): continue
            x, y = half[i0]
            x0, y0 = cx + side * x, y - 1
            Lr = rnd.uniform(8, 16)
            rd.line(sc([(x0, y0), (x0 + side * 1.5, y0 + Lr)]), fill=(150, 164, 190, 150), width=int(rnd.uniform(0.8, 1.4) * S))
    im.alpha_composite(b)
    im.alpha_composite(cl)
    # the eyes, small and pale either side of the blunt head
    d = ImageDraw.Draw(im)
    for side in (-1, 1):
        ex, ey = cx + side * 13, top + 18
        d.ellipse(sc([(ex - 3.2, ey - 2.4), (ex + 3.2, ey + 2.4)]), fill=(214, 226, 240, 255), outline=OL, width=int(0.7 * S))
        d.ellipse(sc([(ex - 1.1, ey - 1.9), (ex + 1.1, ey + 1.9)]), fill=(20, 24, 34, 255))
    # the spark at the barb's point
    sp = new(); sd = ImageDraw.Draw(sp)
    sd.ellipse(sc([(bx - 4, by + 10), (bx + 4, by + 18)]), fill=BOLT + (255,))
    im.alpha_composite(glow_of(sp, BOLT, 2.5, 1.4))
    ImageDraw.Draw(im).ellipse(sc([(bx - 1.4, by + 12.6), (bx + 1.4, by + 15.4)]), fill=(255, 255, 255, 255))
    out = outlined(im, 1.6)
    wisps = new(); wisps.alpha_composite(rn.filter(ImageFilter.GaussianBlur(0.5 * S))); wisps.alpha_composite(out)
    return wisps


def barb_trophy():
    R = 128
    im = Image.new('RGBA', (R * S, R * S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rounded_rectangle(sc([(30, 100), (98, 114)]), radius=3 * S, fill=(40, 30, 26, 255), outline=OL, width=int(1.2 * S))      # the black oak plinth
    d.line(sc([(34, 103), (94, 103)]), fill=(70, 56, 46, 255), width=int(1.2 * S))
    d.rectangle(sc([(60, 90), (68, 101)]), fill=(70, 56, 46, 255), outline=OL, width=int(0.9 * S))                                # the socket
    spike = [(64, 8), (70, 30), (73, 60), (72, 90), (56, 90), (55, 60), (58, 30)]
    g = Image.new('RGBA', im.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(g)
    gd.polygon(sc(spline(spike + [spike[0]], 6)), fill=(150, 156, 172, 255))
    m = g.split()[3]
    sh = Image.new('RGBA', im.size, (90, 96, 112, 0)); shd = ImageDraw.Draw(sh)
    shd.polygon(sc([(64, 8), (73, 60), (72, 90), (66, 90), (66, 40)]), fill=(90, 96, 112, 160))
    g.alpha_composite(Image.composite(sh, Image.new('RGBA', im.size, (0, 0, 0, 0)), m))
    gd = ImageDraw.Draw(g)
    for k in range(9):                                                                                                         # the ridges, like a lightning rod's
        y = 22 + k * 7.5
        w = 4 + k * 0.9
        gd.line(sc([(64 - w, y), (64 + w, y + 1.5)]), fill=(96, 100, 116, 255), width=int(1.1 * S))
        gd.line(sc([(64 - w, y - 1.2), (64 + w, y + 0.3)]), fill=(206, 212, 226, 255), width=int(0.6 * S))
    gd.line(sc(spline([(63, 14), (62, 40), (64, 64), (62, 88)], 6)), fill=(206, 122, 64, 255), width=int(1.4 * S))           # the copper vein
    for side in (-1, 1):                                                                                                        # the barbs near the point, swept back
        gd.polygon(sc([(64 + side * 4, 26), (64 + side * 13, 40), (64 + side * 5, 34)]), fill=(150, 156, 172, 255), outline=OL)
        gd.polygon(sc([(64 + side * 6, 44), (64 + side * 14, 56), (64 + side * 7, 51)]), fill=(150, 156, 172, 255), outline=OL)
    im.alpha_composite(g)
    ImageDraw.Draw(im).line(sc(spline(spike + [spike[0]], 6)), fill=OL, width=int(1.1 * S))
    sp = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sp).ellipse(sc([(60, 3), (68, 11)]), fill=BOLT + (255,))
    im.alpha_composite(glow_of(sp, BOLT, 3, 1.6))
    ImageDraw.Draw(im).ellipse(sc([(62.5, 5.5), (65.5, 8.5)]), fill=(255, 255, 255, 255))
    return im.resize((R, R), Image.LANCZOS)


north = ray(1301)
east = north.rotate(-90, resample=Image.BICUBIC)
save_all('Fish_Pit_Stormwing', east, north)
barb_trophy().save(os.path.join(T, 'Cesspit', 'PitStormwingBarb.png'))
import numpy as np
for nm in ('east', 'north'):
    a = np.array(Image.open(os.path.join(T, 'FishAnimal', 'Fish_Pit_Stormwing_' + nm + '.png')))[:, :, 3] > 40
    ys, xs = np.where(a)
    print(nm, round((xs.max() - xs.min() + 1) / 224.0, 3), round((ys.max() - ys.min() + 1) / 224.0, 3))
