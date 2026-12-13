# Round 352 of the perfect cesspit: the open eye's floaters and tear beads (Graphic_Random, 128x128).
#   EyeFloaters/EyeFloaters{A,B,C}.png  the floaters drifting over the white and the iris: pale see-through threads
#                                       knotted with little rings and beads, like the ones you see when you look at a sky.
#   TearBeads/TearBeads{A,B,C}.png      beads of tear standing along the inside of the lower lid, clear, each with the
#                                       light caught in it and the white seen bent through it.
#   python art_eyefloaters.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

ROOT = sys.argv[1]
S = 4


def save(im, folder, name):
    os.makedirs(os.path.join(ROOT, folder), exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(ROOT, folder, name + '.png'))


def thread(d, pts, w=2.2):
    d.line([(x * S, y * S) for x, y in pts], fill=(120, 120, 130, 70), width=int((w + 2) * S), joint='curve')
    d.line([(x * S, y * S) for x, y in pts], fill=(236, 236, 240, 120), width=int(w * S), joint='curve')


def ring(d, x, y, r):
    d.ellipse([((x - r) * S), ((y - r) * S), ((x + r) * S), ((y + r) * S)], outline=(110, 110, 120, 90), width=int(2.4 * S))
    d.ellipse([((x - r) * S), ((y - r) * S), ((x + r) * S), ((y + r) * S)], outline=(240, 240, 244, 130), width=int(1.2 * S))


def bead(d, x, y, r):
    d.ellipse([((x - r) * S), ((y - r) * S), ((x + r) * S), ((y + r) * S)], fill=(214, 214, 222, 110), outline=(110, 110, 120, 110), width=S)


def squiggle(rnd, x, y, n, step, h):
    pts = [(x, y)]
    for i in range(n):
        h += rnd.uniform(-0.7, 0.7)
        x += math.cos(h) * step; y += math.sin(h) * step
        x = min(118, max(10, x)); y = min(118, max(10, y))
        pts.append((x, y))
    return pts


def floaters(name, seed, threads, rings, beads):
    rnd = random.Random(seed)
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    for t in range(threads):
        pts = squiggle(rnd, rnd.uniform(30, 98), rnd.uniform(30, 98), rnd.randint(8, 14), 5, rnd.uniform(0, 6.3))
        thread(d, pts, rnd.uniform(1.6, 2.6))
        for (x, y) in pts[::4]: bead(d, x, y, rnd.uniform(1.6, 2.8))
    for i in range(rings): ring(d, rnd.uniform(28, 100), rnd.uniform(28, 100), rnd.uniform(4, 8))
    for i in range(beads): bead(d, rnd.uniform(24, 104), rnd.uniform(24, 104), rnd.uniform(1.5, 3.5))
    im = im.filter(ImageFilter.GaussianBlur(0.8 * S))
    save(im, 'EyeFloaters', name)


floaters('EyeFloatersA', 4, 2, 1, 4)
floaters('EyeFloatersB', 9, 1, 3, 6)
floaters('EyeFloatersC', 17, 3, 0, 2)


def tear(d, x, y, r):
    # its shadow, the clear bead, the white seen bent through it, the light caught on it
    d.ellipse([((x - r + 1.5) * S), ((y - r * 0.85 + 2.5) * S), ((x + r + 1.5) * S), ((y + r * 0.85 + 2.5) * S)], fill=(60, 50, 60, 50))
    d.ellipse([((x - r) * S), ((y - r * 0.85) * S), ((x + r) * S), ((y + r * 0.85) * S)], fill=(200, 214, 228, 120), outline=(150, 160, 178, 200), width=int(1.4 * S))
    d.ellipse([((x - r * 0.6) * S), ((y + r * 0.1) * S), ((x + r * 0.7) * S), ((y + r * 0.7) * S)], fill=(246, 248, 252, 110))
    d.ellipse([((x - r * 0.55) * S), ((y - r * 0.6) * S), ((x - r * 0.1) * S), ((y - r * 0.25) * S)], fill=(255, 255, 255, 235))


for name, spec in (('TearBeadsA', [(46, 62, 14), (80, 70, 9), (98, 54, 5)]),
                   ('TearBeadsB', [(62, 64, 20)]),
                   ('TearBeadsC', [(34, 56, 7), (58, 66, 11), (86, 60, 8), (102, 72, 4)])):
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    for (x, y, r) in spec: tear(d, x, y, r)
    save(im, 'TearBeads', name)
print('ok')
