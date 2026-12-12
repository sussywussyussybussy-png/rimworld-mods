# Round 178 of the perfect cesspit: the tar pits get the skimmers who came for the pitch, and a beast that did not get
# out. 128x128 each.
#   PitchBarrels.png  (1x1, drawn at 1.4) two coopered barrels on the pit's rim, the near one open and brim-full of black
#                     pitch with a long-handled dipper in it, tar run down their sides.
#   TarTusks.png      (2x1, drawn at 2.6: they fill the middle band) two great curved tusks rising out of a puddle of tar,
#                     yellowed ivory stained black where the tar held them, the dome of a skull just showing between.
#   python art_tar.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = sys.argv[1]
S = 4
OL = (20, 18, 18, 255)
WOOD, WOOD2, WOOD3 = (140, 100, 62, 255), (104, 72, 44, 255), (170, 130, 84, 255)
HOOP = (70, 70, 76, 255)
TAR, TAR2, TARSHINE = (22, 20, 24, 255), (36, 34, 40, 255), (120, 120, 140, 255)
IVORY, IVORY2, IVORY3 = (236, 222, 180, 255), (200, 182, 136, 255), (250, 244, 220, 255)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def barrel(d, x, y, w, h, top_open):
    # y is the bottom; a barrel bulging in the middle
    pts_l, pts_r = [], []
    for i in range(11):
        t = i / 10.0
        bulge = 1 + 0.14 * math.sin(t * math.pi)
        pts_l.append((x - w / 2 * bulge, y - h * t)); pts_r.append((x + w / 2 * bulge, y - h * t))
    body = pts_l + pts_r[::-1]
    d.polygon(sc(body), fill=WOOD, outline=OL, width=3 * S)
    for k in range(-2, 3):                                                                      # the staves
        d.line(sc([(x + k * w * 0.18 * 1.1, y - h * 0.1 - 1), (x + k * w * 0.18 * 1.14, y - h * 0.5), (x + k * w * 0.18 * 1.1, y - h * 0.92)]), fill=WOOD2, width=S, joint='curve')
    d.polygon(sc([(x + w * 0.28, y)] + pts_r[1:-1] + [(x + w * 0.3, y - h)]), fill=WOOD2)
    for t in (0.18, 0.82):                                                                      # the hoops
        bulge = 1 + 0.14 * math.sin(t * math.pi)
        d.line(sc([(x - w / 2 * bulge, y - h * t), (x + w / 2 * bulge, y - h * t)]), fill=HOOP, width=int(3 * S))
    d.polygon(sc(body), outline=OL, width=3 * S)
    top = [(x - w / 2, y - h - 4), (x + w / 2, y - h + 4)]
    d.ellipse(sc(top), fill=TAR if top_open else WOOD3, outline=OL, width=int(2.4 * S))
    if top_open:
        d.ellipse(sc([(x - w / 2 + 4, y - h - 2), (x + w / 2 - 4, y - h + 2)]), fill=TAR2)
        d.arc(sc([(x - w / 4, y - h - 2), (x + w / 6, y - h + 1)]), 190, 300, fill=TARSHINE, width=S)
    # tar run down the side
    for dx, ln in ((-w * 0.3, 12), (w * 0.05, 20), (w * 0.25, 8)):
        d.line(sc([(x + dx, y - h + 2), (x + dx, y - h + ln)]), fill=TAR, width=int(3 * S))
        d.ellipse(sc([(x + dx - 2, y - h + ln - 2), (x + dx + 2, y - h + ln + 2)]), fill=TAR)


# ---------------------------------------------------------------- the pitch barrels
im, d = canvas()
d.ellipse(sc([(10, 100), (118, 124)]), fill=(20, 18, 18, 110))
d.ellipse(sc([(60, 106), (94, 118)]), fill=TAR)                                                 # a spill
barrel(d, 84, 98, 34, 50, False)                                                                # the far one, lidded
barrel(d, 48, 114, 40, 58, True)                                                                # the near one, open
d.line(sc([(52, 54), (96, 14)]), fill=OL, width=int(5 * S))                                     # the dipper's handle
d.line(sc([(52, 54), (96, 14)]), fill=WOOD3, width=int(3 * S))
d.ellipse(sc([(92, 8), (104, 18)]), fill=WOOD2, outline=OL, width=2 * S)
save(im, 'PitchBarrels')

# ---------------------------------------------------------------- the tusks
im, d = canvas()
rnd = random.Random(4)
d.ellipse(sc([(4, 72), (124, 104)]), fill=TAR, outline=OL, width=2 * S)                         # the puddle of tar
d.ellipse(sc([(14, 76), (114, 98)]), fill=TAR2)
d.arc(sc([(20, 78), (60, 90)]), 200, 320, fill=TARSHINE, width=S)
d.chord(sc([(46, 70), (82, 92)]), 180, 360, fill=(110, 100, 86, 255), outline=OL, width=2 * S)  # the dome of the skull
d.chord(sc([(52, 74), (76, 88)]), 200, 340, fill=(140, 128, 108, 255))


def tusk(sign):
    # a tusk from its root in the tar, sweeping out, up and curling back in at the tip
    P = [(64 + sign * 10, 88), (64 + sign * 52, 84), (64 + sign * 50, 24), (64 + sign * 20, 16)]
    pts = []
    for i in range(31):
        t = i / 30.0
        x = sum(c * P[k][0] for k, c in enumerate(((1 - t) ** 3, 3 * t * (1 - t) ** 2, 3 * t * t * (1 - t), t ** 3)))
        y = sum(c * P[k][1] for k, c in enumerate(((1 - t) ** 3, 3 * t * (1 - t) ** 2, 3 * t * t * (1 - t), t ** 3)))
        pts.append((x, y, 8.5 * (1 - t) ** 0.8 + 1.2))
    nrm = []
    for i, (x, y, w) in enumerate(pts):
        x2, y2, _ = pts[min(i + 1, 30)]; x1, y1, _ = pts[max(i - 1, 0)]
        dx, dy = x2 - x1, y2 - y1; l = math.hypot(dx, dy) or 1
        nrm.append((-dy / l, dx / l))
    a = [(x + nx * w, y + ny * w) for (x, y, w), (nx, ny) in zip(pts, nrm)]
    b = [(x - nx * w, y - ny * w) for (x, y, w), (nx, ny) in zip(pts, nrm)]
    body = a + b[::-1]
    d.polygon(sc(body), fill=IVORY)
    d.polygon(sc(a + [(x + nx * w * 0.2, y + ny * w * 0.2) for (x, y, w), (nx, ny) in zip(pts, nrm)][::-1]), fill=IVORY2)
    d.line(sc([(x - nx * w * 0.5, y - ny * w * 0.5) for (x, y, w), (nx, ny) in list(zip(pts, nrm))[6:24]]), fill=IVORY3, width=int(1.8 * S), joint='curve')
    k = 6                                                                                       # tar-black where the tar held it
    d.polygon(sc(a[:k] + b[:k][::-1]), fill=TAR2)
    for j in (k, k + 2):
        d.line(sc([a[j], b[j + 1]]), fill=TAR2, width=int(1.5 * S))
    d.polygon(sc(body), outline=OL, width=int(2.6 * S))


tusk(-1)
tusk(1)
for x, y in ((30, 92), (98, 90), (64, 96)):                                                     # bubbles in the tar
    d.ellipse(sc([(x - 3, y - 2), (x + 3, y + 2)]), outline=TARSHINE, width=S)
save(im, 'TarTusks')
print('ok')
