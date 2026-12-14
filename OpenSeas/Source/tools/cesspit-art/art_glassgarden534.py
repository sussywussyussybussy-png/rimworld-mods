# Round 534 of the perfect cesspit: the glass garden's plain sand (PitPlacesF.cs, the end of GlassGardenLayout).
#   GlassToadstools A/B/C  a fairy ring of blown-glass toadstools, red caps spotted white, a light under each cap
#   GlassGourds A/B/C      gourds and pumpkins of blown glass, ribbed, amber, green and smoky violet, lying in the sand
#   GlassReeds A/B/C       a clump of tall thin green glass reeds, each with a bead of light at its tip
#   128x128 each, drawn at 4x and brought down.
#   python art_glassgarden534.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops
ROOT = sys.argv[1]
S = 4
W = 128 * S
OL = (26, 24, 20, 255)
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




def enlarge(im, f):
    w = int(W * f); big = im.resize((w, w), Image.LANCZOS)
    out = new(); o = (W - w) // 2
    out.alpha_composite(big.crop((-o, -o, -o + W, -o + W)) if o < 0 else big, (0, 0) if o < 0 else (o, o))
    return out


def glassy(lay, shape_fn, col, hl=0.55):
    # a glass body: the colour a little see-through, a darker rim, a bright highlight up one side
    g = new(); shape_fn(ImageDraw.Draw(g), col[:3] + (200,), OL)
    lay.alpha_composite(g)


def toadstool(lay, rnd, x, y, s):
    d = ImageDraw.Draw(lay)
    cap = (rnd.choice([(214, 50, 50), (230, 80, 60), (200, 40, 70)]))
    d.rounded_rectangle(sc([(x - 2.4 * s, y - 8 * s), (x + 2.4 * s, y)]), radius=int(2 * S), fill=(236, 236, 228, 210), outline=OL, width=int(0.8 * S))   # the stem, milky
    d.line(sc([(x - 1 * s, y - 7 * s), (x - 1 * s, y - 1)]), fill=(255, 255, 255, 220), width=int(0.7 * S))
    gl = new(); gd = ImageDraw.Draw(gl)
    gd.ellipse(sc([(x - 7 * s, y - 12 * s), (x + 7 * s, y - 4 * s)]), fill=(255, 236, 170, 200))                               # the light under the cap
    lay.alpha_composite(gl.filter(ImageFilter.GaussianBlur(2.5 * S)))
    d = ImageDraw.Draw(lay)
    d.chord(sc([(x - 7 * s, y - 15 * s), (x + 7 * s, y - 3 * s)]), 180, 360, fill=cap + (225,), outline=OL, width=int(0.9 * S))
    d.line(sc([(x - 7 * s, y - 9 * s), (x + 7 * s, y - 9 * s)]), fill=OL, width=int(0.8 * S))
    for k in range(9): d.line(sc([(x - 6 * s + k * 1.5 * s, y - 9 * s), (x - 5 * s + k * 1.3 * s, y - 7.6 * s)]), fill=(255, 220, 160, 255), width=int(0.4 * S))   # the gills, lit
    for k in range(rnd.randint(3, 5)):
        a = rnd.uniform(math.pi * 1.1, math.pi * 1.9); r = rnd.uniform(2, 5.5) * s
        px, py = x + math.cos(a) * r, y - 9 * s + math.sin(a) * r * 0.75
        d.ellipse(sc([(px - 0.9 * s, py - 0.7 * s), (px + 0.9 * s, py + 0.7 * s)]), fill=(255, 255, 255, 240))
    d.arc(sc([(x - 5.5 * s, y - 14 * s), (x + 3 * s, y - 6 * s)]), 200, 250, fill=(255, 255, 255, 230), width=int(0.9 * S))      # a highlight


def toadstools(seed):
    rnd = random.Random(seed)
    im = new(); lay = new()
    blurred(lay, lambda dd: dd.ellipse(sc([(18, 40), (110, 106)]), fill=(220, 240, 230, 40)), 4)
    n = rnd.randint(7, 9); a0 = rnd.uniform(0, 6.28)
    pts = []
    for k in range(n):
        a = a0 + k * 2 * math.pi / n + rnd.uniform(-0.2, 0.2)
        pts.append((64 + math.cos(a) * 34 + rnd.uniform(-3, 3), 76 + math.sin(a) * 22 + rnd.uniform(-2, 2), rnd.uniform(0.85, 1.25)))
    if rnd.random() < 0.6: pts.append((64 + rnd.uniform(-6, 6), 76, 1.4))
    for x, y, s in sorted(pts, key=lambda t: t[1]): toadstool(lay, rnd, x, y, s)
    drop_shadow(im, lay, 50)
    return im


GOURD = [(230, 150, 50), (120, 190, 90), (150, 110, 190), (240, 200, 90), (90, 170, 170)]


