# Round 344 of the perfect cesspit: the drowned clockworks' fallen parts (Graphic_Random, 128x128 each).
#   ShearedTeeth/ShearedTeeth{A,B,C}.png  brass teeth sheared off the great wheels, lying where they fell, oil under them.
#   FallenJewel/FallenJewel{A,B,C}.png    a jewel bearing as big as a fist, fallen out of a plate, in its brass setting.
#   WindingKey/WindingKey{A,B}.png        the clock's winding crank, as long as a cart, laid down by the spring room (3x1).
#   python art_clockparts.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

ROOT = sys.argv[1]
S = 4
OL = (34, 26, 20, 255)
BR, BRH, BRD = (200, 156, 70, 255), (240, 208, 124, 255), (142, 104, 42, 255)
IR, IRH, IRD = (112, 118, 128, 255), (160, 166, 176, 255), (72, 76, 84, 255)
RU, RUH, RUD = (190, 32, 54, 255), (246, 120, 140, 255), (118, 16, 34, 255)
WOOD, WOODH = (120, 78, 44, 255), (160, 110, 64, 255)
OIL = (24, 20, 14, 110)
SH = (0, 0, 0, 46)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def save(im, folder, name):
    os.makedirs(os.path.join(ROOT, folder), exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(ROOT, folder, name + '.png'))


def blot(im, x, y, rx, ry, col=OIL):
    o = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ImageDraw.Draw(o).ellipse(sc([(x - rx, y - ry), (x + rx, y + ry)]), fill=col)
    im.alpha_composite(o.filter(ImageFilter.GaussianBlur(2 * S)))
    return ImageDraw.Draw(im)


def rot(pts, cx, cy, a):
    c, s = math.cos(a), math.sin(a)
    return [(cx + (x - cx) * c - (y - cy) * s, cy + (x - cx) * s + (y - cy) * c) for x, y in pts]


def tooth(d, x, y, a, w=22, h=25):
    # one wheel tooth: a trapezoid, its sheared root a ragged edge
    pts = [(x - w / 2, y + h / 2), (x - w / 3.2, y - h / 2), (x + w / 3.2, y - h / 2), (x + w / 2, y + h / 2)]
    pts = rot(pts, x, y, a)
    d.polygon(sc([(px + 1.5, py + 2) for px, py in pts]), fill=SH)
    d.polygon(sc(pts), fill=BR, outline=OL, width=int(1.6 * S))
    hl = rot([(x - w / 3.6, y - h / 2 + 2), (x + w / 4, y - h / 2 + 2), (x + w / 4.5, y - h / 2 + 4.5), (x - w / 4, y - h / 2 + 4.5)], x, y, a)
    d.polygon(sc(hl), fill=BRH)
    rag = rot([(x - w / 2, y + h / 2), (x - w / 4, y + h / 2 - 2.2), (x, y + h / 2), (x + w / 4, y + h / 2 - 2), (x + w / 2, y + h / 2)], x, y, a)
    d.line(sc(rag), fill=BRD, width=int(1.6 * S))


def rimpiece(d, cx, cy, r0, r1, a0, a1, teeth):
    # a piece of a wheel's rim, an arc of brass with teeth still on its outer edge
    n = 24
    outer = [(cx + math.cos(a0 + (a1 - a0) * k / n) * r1, cy + math.sin(a0 + (a1 - a0) * k / n) * r1) for k in range(n + 1)]
    inner = [(cx + math.cos(a1 - (a1 - a0) * k / n) * r0, cy + math.sin(a1 - (a1 - a0) * k / n) * r0) for k in range(n + 1)]
    for k in range(teeth):
        a = a0 + (a1 - a0) * (k + 0.5) / teeth
        tx, ty = cx + math.cos(a) * (r1 + 6.5), cy + math.sin(a) * (r1 + 6.5)
        tooth(d, tx, ty, a + math.pi / 2, 16, 15)
    d.polygon(sc([(x + 1.5, y + 2) for x, y in outer + inner]), fill=SH)
    d.polygon(sc(outer + inner), fill=BR, outline=OL)
    d.line(sc(outer + inner + [outer[0]]), fill=OL, width=int(1.8 * S))
    mid = [(cx + math.cos(a0 + (a1 - a0) * k / n) * (r1 - 2.4), cy + math.sin(a0 + (a1 - a0) * k / n) * (r1 - 2.4)) for k in range(2, n - 1)]
    d.line(sc(mid), fill=BRH, width=int(1.4 * S))


def screw(d, x, y, r=4):
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=IR, outline=OL, width=int(1.2 * S))
    d.line(sc([(x - r * 0.7, y - r * 0.2), (x + r * 0.7, y + r * 0.2)]), fill=IRD, width=int(1.2 * S))


def shearedteeth():
    rnd = random.Random(344)
    im, d = new()
    d = blot(im, 64, 70, 30, 14)
    for (x, y, a) in ((34, 56, 0.4), (66, 44, -0.9), (94, 70, 2.2), (54, 86, 1.3)):
        tooth(d, x, y, a)
    for k in range(8):
        x, y = rnd.uniform(30, 98), rnd.uniform(52, 92)
        d.ellipse(sc([(x - 1, y - 0.8), (x + 1, y + 0.8)]), fill=BRH)
    save(im, 'ShearedTeeth', 'ShearedTeethA')
    im, d = new()
    d = blot(im, 62, 78, 34, 12)
    rimpiece(d, 64, 160, 74, 90, math.radians(-128), math.radians(-52), 4)
    tooth(d, 100, 94, 1.8)
    save(im, 'ShearedTeeth', 'ShearedTeethB')
    im, d = new()
    d = blot(im, 60, 74, 26, 12)
    for (x, y, a) in ((42, 64, -0.3), (82, 58, 0.8), (70, 90, -1.9)):
        tooth(d, x, y, a)
    screw(d, 30, 92, 6)
    for k in range(10):
        x, y = rnd.uniform(36, 92), rnd.uniform(56, 90)
        d.line(sc([(x, y), (x + rnd.uniform(-2, 2), y + rnd.uniform(-1.4, 1.4))]), fill=BRH, width=S)
    save(im, 'ShearedTeeth', 'ShearedTeethC')


