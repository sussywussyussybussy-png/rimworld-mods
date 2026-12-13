# Round 252 of the perfect cesspit: the tar flats' drowned wood, three ways (Graphic_Random). 1x1.
#   PitchedSnag/PitchedSnagA.png  a tall dead tree, black and shining with pitch, its bare branches up, drips hanging.
#   PitchedSnag/PitchedSnagB.png  a snag snapped off at head height, a crow sitting on the break.
#   PitchedSnag/PitchedSnagC.png  a leaning snag, a pool of pitch fed from its drips, a beetle on the trunk.
#   python art_pitchedsnag.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'PitchedSnag')
S = 4
OL = (18, 14, 12, 255)
BARK, BARK2 = (58, 46, 40, 255), (40, 32, 28, 255)
GLOSS = (128, 138, 156, 255)
PITCH, PITCH2 = (26, 22, 22, 255), (92, 98, 116, 255)
SHADOW = (20, 14, 10, 90)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def limb(segs, rnd, x, y, ang, l, w, depth):
    x2, y2 = x + math.cos(math.radians(ang)) * l, y + math.sin(math.radians(ang)) * l
    segs.append(((x, y), (x2, y2), w))
    if depth == 0:
        return
    n = 2 if rnd.random() < 0.75 else 1
    for k in range(n):
        da = rnd.uniform(-48, -16) if k == 0 else rnd.uniform(16, 48)
        limb(segs, rnd, x2, y2, ang + da, l * rnd.uniform(0.55, 0.75), max(1.4, w * 0.6), depth - 1)


def draw_segs(d, segs):
    for (a, b, w) in segs:
        d.line(sc([a, b]), fill=OL, width=int((w + 2.4) * S))
    for (a, b, w) in segs:
        d.ellipse(sc([(a[0] - (w + 2.4) / 2, a[1] - (w + 2.4) / 2), (a[0] + (w + 2.4) / 2, a[1] + (w + 2.4) / 2)]), fill=OL)
    for (a, b, w) in segs:
        d.line(sc([a, b]), fill=BARK, width=int(w * S))
        d.ellipse(sc([(a[0] - w / 2, a[1] - w / 2), (a[0] + w / 2, a[1] + w / 2)]), fill=BARK)
    for (a, b, w) in segs:
        if w > 2.2:
            d.line(sc([(a[0] - w * 0.25, a[1]), (b[0] - w * 0.25, b[1])]), fill=GLOSS, width=int(max(1, w * 0.22) * S))


def drip(d, x, y, l):
    # a teardrop of pitch hanging from (x, y): a thin neck, then the round drop
    d.polygon(sc([(x - 1.6, y), (x + 1.6, y), (x + 2.4, y + l - 2), (x, y + l + 2.4), (x - 2.4, y + l - 2)]), fill=PITCH, outline=OL, width=S)
    d.ellipse(sc([(x - 0.9, y + l - 2.6), (x + 0.2, y + l - 1.2)]), fill=PITCH2)


def drip_on(d, segs, i, f, l):
    (a, b, w) = segs[i]
    x, y = a[0] + (b[0] - a[0]) * f, a[1] + (b[1] - a[1]) * f
    drip(d, x, y + w / 2 - 0.6, l)


def drop(d, x, y):
    d.ellipse(sc([(x - 1.6, y - 1.2), (x + 1.6, y + 2.2)]), fill=PITCH, outline=OL, width=S)
    d.polygon(sc([(x - 1, y - 0.6), (x + 1, y - 0.6), (x, y - 3.4)]), fill=PITCH, outline=OL)