def gourd(lay, rnd, x, y, kind, col):
    d = ImageDraw.Draw(lay)
    dark = tuple(int(v * 0.62) for v in col)
    if kind == 0:                                                      # a pumpkin: ribbed and squat
        rx, ry = rnd.uniform(11, 14), rnd.uniform(8, 10)
        d.ellipse(sc([(x - rx, y - ry), (x + rx, y + ry)]), fill=col + (205,), outline=OL, width=int(0.9 * S))
        for k in (-0.55, 0, 0.55):
            d.arc(sc([(x + k * rx - rx * 0.35, y - ry), (x + k * rx + rx * 0.35, y + ry)]), 100, 260, fill=dark + (220,), width=int(0.8 * S))
        d.line(sc([(x, y - ry), (x + 2, y - ry - 4), (x + 5, y - ry - 5)]), fill=(70, 130, 60, 255), width=int(1.6 * S))    # the curled glass stem
    else:                                                              # a bottle gourd: lying on its side
        L = rnd.uniform(24, 30); fl = rnd.choice([-1, 1])
        body = [(x - fl * L * 0.5, y)]
        d.ellipse(sc([(x - 9, y - 8), (x + 9, y + 8)]), fill=col + (205,), outline=OL, width=int(0.9 * S))
        nx = x + fl * 13
        d.ellipse(sc([(nx - 5.5, y - 5), (nx + 5.5, y + 5)]), fill=col + (205,), outline=OL, width=int(0.9 * S))
        d.rectangle(sc([(min(x, nx) + 3, y - 3.5), (max(x, nx) - 3, y + 3.5)]), fill=col + (205,))
        d.line(sc([(nx + fl * 5, y), (nx + fl * 8, y - 3), (nx + fl * 7, y - 6)]), fill=(70, 130, 60, 255), width=int(1.4 * S))
    hl = new(); hd = ImageDraw.Draw(hl)
    hd.ellipse(sc([(x - 7, y - 6), (x - 2, y - 2)]), fill=(255, 255, 255, 200))
    lay.alpha_composite(hl.filter(ImageFilter.GaussianBlur(0.8 * S)))


def gourds(seed):
    rnd = random.Random(seed)
    im = new(); lay = new()
    blurred(lay, lambda dd: dd.ellipse(sc([(16, 46), (112, 104)]), fill=(200, 190, 150, 60)), 4)
    spots = []
    for k in range(rnd.randint(4, 6)):
        spots.append((rnd.uniform(28, 100), rnd.uniform(56, 96)))
    for x, y in sorted(spots, key=lambda t: t[1]):
        gourd(lay, rnd, x, y, 0 if rnd.random() < 0.55 else 1, rnd.choice(GOURD))
    if rnd.random() < 0.6:                                             # one cracked, with sand inside
        d = ImageDraw.Draw(lay); x, y = spots[0]
        d.line(sc([(x - 4, y - 2), (x, y + 1), (x - 1, y + 5)]), fill=OL, width=int(0.8 * S))
    drop_shadow(im, lay, 55)
    return im


def reeds(seed):
    rnd = random.Random(seed)
    im = new(); lay = new()
    blurred(lay, lambda dd: dd.ellipse(sc([(30, 92), (98, 112)]), fill=(120, 160, 140, 70)), 3)
    stems = []
    for k in range(rnd.randint(11, 15)):
        bx = 64 + rnd.uniform(-20, 20); by = 104 + rnd.uniform(-4, 4)
        h = rnd.uniform(62, 92); lean = rnd.uniform(-14, 14)
        stems.append((bx, by, h, lean))
    glow = new(); gd = ImageDraw.Draw(glow)
    for bx, by, h, lean in sorted(stems, key=lambda t: t[1]):
        pts = spline([(bx, by), (bx + lean * 0.25, by - h * 0.5), (bx + lean, by - h)], 8)
        col = lerp((80, 170, 120, 220), (150, 220, 180, 220), rnd.random())
        d = ImageDraw.Draw(lay)
        d.line(sc(pts), fill=OL, width=int(2.6 * S))
        d.line(sc(pts), fill=col, width=int(1.6 * S))
        d.line(sc([(px - 0.4, py) for px, py in pts[1:-2]]), fill=(230, 255, 240, 200), width=int(0.5 * S))
        tx, ty = pts[-1]
        gd.ellipse(sc([(tx - 5, ty - 5), (tx + 5, ty + 5)]), fill=(210, 255, 230, 200))
        d.ellipse(sc([(tx - 2, ty - 2), (tx + 2, ty + 2)]), fill=(240, 250, 250, 255), outline=OL, width=int(0.6 * S))
        if rnd.random() < 0.35:                                        # a blade of a leaf off the stem
            mx, my = pts[len(pts) // 2]; s = rnd.choice([-1, 1])
            d.polygon(sc([(mx, my), (mx + s * 10, my - 14), (mx + s * 2, my - 4)]), fill=col, outline=OL)
    im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(2.5 * S)))
    drop_shadow(im, lay, 45)
    im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(1.2 * S)))
    return im


for i, L in enumerate('ABC'):
    save(toadstools(5340 + i), 'GlassToadstools', 'GlassToadstools' + L)
    save(enlarge(gourds(5343 + i), 1.15), 'GlassGourds', 'GlassGourds' + L)
    save(reeds(5346 + i), 'GlassReeds', 'GlassReeds' + L)
print('ok')
