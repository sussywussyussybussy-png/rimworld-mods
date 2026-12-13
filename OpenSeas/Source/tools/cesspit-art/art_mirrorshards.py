# Round 261 of the perfect cesspit: the mirror floor's spoiled cuts, three ways (Graphic_Random). 1x1.
#   MirrorShards/MirrorShardsA.png  a heap of broken mirror on the glass sand, each shard showing a scrap of the dark above.
#   MirrorShards/MirrorShardsB.png  a whole slab cracked across, lying where it was dropped, and a few shards beside it.
#   MirrorShards/MirrorShardsC.png  a smaller heap with a worn-out chisel thrown on it.
#   python art_mirrorshards.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'MirrorShards')
S = 4
OL = (26, 28, 36, 255)
FACE, FACE2, FACE3 = (120, 140, 168, 255), (70, 84, 110, 255), (226, 236, 248, 255)
BACK = (150, 150, 156, 255)
SHADOW = (20, 20, 24, 80)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def shard(d, rnd, x, y, r, back=False):
    n = rnd.choice((3, 4))
    import math
    a0 = rnd.uniform(0, 6.28)
    pts = []
    for k in range(n):
        a = a0 + k * 6.28 / n + rnd.uniform(-0.4, 0.4)
        rr = r * rnd.uniform(0.6, 1.1)
        pts.append((x + math.cos(a) * rr, y + math.sin(a) * rr * 0.7))
    d.polygon(sc(pts), fill=BACK if back else FACE, outline=OL, width=int(1.4 * S))
    if not back:
        # the dark of the water above in it, and a bright glint
        d.polygon(sc([pts[0], pts[1], ((pts[0][0] + pts[1][0]) / 2 + (x - pts[0][0]) * 0.4, (pts[0][1] + pts[1][1]) / 2 + (y - pts[0][1]) * 0.4)]), fill=FACE2)
        d.line(sc([(x - r * 0.3, y - r * 0.1), (x + r * 0.1, y - r * 0.35)]), fill=FACE3, width=int(1.4 * S))


def heap(d, rnd, x, y, w, n):
    d.ellipse(sc([(x - w - 4, y - w * 0.4), (x + w + 4, y + w * 0.5)]), fill=SHADOW)
    pts = [(x + rnd.uniform(-w, w) * (1 - k / (n * 1.6)), y - k * 0.9 + rnd.uniform(-w * 0.3, w * 0.3)) for k in range(n)]
    for k, (px, py) in enumerate(pts):
        shard(d, rnd, px, py, rnd.uniform(8, 13), back=rnd.random() < 0.25)


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    heap(d, random.Random(3), 64, 88, 36, 22)
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(16, 84), (112, 108)]), fill=SHADOW)
    # the slab lying flat, cracked across
    slab = [(22, 74), (88, 64), (106, 88), (38, 100)]
    d.polygon(sc([(38, 100), (106, 88), (106, 94), (38, 106)]), fill=BACK, outline=OL, width=int(1.6 * S))
    d.polygon(sc(slab), fill=FACE, outline=OL, width=int(2 * S))
    d.polygon(sc([(22, 74), (88, 64), (60, 72)]), fill=FACE2)
    d.line(sc([(46, 70), (58, 80), (54, 88), (66, 96)]), fill=OL, width=int(1.8 * S))
    d.line(sc([(58, 80), (78, 78)]), fill=OL, width=int(1.4 * S))
    d.line(sc([(30, 80), (44, 74)]), fill=FACE3, width=int(1.6 * S))
    d.line(sc([(76, 86), (94, 80)]), fill=FACE3, width=int(1.4 * S))
    rnd = random.Random(8)
    for (x, y) in ((104, 102), (112, 96), (18, 100)):
        shard(d, rnd, x, y, 5)
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    heap(d, random.Random(12), 60, 92, 28, 14)
    # the worn-out chisel thrown on top
    d.line(sc([(34, 70), (80, 82)]), fill=OL, width=int(5.6 * S))
    d.line(sc([(34, 70), (58, 76)]), fill=(150, 108, 64, 255), width=int(3.4 * S))
    d.line(sc([(58, 76), (80, 82)]), fill=(150, 156, 166, 255), width=int(2.8 * S))
    d.polygon(sc([(78, 79), (86, 82), (79, 85)]), fill=(150, 156, 166, 255), outline=OL, width=S)
    return im


save(a(), 'MirrorShardsA')
save(b(), 'MirrorShardsB')
save(c(), 'MirrorShardsC')
print('ok')
