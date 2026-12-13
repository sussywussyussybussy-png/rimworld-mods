# Round 284 of the perfect cesspit: the sounders' leads, let down one false hole and come back up out of the dark water
# of another, three ways (Graphic_Random). 1x1.
#   RisenLead/RisenLeadA.png  one lead lying on its side, its line cut short, the tallow in its foot still clean: no bottom.
#   RisenLead/RisenLeadB.png  two leads in a tangle of marked line, leather, white calico and red bunting at the marks.
#   RisenLead/RisenLeadC.png  a lead stood on its foot in a coil of line, wet, a puddle of the dark water round it.
#   python art_risenlead.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'RisenLead')
S = 4
OL = (24, 24, 30, 255)
LEAD, LEAD2, LEAD3 = (128, 132, 142, 255), (92, 96, 108, 255), (176, 180, 190, 255)
TALLOW, TALLOW2 = (240, 232, 204, 255), (214, 202, 168, 255)
LINE, LINE2 = (196, 172, 120, 255), (150, 126, 82, 255)
LEATHER, CALICO, BUNTING, BLUE = (110, 70, 44, 255), (240, 238, 230, 255), (196, 50, 44, 255), (54, 70, 120, 255)
WET = (40, 44, 58, 110)
SHADOW = (10, 10, 16, 70)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def lead_side(d, x, y, a, l=40, w=12):
    # a sounding lead lying on its side: a long tapering bar, the eye at its narrow head, the armed hollow at its foot
    ca, sa = math.cos(a), math.sin(a)
    px, py = -sa, ca
    head, foot = (x - ca * l / 2, y - sa * l / 2), (x + ca * l / 2, y + sa * l / 2)
    d.polygon(sc([(head[0] + px * w * 0.3 + 3, head[1] + py * w * 0.3 + 5), (foot[0] + px * w * 0.5 + 3, foot[1] + py * w * 0.5 + 5),
                  (foot[0] - px * w * 0.5 + 3, foot[1] - py * w * 0.5 + 5), (head[0] - px * w * 0.3 + 3, head[1] - py * w * 0.3 + 5)]), fill=SHADOW)
    body = [(head[0] + px * w * 0.3, head[1] + py * w * 0.3), (foot[0] + px * w * 0.5, foot[1] + py * w * 0.5),
            (foot[0] - px * w * 0.5, foot[1] - py * w * 0.5), (head[0] - px * w * 0.3, head[1] - py * w * 0.3)]
    d.polygon(sc(body), fill=LEAD, outline=OL, width=int(1.8 * S))
    d.line(sc([(head[0] + px * w * 0.12, head[1] + py * w * 0.12), (foot[0] + px * w * 0.25, foot[1] + py * w * 0.25)]), fill=LEAD3, width=int(2 * S))
    d.line(sc([(head[0] - px * w * 0.2, head[1] - py * w * 0.2), (foot[0] - px * w * 0.36, foot[1] - py * w * 0.36)]), fill=LEAD2, width=int(1.6 * S))
    # the foot, end on: the hollow packed with tallow
    d.ellipse(sc([(foot[0] - w * 0.55, foot[1] - w * 0.55), (foot[0] + w * 0.55, foot[1] + w * 0.55)]), fill=LEAD2, outline=OL, width=int(1.6 * S))
    d.ellipse(sc([(foot[0] - w * 0.36, foot[1] - w * 0.36), (foot[0] + w * 0.36, foot[1] + w * 0.36)]), fill=TALLOW, outline=OL, width=int(1 * S))
    d.ellipse(sc([(foot[0] - w * 0.16, foot[1] - w * 0.24), (foot[0] + w * 0.06, foot[1] - w * 0.04)]), fill=(255, 252, 236, 255))
    # the eye at its head
    ex, ey = head[0] - ca * 4, head[1] - sa * 4
    d.ellipse(sc([(ex - 4, ey - 4), (ex + 4, ey + 4)]), outline=OL, width=int(3.4 * S))
    d.ellipse(sc([(ex - 4, ey - 4), (ex + 4, ey + 4)]), outline=LEAD, width=int(1.6 * S))
    return (ex - ca * 4, ey - sa * 4)