def chaton(d, x, y, r, jewel=True):
    # a jewel's brass setting: a ring with two screw lugs, and the ruby in it, faceted
    d.ellipse(sc([(x - r - 1 + 1.5, y - r * 0.8 - 1 + 2), (x + r + 1 + 1.5, y + r * 0.8 + 1 + 2)]), fill=SH)
    for s in (-1, 1):
        lx = x + s * (r + 5)
        d.ellipse(sc([(lx - 5, y - 4), (lx + 5, y + 4)]), fill=BR, outline=OL, width=int(1.4 * S))
        screw(d, lx, y, 2.4)
    d.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=BR, outline=OL, width=int(1.8 * S))
    d.arc(sc([(x - r + 1.5, y - r * 0.8 + 1.2), (x + r - 1.5, y + r * 0.8 - 1.2)]), 190, 300, fill=BRH, width=int(1.4 * S))
    ri = r * 0.62
    if jewel: ruby(d, x, y, ri)
    else: d.ellipse(sc([(x - ri, y - ri * 0.8), (x + ri, y + ri * 0.8)]), fill=(52, 40, 30, 255), outline=OL, width=S)


def ruby(d, x, y, r):
    pts = [(x + math.cos(k * math.pi / 4 + 0.39) * r, y + math.sin(k * math.pi / 4 + 0.39) * r * 0.82) for k in range(8)]
    d.polygon(sc(pts), fill=RU, outline=OL)
    d.line(sc(pts + [pts[0]]), fill=OL, width=int(1.4 * S))
    tbl = [(x + math.cos(k * math.pi / 4 + 0.39) * r * 0.5, y + math.sin(k * math.pi / 4 + 0.39) * r * 0.41) for k in range(8)]
    d.polygon(sc(tbl), fill=RUD)
    for k in range(8):
        d.line(sc([pts[k], tbl[k]]), fill=RUD, width=S)
    d.polygon(sc([tbl[4], tbl[5], tbl[6], pts[6], pts[5], pts[4]]), fill=RUH)
    d.ellipse(sc([(x - r * 0.45 - 1.4, y - r * 0.38 - 1.4), (x - r * 0.45 + 1.4, y - r * 0.38 + 1.4)]), fill=(255, 236, 240, 255))


def fallenjewel():
    im, d = new()
    d = blot(im, 64, 72, 36, 18)
    chaton(d, 64, 66, 24)
    save(im, 'FallenJewel', 'FallenJewelA')
    im, d = new()
    d = blot(im, 60, 74, 32, 13)
    chaton(d, 48, 64, 21, jewel=False)
    ruby(d, 92, 84, 13)
    save(im, 'FallenJewel', 'FallenJewelB')
    im, d = new()
    d = blot(im, 64, 74, 30, 13)
    ruby(d, 42, 72, 14)
    ruby(d, 74, 86, 10)
    # the pivot it held, a bent steel pin
    d.line(sc([(62, 58), (84, 60), (98, 52)]), fill=OL, width=int(7 * S), joint='curve')
    d.line(sc([(62, 58), (84, 60), (98, 52)]), fill=IRH, width=int(4 * S), joint='curve')
    save(im, 'FallenJewel', 'FallenJewelC')


def windingkey():
    for name, flip in (('WindingKeyA', False), ('WindingKeyB', True)):
        im, d = new()
        y = 64
        d = blot(im, 64, y + 4, 60, 9, (0, 0, 0, 40))
        # the socket: a heavy square-bored iron collar at one end
        d.rounded_rectangle(sc([(4, y - 12), (26, y + 12)]), 3 * S, fill=IR, outline=OL, width=int(2 * S))
        d.rectangle(sc([(9, y - 5.5), (20, y + 5.5)]), fill=IRD, outline=OL, width=S)
        d.line(sc([(7, y - 9), (23, y - 9)]), fill=IRH, width=int(1.6 * S))
        # the shaft
        d.rectangle(sc([(26, y - 5), (96, y + 5)]), fill=IR, outline=OL, width=int(2 * S))
        d.line(sc([(28, y - 2.4), (94, y - 2.4)]), fill=IRH, width=int(1.6 * S))
        for x in (44, 70):
            d.rectangle(sc([(x, y - 7), (x + 5, y + 7)]), fill=BR, outline=OL, width=int(1.4 * S))     # brass bands
        # the crank arm and its wooden grip
        d.rectangle(sc([(94, y - 22), (104, y + 6)]), fill=IR, outline=OL, width=int(2 * S))
        d.ellipse(sc([(92, y - 4), (106, y + 9)]), fill=IR, outline=OL, width=int(1.6 * S))
        d.rounded_rectangle(sc([(102, y - 27), (124, y - 17)]), 4 * S, fill=WOOD, outline=OL, width=int(2 * S))
        d.line(sc([(106, y - 24.5), (120, y - 24.5)]), fill=WOODH, width=int(1.6 * S))
        if flip: im = im.transpose(Image.FLIP_LEFT_RIGHT)
        save(im, 'WindingKey', name)


shearedteeth()
fallenjewel()
windingkey()
print('ok')
