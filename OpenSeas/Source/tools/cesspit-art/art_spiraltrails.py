# Round 376 of the perfect cesspit, the twilight shelf: spiral trails. 128x128.
#   SpiralTrails/SpiralTrails{A,B,C}.png   what the acorn worms leave on the dark floor: a cord of pale silt, the floor
#   passed through them and laid out behind, in a tight spiral where one fed in one place, and a wandering line where it
#   moved on. A: one big spiral with its tail. B: two spirals and the meander between. C: a meander, the worm at the end
#   of it, pink and orange, its acorn of a head pushed into the silt.
#   python art_spiraltrails.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OUT = os.path.join(D, 'SpiralTrails')
os.makedirs(OUT, exist_ok=True)
CORD, CORD2, SH = (176, 176, 164, 255), (206, 204, 190, 255), (20, 22, 28, 110)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    out = np.array(im.resize((128, 128), Image.LANCZOS)).astype(float)
    yy, xx = np.mgrid[0:128, 0:128]
    edge = np.minimum(np.minimum(xx, 127 - xx), np.minimum(yy, 127 - yy))
    out[:, :, 3] *= np.clip(edge / 6.0, 0, 1)
    Image.fromarray(out.astype('uint8'), 'RGBA').save(os.path.join(OUT, name + '.png'))


def spiral(cx, cy, turns, r0, step, a0, sign):
    pts = []
    n = int(turns * 40)
    for k in range(n + 1):
        t = k / 40.0
        a = a0 + sign * t * 2 * math.pi
        r = r0 + step * t
        pts.append((cx + math.cos(a) * r, cy + math.sin(a) * r * 0.92))
    return pts


def meander(p0, p1, rnd, wig=6.0, n=40):
    pts = []
    ph = rnd.uniform(0, 6.3)
    dx, dy = p1[0] - p0[0], p1[1] - p0[1]
    L = math.hypot(dx, dy); nx, ny = -dy / L, dx / L
    for k in range(n + 1):
        t = k / n
        w = wig * math.sin(t * 7 + ph) * math.sin(t * math.pi) + wig * 0.4 * math.sin(t * 17 + ph * 2) * math.sin(t * math.pi)
        pts.append((p0[0] + dx * t + nx * w, p0[1] + dy * t + ny * w))
    return pts


def cord(sh, d, pts, w=3.0):
    ImageDraw.Draw(sh).line(sc([(x + 0.7, y + 1.0) for x, y in pts]), fill=SH, width=int((w + 0.6) * S), joint='curve')
    d.line(sc(pts), fill=CORD, width=int(w * S), joint='curve')
    d.line(sc([(x - 0.35, y - 0.45) for x, y in pts]), fill=CORD2, width=int(w * 0.4 * S), joint='curve')
    # beaded: a faint dark tick across the cord every so often
    for k in range(2, len(pts) - 1, 3):
        x, y = pts[k]; x2, y2 = pts[k + 1]
        L = math.hypot(x2 - x, y2 - y) + 1e-6
        nx, ny = -(y2 - y) / L, (x2 - x) / L
        d.line(sc([(x - nx * w * 0.45, y - ny * w * 0.45), (x + nx * w * 0.45, y + ny * w * 0.45)]), fill=(140, 140, 130, 200), width=max(1, int(0.4 * S)))


def worm(d, pts):
    x, y = pts[-1]; px, py = pts[-6]
    a = math.atan2(y - py, x - px)
    body = []
    for k in range(10):
        t = k / 9
        bx = x - math.cos(a) * 20 * t + math.sin(t * 6) * 0.8 * -math.sin(a)
        by = y - math.sin(a) * 20 * t + math.sin(t * 6) * 0.8 * math.cos(a)
        body.append((bx, by))
    d.line(sc(body), fill=(220, 120, 90, 255), width=int(5.0 * S), joint='curve')
    d.line(sc(body[3:]), fill=(240, 160, 120, 255), width=int(2.0 * S), joint='curve')
    cx, cy = x + math.cos(a) * 2, y + math.sin(a) * 2
    d.ellipse(sc([(cx - 4, cy - 4), (cx + 4, cy + 4)]), fill=(236, 200, 150, 255), outline=(150, 80, 60, 255))
    d.ellipse(sc([(x - 3.2, y - 3.2), (x + 3.2, y + 3.2)]), fill=(200, 90, 80, 255), outline=(130, 60, 50, 255))


def make(name, seed, kind):
    rnd = random.Random(seed)
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0))
    lay = Image.new('RGBA', im.size, (0, 0, 0, 0))
    d = ImageDraw.Draw(lay)
    if kind == 'one':
        sp = spiral(50, 50, 3.15, 2.5, 7.0, 0.0, 1)
        tail = meander(sp[-1], (108, 110), rnd, 5)
        cord(sh, d, sp + tail)
    elif kind == 'two':
        a = spiral(38, 40, 2.6, 2.0, 6.4, 1.0, 1)
        b = spiral(90, 88, 2.4, 2.0, 6.4, 2.0, -1)
        cord(sh, d, a + meander(a[-1], b[-1], rnd, 7, 50) + b[::-1])
    else:
        sp = spiral(34, 36, 1.6, 2.0, 6.0, 0.5, 1)
        path = sp + meander(sp[-1], (66, 66), rnd, 6) + meander((66, 66), (90, 90), rnd, 5)
        cord(sh, d, path)
        worm(d, path)
    out = Image.new('RGBA', im.size, (0, 0, 0, 0))
    out.alpha_composite(sh.filter(ImageFilter.GaussianBlur(1.0 * S)))
    out.alpha_composite(lay)
    save(out, name)


make('SpiralTrailsA', 161, 'one')
make('SpiralTrailsB', 162, 'two')
make('SpiralTrailsC', 163, 'worm')
print('ok')
