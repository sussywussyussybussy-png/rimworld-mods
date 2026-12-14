# The Hoardmother's two dishes (Design/PitLeviathans.md). 128x128, in the cooking art's manner: thick dark outlines,
# flat colour with a highlight.
#   Cooking/SignatureHoardmother.png  the pearl flower: her white sweet flesh scored in a fine crosshatch so that each piece
#                                     opens like a petal, eight of them for her eight arms, laid round a single sea pearl
#                                     on a round black lacquer dish with a red rim; two thin rose curls of arm, suckers and
#                                     all, at the edge, and a dot of her own ink for a sauce
#   Cooking/SignatureTakoyaki.png     garden takoyaki: a black cast-iron pan of round hollows and six balls of batter turned
#                                     golden in them, a piece of her pink arm in each poking out, glazed brown in a zigzag,
#                                     flecked green, with a pinch of sea salt
#   python art_hoardmotherdishes.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops

T = sys.argv[1]
S = 4
OL = (26, 22, 24, 255)
LAC, LAC2, RIM = (30, 26, 30, 255), (58, 52, 60, 255), (170, 40, 40, 255)
FLESH, FLESH2, FLESHHI = (248, 240, 232, 255), (226, 206, 198, 255), (255, 252, 248, 255)
ROSE, ROSED, SUCK = (222, 140, 152, 255), (168, 88, 104, 255), (252, 236, 230, 255)
PEARL, PEARL2 = (240, 236, 244, 255), (196, 188, 206, 255)
IRON, IRON2, IRONHI = (52, 52, 56, 255), (30, 30, 34, 255), (96, 96, 104, 255)
BATTER, BATTER2, BATTERHI = (214, 150, 70, 255), (168, 104, 42, 255), (244, 196, 120, 255)
GLAZE, GREEN, SALT = (92, 50, 28, 255), (96, 150, 70, 255), (246, 244, 238, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def shadow_ellipse(im, box, a=90):
    lay = new(); x0, y0, x1, y1 = box
    ImageDraw.Draw(lay).ellipse(sc([(x0 + 2, y0 + 3), (x1 + 2, y1 + 3)]), fill=(20, 16, 14, a))
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(2 * S)))


def save(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def flower():
    rnd = random.Random(31)
    im = new()
    shadow_ellipse(im, (8, 20, 120, 112))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(8, 20), (120, 112)]), fill=RIM, outline=OL, width=int(1.3 * S))
    d.ellipse(sc([(14, 26), (114, 106)]), fill=LAC, outline=OL, width=int(0.8 * S))
    d.arc(sc([(18, 30), (110, 102)]), 200, 300, fill=LAC2, width=int(2.2 * S))                   # the lacquer's shine
    cx, cy = 64, 66
    # two rose curls of arm at the edge
    for a0, s_ in ((200, 1), (330, -1)):
        pts = []
        for k in range(14):
            t = k / 13.0
            a = math.radians(a0 + s_ * t * 280)
            r = 34 - t * 26
            pts.append((cx + math.cos(a) * r * 0.3 + math.cos(math.radians(a0)) * 40, cy + math.sin(a) * r * 0.3 + math.sin(math.radians(a0)) * 32))
        d.line(sc(pts), fill=OL, width=int(5.0 * S)); d.line(sc(pts), fill=ROSE, width=int(3.4 * S))
        for k in range(1, len(pts) - 1, 2):
            x, y = pts[k]; d.ellipse(sc([(x - 0.9, y - 0.9), (x + 0.9, y + 0.9)]), fill=SUCK)
    # eight petals, each scored in a crosshatch
    for k in range(8):
        a = math.radians(k * 45 + 10)
        px, py = cx + math.cos(a) * 22, cy + math.sin(a) * 18
        petal = []
        for j in range(20):
            u = j / 19.0 * 2 * math.pi
            rr = 1 + 0.25 * math.cos(u)
            lx, ly = math.cos(u) * 14 * rr, math.sin(u) * 9
            petal.append((px + lx * math.cos(a) - ly * math.sin(a), py + (lx * math.sin(a) + ly * math.cos(a)) * 0.85))
        d.polygon(sc(petal), fill=FLESH, outline=OL, width=int(0.9 * S))
        g = new(); gd = ImageDraw.Draw(g)
        for m in range(-4, 5):
            for b in (1, -1):
                gd.line(sc([(px + m * 3 - 10, py - 10 * b), (px + m * 3 + 10, py + 10 * b)]), fill=FLESH2, width=int(0.7 * S))
        mask = Image.new('L', g.size, 0); ImageDraw.Draw(mask).polygon(sc(petal), fill=255)
        g.putalpha(ImageChops.multiply(g.split()[3], mask))
        im.alpha_composite(g)
        d = ImageDraw.Draw(im)
        d.line(sc([petal[13], petal[16]]), fill=FLESHHI, width=int(1.0 * S))
    # the pearl in the middle
    d.ellipse(sc([(cx - 9, cy - 9), (cx + 9, cy + 9)]), fill=PEARL2, outline=OL, width=int(0.9 * S))
    d.ellipse(sc([(cx - 8, cy - 8), (cx + 5, cy + 5)]), fill=PEARL)
    d.ellipse(sc([(cx - 4, cy - 4), (cx - 1, cy - 1)]), fill=(255, 255, 255, 255))
    # a dot of her ink
    d.ellipse(sc([(96, 90), (120, 108)]), fill=(236, 232, 224, 255), outline=OL, width=int(0.9 * S))        # a little white saucer
    d.ellipse(sc([(101, 94), (115, 104)]), fill=(28, 18, 40, 255))
    d.ellipse(sc([(104, 95), (108, 98)]), fill=(120, 96, 160, 255))
    save(im, 'SignatureHoardmother')


