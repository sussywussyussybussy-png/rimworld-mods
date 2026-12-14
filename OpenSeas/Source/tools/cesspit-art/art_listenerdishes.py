# The Listener's two dishes (Design/PitLeviathans.md). 128x128, in the cooking art's manner: thick dark outlines,
# flat colour with a highlight.
#   Cooking/SignatureListener.png   listener ika-somen: a grey stoneware bowl shaped like a crater, its rim raised and
#                                   pitted, piled with the Listener's white flesh cut into threads as fine as noodles, a
#                                   raw yolk in the middle for the moon, a scatter of black sesame, a little cup of dashi
#   Cooking/SignatureEarCrisp.png   the ear crisp: a fan of the Listener's ear fried into a pink translucent crisp as big as
#                                   a hand fan, its veins showing through, blistered, dusted with sea salt, standing in a
#                                   slot of a little black lacquer stand
#   python art_listenerdishes.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

T = sys.argv[1]
S = 4
OL = (26, 22, 24, 255)
CRATER, CRATERD, CRATERL = (132, 130, 134, 255), (92, 90, 96, 255), (178, 176, 178, 255)
NOODLE, NOODLED = (246, 244, 238, 255), (214, 210, 200, 255)
YOLK, YOLKH = (250, 170, 40, 255), (255, 226, 140, 255)
CRISP, CRISPD, CRISPV = (242, 176, 178, 235), (214, 130, 140, 255), (190, 90, 110, 255)
LACQ, LACQL = (34, 28, 30, 255), (90, 70, 72, 255)
SALT = (250, 250, 246, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def shadow(im, box):
    sh = new(); ImageDraw.Draw(sh).ellipse(sc(box), fill=(0, 0, 0, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))


def somen():
    rnd = random.Random(941)
    im = new(); shadow(im, [(14, 92), (114, 122)])
    d = ImageDraw.Draw(im)
    # the crater bowl: a wide raised rim, pitted, grey stoneware
    d.ellipse(sc([(10, 26), (118, 112)]), fill=CRATER, outline=OL, width=int(2 * S))
    for _ in range(16):
        a = rnd.uniform(0, 2 * math.pi); r = rnd.uniform(0.86, 0.96)
        x, y = 64 + math.cos(a) * 52 * r, 69 + math.sin(a) * 41 * r
        rr = rnd.uniform(1.6, 3)
        d.ellipse(sc([(x - rr, y - rr * 0.8), (x + rr, y + rr * 0.8)]), fill=CRATERD)
        d.arc(sc([(x - rr, y - rr * 0.8), (x + rr, y + rr * 0.8)]), 200, 340, fill=CRATERL, width=int(0.8 * S))
    d.ellipse(sc([(22, 36), (106, 102)]), fill=CRATERD, outline=OL, width=int(1.4 * S))
    # the threads of white flesh, heaped in loose loops on a mound of them
    d.ellipse(sc([(30, 44), (98, 94)]), fill=NOODLED, outline=OL, width=int(1 * S))
    for k in range(220):
        a = rnd.uniform(0, 2 * math.pi); r = 28 * math.sqrt(rnd.uniform(0, 1))
        x, y = 64 + math.cos(a) * r, 69 + math.sin(a) * r * 0.72
        b = rnd.uniform(0, math.pi); L = rnd.uniform(8, 16)
        pts = [(x - math.cos(b) * L / 2, y - math.sin(b) * L / 2 * 0.7), (x + rnd.uniform(-3, 3), y + rnd.uniform(-3, 3)), (x + math.cos(b) * L / 2, y + math.sin(b) * L / 2 * 0.7)]
        d.line(sc(pts), fill=NOODLED, width=int(2.4 * S), joint='curve')
        d.line(sc(pts), fill=NOODLE, width=int(1.4 * S), joint='curve')
    # the yolk for the moon, and black sesame
    d.ellipse(sc([(54, 56), (74, 74)]), fill=YOLK, outline=OL, width=int(1.4 * S))
    d.ellipse(sc([(58, 59), (65, 65)]), fill=YOLKH)
    for _ in range(16):
        x, y = 64 + rnd.uniform(-26, 26), 68 + rnd.uniform(-18, 18)
        d.ellipse(sc([(x - 0.9, y - 0.5), (x + 0.9, y + 0.5)]), fill=(20, 18, 18, 255))
    # the cup of dashi
    d.ellipse(sc([(92, 92), (122, 116)]), fill=(60, 50, 44, 255), outline=OL, width=int(1.6 * S))
    d.ellipse(sc([(96, 95), (118, 108)]), fill=(176, 120, 60, 255))
    d.arc(sc([(96, 95), (118, 108)]), 200, 300, fill=(230, 180, 110, 255), width=int(1 * S))
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', 'SignatureListener.png'))


def crisp():
    rnd = random.Random(942)
    im = new(); shadow(im, [(16, 96), (112, 122)])
    d = ImageDraw.Draw(im)
    # the lacquer stand, a block with a slot
    d.polygon(sc([(30, 96), (98, 96), (104, 112), (24, 112)]), fill=LACQ, outline=OL)
    d.line(sc([(30, 98), (98, 98)]), fill=LACQL, width=int(1.4 * S))
    d.line(sc([(46, 100), (82, 100)]), fill=(10, 8, 8, 255), width=int(2 * S))
    # the crisp: a fan, blistered, its veins showing through, standing up in the slot
    base = (64, 100)
    edge = [(64 + math.cos(a) * 50, 92 + math.sin(a) * 74) for a in [math.pi + k * math.pi / 24 for k in range(25)]]
    fan = [base] + edge
    lay = new(); ld = ImageDraw.Draw(lay)
    ld.polygon(sc(fan), fill=CRISP)
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    for k in range(0, 25, 3):
        p = edge[k]; mid = ((base[0] + p[0]) / 2 + rnd.uniform(-2, 2), (base[1] + p[1]) / 2)
        d.line(sc([base, mid, p]), fill=CRISPV, width=int(1.1 * S), joint='curve')
    for _ in range(26):                                    # the blisters the frying raised
        a = rnd.uniform(math.pi * 1.05, math.pi * 1.95); r = rnd.uniform(0.25, 0.9)
        x, y = 64 + math.cos(a) * 50 * r, 92 + math.sin(a) * 74 * r
        rr = rnd.uniform(1.4, 3.2)
        d.ellipse(sc([(x - rr, y - rr), (x + rr, y + rr)]), fill=(252, 214, 212, 255), outline=CRISPD)
    for _ in range(40):
        a = rnd.uniform(math.pi * 1.05, math.pi * 1.95); r = rnd.uniform(0.2, 0.95)
        x, y = 64 + math.cos(a) * 50 * r, 92 + math.sin(a) * 74 * r
        d.rectangle(sc([(x - 0.6, y - 0.6), (x + 0.6, y + 0.6)]), fill=SALT)
    d.line(sc(fan + [base]), fill=OL, width=int(1.8 * S))
    d.line(sc(edge), fill=CRISPD, width=int(1.2 * S))
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', 'SignatureEarCrisp.png'))


somen(); crisp()
print('ok')
