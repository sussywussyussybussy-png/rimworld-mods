# Round 507 of the perfect cesspit: the drowned bowling alley, the scoreboards come down (PitPlaces20.cs, the end of
# LanesLayout).
#   FallenScoreboards A/B/C  the grey scoreboard box that hung over a lane, fallen onto the maple and tipped across it: a
#                            burst housing, a screen of dark glass cracked corner to corner with its last game still
#                            ghosted into it (ten frames across, three names, strikes and spares), cables trailing off
#   128x128 each, drawn at 4x and brought down.
#   python art_lanes507.py "<staged Textures>/OpenSeas/Cesspit/Features"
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





def blurred_on(im, fn, r, bg):
    lay = Image.new('RGBA', (W, W), bg + (0,)); fn(ImageDraw.Draw(lay)); im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(r * S)))



INK = (30, 24, 24, 255)


def drop_shadow(im, lay, a=80, dx=1, dy=1.5, blur=1.2):
    alpha = lay.split()[3].filter(ImageFilter.GaussianBlur(blur * S))
    sh = Image.new('RGBA', (W, W), (0, 0, 0, 0)); sh.putalpha(alpha.point(lambda v: v * a // 255))
    sh = ImageChops.offset(sh, int(dx * S), int(dy * S))
    im.alpha_composite(sh); im.alpha_composite(lay)




HOUSE, HOUSED, HOUSEL = (112, 118, 124, 255), (70, 74, 82, 255), (150, 156, 160, 255)
GLASS, GHOST = (26, 46, 52, 255), (140, 225, 212, 215)


def board(seed):
    random.seed(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    cx, cy, w, h = 64, 64, 74, 46
    x0, y0, x1, y1 = cx - w / 2, cy - h / 2, cx + w / 2, cy + h / 2
    # the cables first, trailing out from the back of it
    for k in range(2 + random.randint(0, 1)):
        sx, sy = x0 + 10 + k * 14, y0 + 2
        pts = [(sx, sy)]
        a = -math.pi / 2 + random.uniform(-0.6, 0.6)
        for i in range(5):
            a += random.uniform(-0.6, 0.6)
            sx += math.cos(a) * 9; sy += math.sin(a) * 9
            pts.append((sx, sy))
        sp = spline(pts, 6)
        d.line(sc(sp), fill=OL, width=int(3.0 * S)); d.line(sc(sp), fill=(54, 52, 50, 255), width=int(1.8 * S))
        d.ellipse(sc([(sp[-1][0] - 1.6, sp[-1][1] - 1.6), (sp[-1][0] + 1.6, sp[-1][1] + 1.6)]), fill=(150, 120, 70, 255), outline=OL)   # the frayed copper end
    # the housing, its near corner burst open
    burst = random.randint(0, 3)
    corners = [(x0, y0), (x1, y0), (x1, y1), (x0, y1)]
    shape = []
    for i, (px, py) in enumerate(corners):
        if i == burst:
            qx, qy = corners[(i - 1) % 4]; rx, ry = corners[(i + 1) % 4]
            shape += [(px + (qx - px) * 0.22, py + (qy - py) * 0.22), (px + (qx - px) * 0.08 + (rx - px) * 0.12, py + (qy - py) * 0.08 + (ry - py) * 0.12),
                      (px + (rx - px) * 0.2, py + (ry - py) * 0.2)]
        else:
            shape.append((px, py))
    d.polygon(sc(shape), fill=HOUSE, outline=OL)
    d.line(sc([(x0 + 2, y1 - 2), (x1 - 2, y1 - 2)]), fill=HOUSED, width=int(2 * S))       # the bottom lip in shadow
    d.line(sc([(x0 + 2, y0 + 2), (x1 - 2, y0 + 2)]), fill=HOUSEL, width=int(1.2 * S))
    # the screen
    gx0, gy0, gx1, gy1 = x0 + 5, y0 + 5, x1 - 5, y1 - 6
    d.rectangle(sc([(gx0, gy0), (gx1, gy1)]), fill=GLASS, outline=OL)
    g = new(); gd = ImageDraw.Draw(g)
    rows = 3
    fw = (gx1 - gx0 - 12) / 10.0; rh = (gy1 - gy0 - 4) / rows
    for r in range(rows):
        ry0 = gy0 + 2 + r * rh
        gd.rectangle(sc([(gx0 + 2, ry0 + 1), (gx0 + 10, ry0 + rh - 1)]), outline=GHOST, width=max(1, int(0.5 * S)))     # the name box
        for k in range(3): gd.line(sc([(gx0 + 3.5 + k * 2.4, ry0 + rh * 0.5), (gx0 + 4.8 + k * 2.4, ry0 + rh * 0.5)]), fill=GHOST, width=max(1, int(0.9 * S)))
        for f in range(10):
            fx = gx0 + 12 + f * fw
            gd.rectangle(sc([(fx, ry0 + 1), (fx + fw - 0.6, ry0 + rh - 1)]), outline=GHOST, width=max(1, int(0.4 * S)))
            roll = random.random()
            if roll < 0.35:                                                                        # a strike
                gd.line(sc([(fx + fw * 0.55, ry0 + 1.6), (fx + fw - 1.2, ry0 + rh * 0.45)]), fill=GHOST, width=max(1, int(0.5 * S)))
                gd.line(sc([(fx + fw - 1.2, ry0 + 1.6), (fx + fw * 0.55, ry0 + rh * 0.45)]), fill=GHOST, width=max(1, int(0.5 * S)))
            elif roll < 0.6:                                                                       # a spare
                gd.line(sc([(fx + fw * 0.55, ry0 + rh * 0.45), (fx + fw - 1.2, ry0 + 1.6)]), fill=GHOST, width=max(1, int(0.5 * S)))
    g = g.filter(ImageFilter.GaussianBlur(0.35 * S))
    m = Image.new('L', (W, W), 0); ImageDraw.Draw(m).rectangle(sc([(gx0, gy0), (gx1, gy1)]), fill=255)
    g.putalpha(ImageChops.multiply(g.split()[3], m))
    lay.alpha_composite(g)
    d = ImageDraw.Draw(lay)
    sh_ = new(); ImageDraw.Draw(sh_).polygon(sc([(gx0 + 2, gy0 + 1), (gx0 + 18, gy0 + 1), (gx0 + 2, gy1 - 6)]), fill=(255, 255, 255, 26)); lay.alpha_composite(sh_)   # the sheen on the glass
    # the crack, corner to corner, with a few branches
    flip = random.random() < 0.5
    a0, a1 = ((gx0, gy0), (gx1, gy1)) if flip else ((gx1, gy0), (gx0, gy1))
    pts = [a0]
    for i in range(1, 7):
        t = i / 7.0
        pts.append((a0[0] + (a1[0] - a0[0]) * t + random.uniform(-2.5, 2.5), a0[1] + (a1[1] - a0[1]) * t + random.uniform(-2, 2)))
    pts.append(a1)
    d.line(sc(pts), fill=(220, 240, 236, 235), width=max(1, int(0.8 * S)))
    for i in (2, 4, 5):
        bx, by = pts[i]; a = random.uniform(0, 6.28)
        d.line(sc([(bx, by), (bx + math.cos(a) * 7, by + math.sin(a) * 5)]), fill=(210, 232, 228, 200), width=max(1, int(0.6 * S)))
    d.ellipse(sc([(pts[3][0] - 2.5, pts[3][1] - 2.5), (pts[3][0] + 2.5, pts[3][1] + 2.5)]), outline=(220, 240, 236, 200), width=max(1, int(0.6 * S)))   # the impact
    # the bolts in the housing, one sheared off
    for bx, by in ((x0 + 2.5, cy), (x1 - 2.5, cy)):
        d.ellipse(sc([(bx - 1.2, by - 1.2), (bx + 1.2, by + 1.2)]), fill=HOUSEL, outline=OL)
    # a scatter of screen glass beside the burst corner
    px, py = corners[burst]
    for k in range(6):
        sx, sy = px + random.uniform(-9, 9), py + random.uniform(-7, 7)
        r = random.uniform(0.8, 1.8)
        d.polygon(sc([(sx - r, sy), (sx, sy - r * 0.8), (sx + r, sy + r * 0.3)]), fill=(150, 200, 196, 220))
    lay = lay.rotate(random.uniform(-28, 28) + random.choice((0, 180)), resample=Image.BICUBIC, center=(cx * S, cy * S))
    drop_shadow(im, lay, a=95, dx=1.5, dy=1.5, blur=1.5)
    return im


for n, sd in zip('ABC', (5071, 5072, 5073)):
    save(board(sd), 'FallenScoreboards', 'FallenScoreboards' + n)
print('ok')
