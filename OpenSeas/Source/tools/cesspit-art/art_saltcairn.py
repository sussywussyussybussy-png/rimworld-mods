# Round 350 of the perfect cesspit: the salt cairns on the brinicle field's roads (Graphic_Random, 128x128).
#   SaltCairn/SaltCairn{A,B,C}.png  blocks of salt cut from the flat and piled in a cairn, a flagged cane stuck in the top;
#   one with a tin box of notes wedged at its foot; one half tumbled, its cane leaning.
#   python art_saltcairn.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

ROOT = sys.argv[1]
S = 4
OL = (40, 38, 40, 255)
SALT, SALTS, SALTH = (236, 234, 226, 255), (196, 194, 186, 255), (252, 252, 248, 255)
CANE, FLAG = (196, 168, 96, 255), (34, 32, 36, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def save(im, name):
    os.makedirs(os.path.join(ROOT, 'SaltCairn'), exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(ROOT, 'SaltCairn', name + '.png'))


def block(d, x, y, w, h):
    d.rectangle(sc([(x - w / 2, y - h / 2 + 3), (x + w / 2, y + h / 2 + 3)]), fill=SALTS, outline=OL, width=int(1.4 * S))   # its face
    d.rectangle(sc([(x - w / 2, y - h / 2), (x + w / 2, y + h / 2)]), fill=SALT, outline=OL, width=int(1.4 * S))           # its top
    d.line(sc([(x - w / 2 + 2, y - h / 2 + 2), (x + w / 2 - 3, y - h / 2 + 2)]), fill=SALTH, width=S)


def cairn(d, cx, cy, tiers, rnd, tumble=0):
    d.ellipse(sc([(cx - 30 + 4, cy - 16 + 8), (cx + 30 + 4, cy + 22 + 8)]), fill=(0, 0, 0, 40))
    for t, n in enumerate(tiers):
        y = cy + 10 - t * 11
        for k in range(n):
            x = cx + (k - (n - 1) / 2) * 15 + rnd.uniform(-1.5, 1.5)
            block(d, x, y + rnd.uniform(-1, 1), 14, 10)
    if tumble:
        for (x, y) in ((cx + 30, cy + 22), (cx + 18, cy + 30)):
            block(d, x, y, 14, 10)


def cane(d, x0, y0, x1, y1, flag):
    d.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=int(4 * S))
    d.line(sc([(x0, y0), (x1, y1)]), fill=CANE, width=int(2.2 * S))
    poly = [(x1 + px, y1 + py) for px, py in flag]
    d.polygon(sc(poly), fill=FLAG, outline=OL)


rnd = random.Random(5)
im, d = new()
cairn(d, 62, 74, [4, 3, 2], rnd)
cane(d, 62, 54, 64, 16, [(0, 0), (20, 4), (16, 8), (22, 12), (0, 14)])
save(im, 'SaltCairnA')
im, d = new()
cairn(d, 62, 72, [4, 3, 2, 1], rnd)
cane(d, 62, 44, 62, 12, [(0, 0), (18, 5), (0, 12)])
d.rectangle(sc([(84, 96), (100, 106)]), fill=(178, 52, 44, 255), outline=OL, width=int(1.4 * S))   # the tin box of notes
d.rectangle(sc([(84, 96), (100, 99)]), fill=(214, 200, 120, 255))
save(im, 'SaltCairnB')
im, d = new()
cairn(d, 56, 72, [4, 2], rnd, tumble=1)
cane(d, 56, 62, 88, 30, [(0, 0), (10, 8), (4, 12)])
save(im, 'SaltCairnC')
print('ok')
