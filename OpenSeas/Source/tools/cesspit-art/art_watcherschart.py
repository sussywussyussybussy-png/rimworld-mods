# Round 373 of the perfect cesspit, the aurora shelf: the watchers' charts. 128x128.
#   WatchersChart/WatchersChart{A,B,C}.png   the lights drawn in the silt: the watchers scratch the shape of each
#   night's curtains into the dark floor with a stick, the folds hatched in, pebbles of slate set along the lines to
#   keep them, and a row of notches for the nights. A: three curtains, folded. B: the crown, the night the lights
#   came straight overhead and ran out from one point. C: two little nights side by side, the stick left by them.
#   python art_watcherschart.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OUT = os.path.join(D, 'WatchersChart')
os.makedirs(OUT, exist_ok=True)
LIP = (150, 166, 182, 230)      # the thrown-up lip of a groove
GROOVE = (34, 40, 50, 230)      # the groove itself
SLATE, SLATE2 = (86, 92, 104, 255), (120, 128, 142, 255)
OL = (24, 26, 32, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    out = np.array(im.resize((128, 128), Image.LANCZOS)).astype(float)
    yy, xx = np.mgrid[0:128, 0:128]
    edge = np.minimum(np.minimum(xx, 127 - xx), np.minimum(yy, 127 - yy))
    out[:, :, 3] *= np.clip(edge / 6.0, 0, 1)
    Image.fromarray(out.astype('uint8'), 'RGBA').save(os.path.join(OUT, name + '.png'))


def groove(d, pts, w=1.3):
    w *= 1.35
    d.line(sc([(x + 0.5, y + 0.6) for x, y in pts]), fill=LIP, width=int((w + 0.9) * S), joint='curve')
    d.line(sc(pts), fill=GROOVE, width=int(w * S), joint='curve')


def pebble(d, x, y, r, rnd):
    r *= 1.4
    pts = [(x + math.cos(a) * r * rnd.uniform(0.8, 1.1), y + math.sin(a) * r * 0.75 * rnd.uniform(0.8, 1.1)) for a in [k / 7 * 2 * math.pi for k in range(7)]]
    d.polygon(sc([(px + 0.6, py + 0.8) for px, py in pts]), fill=(18, 20, 26, 120))
    d.polygon(sc(pts), fill=SLATE, outline=OL)
    d.line(sc([(x - r * 0.5, y - r * 0.3), (x + r * 0.2, y - r * 0.45)]), fill=SLATE2, width=S)


def curtain(d, x0, x1, ybase, amp, ph, drop, rnd, peb=True):
    top = []
    for k in range(40):
        x = x0 + (x1 - x0) * k / 39
        top.append((x, ybase + amp * math.sin(x * 0.11 + ph) + amp * 0.3 * math.sin(x * 0.27 + ph * 2)))
    groove(d, top, 1.4)
    for k in range(2, 38, 3):
        x, y = top[k]
        ln = drop * (0.55 + 0.45 * math.sin(k * 0.7 + ph))
        groove(d, [(x, y + 1.5), (x + rnd.uniform(-1, 1), y + ln)], 0.8)
    if peb:
        for k in (0, 13, 26, 39):
            x, y = top[k]
            pebble(d, x, y - 2.5, rnd.uniform(1.6, 2.3), rnd)


def notches(d, x, y, n):
    for i in range(n):
        xx = x + i * 3.0
        if i % 5 == 4: groove(d, [(xx - 13, y + 5), (xx + 1, y - 1)], 0.8)
        else: groove(d, [(xx, y - 2), (xx, y + 4)], 0.8)


def stick(d, x0, y0, x1, y1):
    d.line(sc([(x0 + 0.6, y0 + 0.9), (x1 + 0.6, y1 + 0.9)]), fill=(14, 14, 18, 120), width=int(3.2 * S))
    d.line(sc([(x0, y0), (x1, y1)]), fill=(120, 96, 70, 255), width=int(2.8 * S))
    d.line(sc([(x0, y0 - 0.5), (x1, y1 - 0.5)]), fill=(160, 132, 100, 255), width=S)


def make(name, seed, kind):
    rnd = random.Random(seed)
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    if kind == 'curtains':
        for i, yb in enumerate((34, 56, 78)):
            curtain(d, 18 + i * 4, 106 - i * 3, yb, rnd.uniform(4, 7), rnd.uniform(0, 6), rnd.uniform(9, 14), rnd, i != 1)
        notches(d, 30, 104, 12)
    elif kind == 'crown':
        cx, cy = 62, 58
        for k in range(16):
            a = k / 16 * 2 * math.pi + rnd.uniform(-0.08, 0.08)
            r0, r1 = 7, rnd.uniform(26, 40)
            pts = [(cx + math.cos(a + 0.12 * math.sin(t * 3)) * (r0 + (r1 - r0) * t), cy + math.sin(a + 0.12 * math.sin(t * 3)) * (r0 + (r1 - r0) * t)) for t in [j / 12 for j in range(13)]]
            groove(d, pts, 0.9 if k % 2 else 1.3)
        ring = [(cx + math.cos(t / 40 * 2 * math.pi) * 5, cy + math.sin(t / 40 * 2 * math.pi) * 5) for t in range(41)]
        groove(d, ring, 1.2)
        for k in range(6):
            a = k / 6 * 2 * math.pi + 0.3
            pebble(d, cx + math.cos(a) * 44, cy + math.sin(a) * 44 * 0.9, rnd.uniform(1.8, 2.5), rnd)
        notches(d, 44, 108, 7)
    else:
        curtain(d, 14, 58, 42, 4, rnd.uniform(0, 6), 12, rnd)
        curtain(d, 68, 112, 48, 5, rnd.uniform(0, 6), 10, rnd)
        notches(d, 18, 74, 4); notches(d, 72, 78, 6)
        stick(d, 30, 98, 82, 108)
    save(im, name)


make('WatchersChartA', 121, 'curtains')
make('WatchersChartB', 122, 'crown')
make('WatchersChartC', 123, 'pair')
print('ok')