def foot(d, x, y, r):
    d.ellipse(sc([(x - r - 4, y - 4), (x + r + 4, y + 6)]), fill=SHADOW)
    d.ellipse(sc([(x - r, y - 3), (x + r, y + 4)]), fill=PITCH, outline=OL, width=int(1.4 * S))
    d.arc(sc([(x - r + 3, y - 2), (x + r - 6, y + 2)]), 190, 300, fill=PITCH2, width=int(1.2 * S))


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    foot(d, 64, 112, 16)
    rnd = random.Random(5)
    segs = [((64, 112), (63, 60), 9)]
    # the roots splaying into the pitch
    for (rx, ry) in ((52, 114), (76, 115), (58, 117)):
        segs.append(((64, 108), (rx, ry), 4))
    limb(segs, rnd, 63, 62, -118, 26, 5.4, 2)
    limb(segs, rnd, 63, 66, -60, 28, 5.4, 2)
    segs.append(((63, 62), (64, 34), 5))
    draw_segs(d, segs)
    for (i, f, l) in ((4, 0.5, 7), (7, 0.6, 6), (1, 0.7, 5)):
        if i < len(segs): drip_on(d, segs, i, f, l)
    d.ellipse(sc([(60.6, 76), (65.4, 82)]), fill=PITCH, outline=OL, width=S)
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    foot(d, 60, 112, 15)
    segs = [((60, 112), (61, 52), 11), ((60, 108), (47, 115), 4), ((60, 108), (74, 116), 4), ((61, 74), (82, 62), 4)]
    draw_segs(d, segs)
    # the jagged break
    d.polygon(sc([(54.5, 53), (56, 44), (59, 50), (62, 42), (64, 49), (66.5, 53)]), fill=BARK, outline=OL, width=int(1.4 * S))
    d.line(sc([(57, 52), (63, 52)]), fill=(150, 120, 90, 255), width=int(1.2 * S))
    # the crow on the break
    C, C2 = (34, 34, 42, 255), (80, 86, 104, 255)
    d.polygon(sc([(52, 34), (60, 28), (70, 30), (75, 38), (66, 44), (54, 42)]), fill=C, outline=OL, width=int(1.4 * S))
    d.polygon(sc([(52, 34), (42, 38), (43, 41), (54, 40)]), fill=C, outline=OL, width=int(1.2 * S))
    d.ellipse(sc([(66, 22), (78, 33)]), fill=C, outline=OL, width=int(1.4 * S))
    d.polygon(sc([(77, 26), (85, 28.5), (77, 31)]), fill=(70, 66, 60, 255), outline=OL, width=S)
    d.ellipse(sc([(72, 25), (75, 28)]), fill=(240, 236, 220, 255))
    d.ellipse(sc([(73, 26), (74.4, 27.4)]), fill=OL)
    d.arc(sc([(56, 31), (70, 41)]), 200, 330, fill=C2, width=int(1.2 * S))
    for fx in (60, 65):
        d.line(sc([(fx, 43), (fx, 46)]), fill=OL, width=int(1.2 * S))
    drip_on(d, segs, 3, 0.85, 6)
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    foot(d, 50, 112, 12)
    # the pool its drips have made
    d.ellipse(sc([(76, 102), (106, 114)]), fill=PITCH, outline=OL, width=int(1.4 * S))
    d.arc(sc([(80, 104), (96, 110)]), 190, 300, fill=PITCH2, width=int(1.2 * S))
    rnd = random.Random(12)
    segs = [((50, 112), (74, 52), 8), ((50, 108), (38, 114), 4), ((50, 108), (60, 117), 3.4)]
    limb(segs, rnd, 74, 52, -50, 20, 4.4, 2)
    limb(segs, rnd, 66, 72, -150, 16, 3.6, 1)
    draw_segs(d, segs)
    drip_on(d, segs, 3, 0.55, 7)
    drip_on(d, segs, 0, 0.82, 6)
    drop(d, 89, 86)
    drop(d, 90, 96)
    # a beetle on the trunk
    d.ellipse(sc([(58, 82), (66, 92)]), fill=(70, 120, 90, 255), outline=OL, width=int(1.2 * S))
    d.line(sc([(62, 82), (62, 92)]), fill=OL, width=S)
    d.ellipse(sc([(60, 79), (64, 83)]), fill=OL)
    return im


save(a(), 'PitchedSnagA')
save(b(), 'PitchedSnagB')
save(c(), 'PitchedSnagC')
print('ok')