def takoyaki():
    rnd = random.Random(32)
    im = new()
    lay = new(); ImageDraw.Draw(lay).rounded_rectangle(sc([(12, 30), (118, 108)]), radius=8 * S, fill=(20, 16, 14, 90))
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.rectangle(sc([(2, 60), (14, 70)]), fill=IRON2, outline=OL, width=int(1.0 * S))                  # the handle
    d.rounded_rectangle(sc([(10, 28), (116, 104)]), radius=8 * S, fill=IRON, outline=OL, width=int(1.3 * S))
    d.line(sc([(16, 32), (110, 32)]), fill=IRONHI, width=int(1.4 * S))
    cells = [(34, 50), (63, 50), (92, 50), (34, 82), (63, 82), (92, 82)]
    for x, y in cells:
        d.ellipse(sc([(x - 13, y - 12), (x + 13, y + 12)]), fill=IRON2)
    for x, y in cells:
        r = 11.5
        d.ellipse(sc([(x - r, y - r - 2), (x + r, y + r - 2)]), fill=BATTER, outline=OL, width=int(1.0 * S))
        d.chord(sc([(x - r, y - r - 2), (x + r, y + r - 2)]), 20, 160, fill=BATTER2)
        d.ellipse(sc([(x - 7, y - 11), (x - 1, y - 6)]), fill=BATTERHI)
        # her arm poking out, a sucker on it
        a = rnd.uniform(0, 6.28); ex, ey = x + math.cos(a) * 6, y - 2 + math.sin(a) * 5
        d.ellipse(sc([(ex - 3.2, ey - 2.4), (ex + 3.2, ey + 2.4)]), fill=ROSE, outline=OL, width=int(0.7 * S))
        d.ellipse(sc([(ex - 1, ey - 1), (ex + 1, ey + 1)]), fill=SUCK)
    # the glaze in a zigzag across them, the green flecks, the salt
    zz = []
    for k in range(13):
        zz.append((20 + k * 7.5, 44 if k % 2 == 0 else 54))
    d.line(sc(zz), fill=GLAZE, width=int(2.2 * S))
    zz = [(20 + k * 7.5, 76 if k % 2 == 0 else 86) for k in range(13)]
    d.line(sc(zz), fill=GLAZE, width=int(2.2 * S))
    for _ in range(40):
        x, y = rnd.uniform(22, 104), rnd.uniform(38, 94)
        d.rectangle(sc([(x, y), (x + 1.2, y + 0.8)]), fill=GREEN)
    for _ in range(26):
        x, y = rnd.uniform(22, 104), rnd.uniform(38, 94)
        d.point(sc([(x, y)]), fill=SALT)
    save(im, 'SignatureTakoyaki')


flower()
takoyaki()
print('ok')
