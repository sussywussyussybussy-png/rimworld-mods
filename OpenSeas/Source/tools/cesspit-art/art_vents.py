# Round 176 of the perfect cesspit: the brine vents' empty plains get fields of dead chimneys, vents that went cold
# when the heat moved on, built of the metal the hot water left behind. 128x128 each.
#   ColdChimney.png    (1x1, drawn at 1.4) a knobbly tapering spire of black mineral, rust-red and ochre crusts, brassy
#                      glints of ore, a dead throat at the top, a crusted skirt at the foot.
#   FallenChimney.png  (2x1, drawn at 2.6: it fills the middle band) the same kind of chimney broken off and lying on its
#                      side, the broken end showing its layers, copper and gold rings round a hollow throat; chunks by it.
#   python art_vents.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = sys.argv[1]
S = 4
OL = (22, 20, 22, 255)
BLACK, BLACK2, BLACK3 = (58, 54, 56, 255), (40, 37, 40, 255), (84, 78, 78, 255)
RUST, OCHRE = (160, 70, 40, 255), (196, 140, 60, 255)
BRASS, BRASS2 = (226, 190, 80, 255), (190, 130, 60, 255)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def blob(d, x, y, rx, ry, col, rnd, ol=True):
    pts = [(x + rx * (1 + rnd.uniform(-0.2, 0.2)) * math.cos(a), y + ry * (1 + rnd.uniform(-0.2, 0.2)) * math.sin(a)) for a in [i * math.pi / 5 for i in range(10)]]
    d.polygon(sc(pts), fill=col, outline=OL if ol else None, width=int(1.6 * S) if ol else 0)


# ---------------------------------------------------------------- the standing chimney
im, d = canvas()
rnd = random.Random(3)
d.ellipse(sc([(18, 102), (110, 124)]), fill=(20, 18, 18, 100))
for k in range(9):                                                                              # the crusted skirt
    blob(d, 30 + k * 8.5, 108 + rnd.uniform(-3, 3), 9, 6, (RUST, OCHRE, BLACK3)[k % 3], rnd)
# the spire: a stack of knobbly lumps, narrower going up, with a short branch spire off one side
def tower(cx, base, top, w0, w1, rnd, lumps):
    n = int((base - top) / 7)
    pts = []
    for i in range(n + 1):
        t = i / n
        y = base - (base - top) * t
        w = w0 + (w1 - w0) * t
        pts.append((cx + rnd.uniform(-2, 2) * (1 - t * 0.5), y, w))
    for x, y, w in pts:                                                                         # the outline pass
        d.ellipse(sc([(x - w - 1.5, y - 6.5), (x + w + 1.5, y + 6.5)]), fill=OL)
    for x, y, w in pts:
        d.ellipse(sc([(x - w, y - 5), (x + w, y + 5)]), fill=BLACK)
        d.chord(sc([(x - w, y - 5), (x + w, y + 5)]), 300, 60, fill=BLACK2)                      # shade on the right
        d.arc(sc([(x - w, y - 5), (x + w, y + 5)]), 150, 210, fill=BLACK3, width=int(1.6 * S))   # light on the left
        lumps.append((x, y, w))
    x, y, w = pts[-1]
    d.ellipse(sc([(x - w + 1, y - 3.5), (x + w - 1, y + 2.5)]), fill=(24, 20, 20, 255), outline=OL, width=int(1.6 * S))   # the dead throat
    return pts


lumps = []
tower(86, 96, 50, 7, 4.5, rnd, lumps)                                                           # the branch, behind
tower(60, 104, 14, 17, 7, rnd, lumps)
for k in range(9):                                                                              # crusts and ore glints
    x, y, w = lumps[rnd.randrange(len(lumps))]
    blob(d, x + rnd.uniform(-w * 0.6, w * 0.3), y + rnd.uniform(-2, 2), rnd.uniform(2.5, 4.5), rnd.uniform(1.8, 3), (RUST, OCHRE)[k % 2], rnd, ol=False)
for k in range(7):
    x, y, w = lumps[rnd.randrange(len(lumps))]
    x += rnd.uniform(-w * 0.6, w * 0.3); y += rnd.uniform(-2, 2)
    d.polygon(sc([(x, y - 2.5), (x + 2.5, y), (x, y + 2.5), (x - 2.5, y)]), fill=BRASS, outline=OL, width=S)
for k in range(4):                                                                              # the skirt in front
    blob(d, 38 + k * 14 + rnd.uniform(-2, 2), 112 + rnd.uniform(-2, 2), 8, 5, (RUST, OCHRE, BLACK3)[k % 3], rnd)
save(im, 'ColdChimney')

# ---------------------------------------------------------------- the fallen chimney
im, d = canvas()
rnd = random.Random(9)
d.ellipse(sc([(4, 80), (124, 98)]), fill=(20, 18, 18, 100))
top, bot = [], []
for i, x in enumerate(range(10, 100, 7)):                                                       # lying left (narrow tip) to right (broken base)
    h = 7 + (x - 10) * 0.16 + rnd.uniform(-2, 2)
    top.append((x, 64 - h)); bot.append((x, 64 + h * 0.75 + 8))
body = [(6, 62)] + top + [(100, 64 - 22)] + [(100, 64 + 26)] + bot[::-1]
d.polygon(sc(body), fill=BLACK, outline=OL, width=3 * S)
d.polygon(sc(bot[::-1] + [(6, 62)] + [(x, y - 6) for x, y in bot]), fill=BLACK2)               # the underside
for x, y in top[1:]:
    blob(d, x, y + 3, 4.5, 3.5, BLACK3, rnd)
for k in range(8):
    x = rnd.uniform(18, 92); y = rnd.uniform(52, 74)
    blob(d, x, y, rnd.uniform(3, 5), rnd.uniform(2, 3), (RUST, OCHRE)[k % 2], rnd, ol=False)
for k in range(6):
    x = rnd.uniform(18, 92); y = rnd.uniform(50, 76)
    d.polygon(sc([(x, y - 2.5), (x + 2.5, y), (x, y + 2.5), (x - 2.5, y)]), fill=BRASS, outline=OL, width=S)
d.polygon(sc(body), outline=OL, width=3 * S)
# the broken end: rings of ore round the throat
cx, cy = 104, 66
for r, col in ((24, BLACK3), (19, RUST), (15, BRASS2), (11, BRASS), (6, (24, 20, 20, 255))):
    d.ellipse(sc([(cx - r * 0.55, cy - r), (cx + r * 0.55, cy + r)]), fill=col, outline=OL, width=int(2 * S))
for k in range(5):                                                                              # chunks broken off
    blob(d, rnd.uniform(70, 122), rnd.uniform(92, 104), rnd.uniform(3, 5), rnd.uniform(2.5, 3.5), (BLACK3, RUST, BRASS2)[k % 3], rnd)
save(im, 'FallenChimney')
print('ok')
