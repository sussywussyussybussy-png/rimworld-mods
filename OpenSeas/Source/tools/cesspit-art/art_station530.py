# Round 530 of the perfect cesspit: the drowned station's platform ends and the rough ground round the town
# (PitPlacesA.cs, the end of StationLayout).
#   WaterCrane A/B/C    an iron water column at a platform's end: a round bolted base plate, a fluted green post, a
#                       swinging arm on top with a ball counterweight, a leather hose hanging from the arm's end
#                       with a little water running out of it into a dark wet patch
#   RoofGlass A/B/C     panes of the train shed's roof glass, gone green, fallen and broken in long slivers, a bent
#                       glazing bar among them, putty on the edges
#   SleeperStack A/B/C  old sleepers stacked crossways, black with creosote, chair bolts in some, a shovel leaning
#   128x128 each, drawn at 4x and brought down.
#   python art_station530.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops
ROOT = sys.argv[1]
S = 4
W = 128 * S
OL = (24, 22, 20, 255)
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





def blurred_on(im, fn, r, bg):
    lay = Image.new('RGBA', (W, W), bg + (0,)); fn(ImageDraw.Draw(lay)); im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(r * S)))



def drop_shadow(im, lay, a=80, dx=1, dy=1.5, blur=1.2):
    alpha = lay.split()[3].filter(ImageFilter.GaussianBlur(blur * S))
    sh = Image.new('RGBA', (W, W), (0, 0, 0, 0)); sh.putalpha(alpha.point(lambda v: v * a // 255))
    sh = ImageChops.offset(sh, int(dx * S), int(dy * S))
    im.alpha_composite(sh); im.alpha_composite(lay)




IRON, IRONL, IROND = (52, 84, 70, 255), (96, 132, 112, 255), (30, 46, 40, 255)


def crane(seed):
    rnd = random.Random(seed)
    im = new()
    bx, by = 64 + rnd.uniform(-6, 6), 92
    flip = -1 if seed % 2 else 1
    blurred_on(im, lambda d: d.ellipse(sc([(bx - 22, by - 9), (bx + 22, by + 11)]), fill=(20, 18, 16, 110)), 2.5, (20, 18, 16))
    ax = bx + flip * 40                                                                                    # where the hose hangs
    blurred_on(im, lambda d: d.ellipse(sc([(ax - 12, by + 2), (ax + 12, by + 14)]), fill=(40, 52, 60, 140)), 2.5, (40, 52, 60))     # the wet patch
    lay = new(); d = ImageDraw.Draw(lay)
    d.ellipse(sc([(bx - 15, by - 6), (bx + 15, by + 8)]), fill=IROND, outline=OL, width=int(1.2 * S))     # the base plate
    for k in range(8):
        a = k * math.pi / 4
        x, y = bx + math.cos(a) * 12, by + 1 + math.sin(a) * 5
        d.ellipse(sc([(x - 1.2, y - 1.0), (x + 1.2, y + 1.0)]), fill=IRONL)
    top = 26
    d.polygon(sc([(bx - 6, by), (bx - 4.5, top), (bx + 4.5, top), (bx + 6, by)]), fill=IRON, outline=OL)     # the post
    for k in (-2.5, 0, 2.5):                                                                               # its flutes
        d.line(sc([(bx + k * 1.1, by - 2), (bx + k * 0.8, top + 3)]), fill=IROND, width=int(0.8 * S))
    d.line(sc([(bx - 4, top + 4), (bx - 3.5, by - 4)]), fill=IRONL, width=int(1.0 * S))
    d.rectangle(sc([(bx - 7, by - 12), (bx + 7, by - 8)]), fill=IROND, outline=OL)                         # a collar
    d.ellipse(sc([(bx - 5, by - 22), (bx + 5, by - 14)]), fill=IROND, outline=OL)                          # the wheel valve
    d.line(sc([(bx - 4, by - 18), (bx + 4, by - 18)]), fill=(150, 90, 60, 255), width=int(0.8 * S))
    d.line(sc([(bx, by - 22), (bx, by - 14)]), fill=(150, 90, 60, 255), width=int(0.8 * S))
    d.polygon(sc([(bx - 7, top + 1), (bx - 5, top - 5), (bx + 5, top - 5), (bx + 7, top + 1)]), fill=IRON, outline=OL)    # the cap
    d.line(sc([(bx - flip * 16, top - 3), (ax, top - 3)]), fill=OL, width=int(4.4 * S))                     # the arm
    d.line(sc([(bx - flip * 16, top - 3), (ax, top - 3)]), fill=IRON, width=int(2.6 * S))
    d.line(sc([(bx - flip * 14, top - 4), (ax - flip * 2, top - 4)]), fill=IRONL, width=int(0.7 * S))
    cwx = bx - flip * 18
    d.ellipse(sc([(cwx - 5, top - 8), (cwx + 5, top + 2)]), fill=IROND, outline=OL, width=int(1.0 * S))   # the counterweight
    d.ellipse(sc([(cwx - 3, top - 6.5), (cwx - 0.5, top - 4)]), fill=IRONL)
    d.polygon(sc([(ax - 3, top - 6), (ax + 3, top - 6), (ax + 2.5, top + 2), (ax - 2.5, top + 2)]), fill=IRON, outline=OL)    # the arm's end
    hose = spline([(ax, top + 2), (ax + flip * 3, top + 18), (ax - flip * 2, top + 36), (ax + flip * 1, by + 4)], 8)
    d.line(sc(hose), fill=OL, width=int(5 * S), joint='curve')                                            # the leather hose
    d.line(sc(hose), fill=(120, 74, 44, 255), width=int(3.4 * S), joint='curve')
    d.line(sc([(p[0] - 0.8, p[1]) for p in hose]), fill=(164, 110, 70, 255), width=int(1 * S), joint='curve')
    for k in range(1, 6):
        p0 = hose[int(len(hose) * k / 6)]
        d.line(sc([(p0[0] - 2, p0[1]), (p0[0] + 2, p0[1])]), fill=(70, 42, 26, 255), width=int(0.7 * S))
    drop_shadow(im, lay, 90, 1.5, 1.5, 1.0)
    d = ImageDraw.Draw(im)
    for k in range(5):                                                                                     # the water running out
        x = ax + flip * 1 + rnd.uniform(-1.5, 1.5); y = by + 4 + rnd.uniform(0, 6)
        d.ellipse(sc([(x - 1, y - 0.6), (x + 1, y + 0.6)]), fill=(170, 200, 220, 200))
    return im


GLASS, GLASSL, GLASSD = (120, 170, 140, 195), (200, 236, 214, 220), (60, 104, 84, 200)


def roofglass(seed):
    rnd = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    if seed % 3 != 1:                                                                                      # a bent glazing bar
        a = rnd.uniform(0, math.pi)
        x0, y0 = 64 + math.cos(a) * 40, 64 + math.sin(a) * 30
        mid = (64 + rnd.uniform(-8, 8), 64 + rnd.uniform(-8, 8))
        pts = spline([(x0, y0), mid, (128 - x0 + rnd.uniform(-10, 10), 128 - y0 + rnd.uniform(-6, 6))], 8)
        d.line(sc(pts), fill=OL, width=int(3.6 * S), joint='curve')
        d.line(sc(pts), fill=(84, 96, 90, 255), width=int(2.0 * S), joint='curve')
    for k in range(10 + seed % 3):                                                                        # the slivers
        cx, cy = rnd.uniform(26, 102), rnd.uniform(28, 100)
        a = rnd.uniform(0, math.pi); L = rnd.uniform(14, 30); w = rnd.uniform(4, 9)
        ca, sa = math.cos(a), math.sin(a)
        tip = rnd.uniform(-0.4, 0.4)
        poly = [(cx - ca * L / 2 - sa * w / 2, cy - sa * L / 2 + ca * w / 2), (cx - ca * L / 2 + sa * w / 2, cy - sa * L / 2 - ca * w / 2),
                (cx + ca * L / 2 + sa * w * tip, cy + sa * L / 2 - ca * w * tip)]
        if k % 2: poly.insert(2, (cx + ca * L * 0.2 + sa * w / 2, cy + sa * L * 0.2 - ca * w / 2))
        d.polygon(sc(poly), fill=GLASS, outline=GLASSD)
        d.line(sc(poly[:2]), fill=(196, 184, 150, 230), width=int(1.4 * S))                               # putty on the edge
        d.line(sc([poly[1], poly[2]]), fill=GLASSL, width=int(0.7 * S))                                   # a shine
    for k in range(14):                                                                                    # crumbs of glass
        x, y = rnd.uniform(24, 104), rnd.uniform(26, 102)
        d.polygon(sc([(x, y), (x + 1.6, y + 0.6), (x + 0.4, y + 1.6)]), fill=GLASSL)
    drop_shadow(im, lay, 70, 1.0, 1.4, 0.8)
    return im


WOOD, WOODL, WOODD = (52, 40, 32, 255), (84, 66, 50, 255), (30, 22, 18, 255)


def sleeper(d, x0, y0, x1, y1, rnd, bolts):
    d.rectangle(sc([(x0, y0), (x1, y1)]), fill=WOOD, outline=OL, width=int(1.0 * S))
    horiz = (x1 - x0) > (y1 - y0)
    for k in range(4):                                                                                     # the grain
        if horiz:
            y = y0 + (y1 - y0) * (k + 1) / 5 + rnd.uniform(-0.5, 0.5)
            d.line(sc([(x0 + 2, y), (x1 - 2, y + rnd.uniform(-0.6, 0.6))]), fill=WOODD, width=int(0.5 * S))
        else:
            x = x0 + (x1 - x0) * (k + 1) / 5 + rnd.uniform(-0.5, 0.5)
            d.line(sc([(x, y0 + 2), (x + rnd.uniform(-0.6, 0.6), y1 - 2)]), fill=WOODD, width=int(0.5 * S))
    if horiz: d.line(sc([(x0 + 1.5, y0 + 1.2), (x1 - 1.5, y0 + 1.2)]), fill=WOODL, width=int(0.8 * S))
    else: d.line(sc([(x0 + 1.2, y0 + 1.5), (x0 + 1.2, y1 - 1.5)]), fill=WOODL, width=int(0.8 * S))
    if bolts:                                                                                              # a chair's bolts
        for f in (0.22, 0.78):
            x = x0 + (x1 - x0) * (f if horiz else 0.5); y = y0 + (y1 - y0) * (0.5 if horiz else f)
            d.rectangle(sc([(x - 2.4, y - 2.4), (x + 2.4, y + 2.4)]), fill=(96, 90, 84, 255), outline=OL)
            d.ellipse(sc([(x - 1, y - 1), (x + 1, y + 1)]), fill=(150, 140, 128, 255))


def sleepers(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-4, 4), 66 + rnd.uniform(-4, 4)
    blurred_on(im, lambda d: d.rectangle(sc([(cx - 40, cy - 30), (cx + 42, cy + 34)]), fill=(20, 16, 12, 100)), 3, (20, 16, 12))
    lay = new(); d = ImageDraw.Draw(lay)
    for k in range(4):                                                                                     # the bottom course, across
        y = cy - 26 + k * 13.5
        sleeper(d, cx - 38, y, cx + 38, y + 10, rnd, rnd.random() < 0.4)
    lay2 = new(); d2 = ImageDraw.Draw(lay2)
    for k in range(3 + seed % 2):                                                                          # the top course, the other way
        x = cx - 30 + k * 17 + rnd.uniform(-1, 1)
        sleeper(d2, x, cy - 32, x + 11, cy + 30, rnd, rnd.random() < 0.4)
    drop_shadow(lay, lay2, 110, 1.6, 1.8, 1.0)
    if seed % 3 != 2:                                                                                      # the ganger's shovel, leant on the stack
        sx = cx + rnd.choice([-1, 1]) * 30
        d3 = ImageDraw.Draw(lay)
        d3.line(sc([(sx, cy - 36), (sx + 10, cy + 20)]), fill=OL, width=int(3 * S))
        d3.line(sc([(sx, cy - 36), (sx + 10, cy + 20)]), fill=(150, 110, 70, 255), width=int(1.6 * S))
        d3.polygon(sc([(sx + 6, cy + 18), (sx + 15, cy + 16), (sx + 17, cy + 32), (sx + 9, cy + 34)]), fill=(110, 110, 112, 255), outline=OL)
        d3.line(sc([(sx - 3, cy - 37), (sx + 3, cy - 35)]), fill=OL, width=int(2.4 * S))
    drop_shadow(im, lay, 80, 1.2, 1.5, 1.0)
    return im


for i, L in enumerate('ABC'):
    save(crane(5300 + i), 'WaterCrane', 'WaterCrane' + L)
    save(roofglass(5303 + i), 'RoofGlass', 'RoofGlass' + L)
    save(sleepers(5306 + i), 'SleeperStack', 'SleeperStack' + L)
print('ok')
