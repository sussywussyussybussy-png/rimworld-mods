# Round 210 of the perfect cesspit: an ice fisher's hole for the brinicle field, and its night twin. 128x128 each, 1x1.
#   IceFishingHole.png     a round hole chopped through the ice at a brine pool's rim, chips round it, a short rod laid
#                          across it with its line down in the dark, a three-legged stool, and a bucket with ice in it.
#   IceFishingHoleLit.png  the same at night, a lantern stood on the ice by the stool.
#   python art_icefishing.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OL = (30, 30, 36, 255)
ICE, ICE2, ICE3 = (214, 234, 244, 255), (178, 210, 228, 255), (246, 252, 255, 255)
HOLE, HOLE2 = (22, 36, 52, 255), (40, 66, 88, 255)
WOOD, WOOD2 = (150, 108, 66, 255), (112, 78, 46, 255)
LINE = (220, 220, 210, 255)
IRON = (70, 72, 80, 255)
FLAME, FLAME2 = (255, 200, 90, 255), (255, 246, 210, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def blob(cx, cy, r, n, jit, seed):
    rnd = random.Random(seed)
    return [(cx + math.cos(2 * math.pi * i / n) * r * (1 + rnd.uniform(-jit, jit)),
             cy + math.sin(2 * math.pi * i / n) * r * 0.86 * (1 + rnd.uniform(-jit, jit))) for i in range(n)]


def lantern(d, x, y, w=11, h=15):
    d.rectangle(sc([(x - w / 2, y - h / 2), (x + w / 2, y + h / 2)]), fill=IRON, outline=OL, width=2 * S)
    d.rectangle(sc([(x - w / 2 + 2.6, y - h / 2 + 3), (x + w / 2 - 2.6, y + h / 2 - 3)]), fill=FLAME)
    d.ellipse(sc([(x - 2, y - 2), (x + 2, y + 3)]), fill=FLAME2)
    d.line(sc([(x - w / 2 - 1, y - h / 2), (x + w / 2 + 1, y - h / 2)]), fill=OL, width=int(2.4 * S))
    d.arc(sc([(x - 4, y - h / 2 - 6), (x + 4, y - h / 2 + 2)]), 180, 360, fill=OL, width=int(1.4 * S))


def piece(lit):
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    if lit:
        glow = Image.new('RGBA', im.size, (0, 0, 0, 0))
        ImageDraw.Draw(glow).ellipse(sc([(80 - 24, 42 - 22), (80 + 24, 42 + 26)]), fill=(255, 196, 110, 190))
        im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(9 * S)))
    d = ImageDraw.Draw(im)
    # the slab of rim ice the hole is cut in
    d.polygon(sc(blob(62, 66, 54, 22, 0.08, 3)), fill=ICE, outline=OL, width=int(2 * S))
    d.polygon(sc(blob(60, 72, 42, 18, 0.1, 5)), fill=ICE2)
    for (x0, y0, x1, y1) in ((14, 50, 30, 58), (92, 100, 108, 92), (40, 106, 56, 110)):
        d.line(sc([(x0, y0), (x1, y1)]), fill=ICE3, width=int(1.6 * S))
    # the hole, and the chips round it
    hx, hy, hr = 50, 66, 16
    d.polygon(sc(blob(hx, hy, hr + 3, 14, 0.12, 9)), fill=ICE3, outline=OL, width=int(1.6 * S))
    d.polygon(sc(blob(hx, hy, hr, 14, 0.1, 11)), fill=HOLE, outline=OL, width=int(2 * S))
    d.arc(sc([(hx - hr + 4, hy - hr + 4), (hx + hr - 4, hy + hr - 6)]), 200, 260, fill=HOLE2, width=int(2 * S))
    rnd = random.Random(7)
    for i in range(9):
        a = rnd.uniform(0, 2 * math.pi); rr = hr + rnd.uniform(6, 11)
        x, y = hx + math.cos(a) * rr, hy + math.sin(a) * rr * 0.86
        s = rnd.uniform(1.6, 2.8)
        d.polygon(sc([(x - s, y), (x, y - s), (x + s, y + s * 0.4)]), fill=ICE3, outline=OL, width=S)
    # the rod laid across the hole, the line down into it
    d.line(sc([(18, 98), (74, 44)]), fill=OL, width=int(4.4 * S))
    d.line(sc([(18, 98), (74, 44)]), fill=WOOD, width=int(2.4 * S))
    d.line(sc([(18, 98), (28, 88)]), fill=OL, width=int(5.6 * S))
    d.line(sc([(18, 98), (28, 88)]), fill=WOOD2, width=int(3.4 * S))
    d.line(sc([(74, 44), (54, 64)]), fill=LINE, width=int(1 * S))
    d.ellipse(sc([(51, 61), (57, 67)]), fill=(200, 60, 50, 255), outline=OL, width=S)
    # the three-legged stool, from above
    sx, sy = 96, 60
    for a in (90, 210, 330):
        r = math.radians(a)
        d.line(sc([(sx, sy), (sx + math.cos(r) * 16, sy + math.sin(r) * 14)]), fill=OL, width=int(3.6 * S))
        d.line(sc([(sx, sy), (sx + math.cos(r) * 16, sy + math.sin(r) * 14)]), fill=WOOD2, width=int(1.8 * S))
    d.ellipse(sc([(sx - 10, sy - 9), (sx + 10, sy + 9)]), fill=WOOD, outline=OL, width=int(2 * S))
    d.arc(sc([(sx - 7, sy - 6), (sx + 7, sy + 6)]), 200, 330, fill=WOOD2, width=int(1.4 * S))
    # the bucket, with ice in it and nothing else
    bx, by = 92, 96
    d.ellipse(sc([(bx - 11, by - 9), (bx + 11, by + 9)]), fill=WOOD2, outline=OL, width=int(2 * S))
    d.ellipse(sc([(bx - 8, by - 6.4), (bx + 8, by + 6.4)]), fill=ICE2, outline=OL, width=S)
    d.polygon(sc([(bx - 4, by - 1), (bx + 1, by - 4), (bx + 4, by + 2), (bx - 1, by + 4)]), fill=ICE3, outline=OL, width=S)
    d.arc(sc([(bx - 11, by - 13), (bx + 11, by + 5)]), 200, 340, fill=IRON, width=int(1.6 * S))
    if lit:
        # the lantern's light lying over the ice, the stool and the hole's rim
        glow = Image.new('RGBA', im.size, (0, 0, 0, 0))
        ImageDraw.Draw(glow).ellipse(sc([(80 - 30, 44 - 26), (80 + 30, 44 + 30)]), fill=(255, 190, 100, 120))
        glow = glow.filter(ImageFilter.GaussianBlur(8 * S))
        a = im.split()[3]
        lit_layer = Image.new('RGBA', im.size, (0, 0, 0, 0))
        lit_layer.paste(glow, (0, 0), a)
        im.alpha_composite(lit_layer)
        d = ImageDraw.Draw(im)
        lantern(d, 80, 40)
    return im


save(piece(False), 'IceFishingHole')
save(piece(True), 'IceFishingHoleLit')
print('ok')