def rope(d, pts, w=3.2):
    d.line(sc(pts), fill=OL, width=int((w + 2) * S), joint='curve')
    d.line(sc(pts), fill=LINE, width=int(w * S), joint='curve')
    for i in range(0, len(pts) - 1, 2):
        (x0, y0), (x1, y1) = pts[i], pts[i + 1]
        d.line(sc([(x0, y0), ((x0 + x1) / 2, (y0 + y1) / 2)]), fill=LINE2, width=int(1 * S))


def mark(d, x, y, col):
    d.rectangle(sc([(x - 3, y - 3), (x + 3, y + 3)]), fill=col, outline=OL, width=int(1 * S))


def a():
    im, d = new()
    d.ellipse(sc([(20, 50), (110, 96)]), fill=WET)
    eye = lead_side(d, 72, 72, math.radians(-12), 58, 18)
    pts = [eye, (36, 74), (26, 62), (20, 50), (26, 40)]
    rope(d, pts)
    # the cut end, frayed
    for k in (-3, 0, 3):
        d.line(sc([(26, 40), (24 + k, 32)]), fill=LINE2, width=int(1.2 * S))
    mark(d, 22, 56, LEATHER)
    return im


def b():
    im, d = new()
    t = [(16 + k * 4, 64 + 18 * math.sin(k * 0.9)) for k in range(25)]
    rope(d, t)
    t2 = [(40 + 30 * math.cos(k * 0.5), 70 + 20 * math.sin(k * 0.5)) for k in range(14)]
    rope(d, t2)
    for (x, y), col in zip((t[3], t[9], t[15], t[21], t2[5], t2[10]), (LEATHER, CALICO, BUNTING, BLUE, CALICO, LEATHER)):
        mark(d, x, y, col)
    lead_side(d, 50, 34, math.radians(18), 44, 14)
    lead_side(d, 84, 96, math.radians(-30), 42, 14)
    return im


def c():
    im, d = new()
    d.ellipse(sc([(18, 62), (112, 112)]), fill=WET)
    # the coil of line round its foot
    for k, r in enumerate((30, 25, 20)):
        d.ellipse(sc([(64 - r, 88 - r * 0.45), (64 + r, 88 + r * 0.45)]), outline=OL, width=int(5 * S))
        d.ellipse(sc([(64 - r, 88 - r * 0.45), (64 + r, 88 + r * 0.45)]), outline=LINE if k != 1 else LINE2, width=int(3 * S))
    mark(d, 36, 84, BUNTING); mark(d, 92, 92, CALICO)
    # the lead stood up on its foot, seen from a little above: a tall taper, the eye on top
    d.polygon(sc([(56, 88), (72, 88), (68, 30), (60, 30)]), fill=LEAD, outline=OL, width=int(1.8 * S))
    d.line(sc([(60, 84), (62, 34)]), fill=LEAD3, width=int(2 * S))
    d.line(sc([(69, 84), (66, 34)]), fill=LEAD2, width=int(1.6 * S))
    d.ellipse(sc([(55, 84), (73, 92)]), fill=LEAD2, outline=OL, width=int(1.4 * S))
    d.ellipse(sc([(59, 22), (69, 32)]), outline=OL, width=int(3.4 * S))
    d.ellipse(sc([(59, 22), (69, 32)]), outline=LEAD, width=int(1.6 * S))
    rope(d, [(64, 24), (74, 18), (86, 26), (90, 44), (86, 66), (84, 78)])
    # drops running off it
    for (x, y) in ((58, 50), (70, 62), (63, 72)):
        d.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=(220, 226, 236, 255))
    return im


save(a(), 'RisenLeadA')
save(b(), 'RisenLeadB')
save(c(), 'RisenLeadC')
print('ok')
