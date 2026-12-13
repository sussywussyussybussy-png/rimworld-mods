# The Lash Viper's two dishes (Design/PitLeviathans.md). 128x128, in the cooking art's manner: thick dark outlines,
# flat colour with a highlight.
#   Cooking/SignatureLashViper.png    lash viper sashimi: a round plate of black slate; on it thin slices of the pale gold
#                                     flesh laid overlapping in a coil, like the viper lying coiled among the lashes, each
#                                     slice with its edge of yellow skin freckled black; in the middle of the coil a tiny
#                                     glass dish with one bead of the pale venom in it, and a fine brush across it
#   Cooking/SignatureViperHotpot.png  lash viper hotpot: a black iron pot seen a little from above; in the gold broth
#                                     chunks of the pale flesh with their freckled skin, greens and slivers of chilli, a
#                                     curl of steam; the empty venom vial lying beside it, stopper out
#   python art_viperdishes.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops

T = sys.argv[1]
S = 4
OL = (26, 22, 24, 255)
SLATE, SLATE2, SLATE3 = (46, 46, 52, 255), (30, 30, 34, 255), (78, 78, 88, 255)
FLESH, FLESH2, FLESHHI = (246, 222, 168, 255), (222, 188, 124, 255), (255, 244, 214, 255)
SKIN, FRECK = (236, 196, 52, 255), (34, 30, 20, 255)
VENOM, GLASS = (244, 228, 120, 255), (210, 236, 240, 150)
IRON, IRON2, IRONHI = (52, 50, 54, 255), (30, 28, 32, 255), (104, 102, 108, 255)
BROTH, BROTH2 = (214, 160, 64, 255), (238, 196, 98, 255)
GREEN, GREEN2, CHILLI = (70, 140, 60, 255), (120, 186, 84, 255), (210, 46, 36, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def within(im, layer, mask):
    layer.putalpha(ImageChops.multiply(layer.split()[3], mask))
    im.alpha_composite(layer)


def ell_mask(x0, y0, x1, y1):
    m = Image.new('L', (128 * S, 128 * S), 0)
    ImageDraw.Draw(m).ellipse(sc([(x0, y0), (x1, y1)]), fill=255)
    return m


def slice_(im, cx, cy, ang, ln, wd, rnd):
    # one thin slice: a long leaf of pale gold flesh, its outer edge a band of yellow skin freckled black
    ca, sa = math.cos(ang), math.sin(ang)
    pts, skin = [], []
    for i in range(25):
        t = i / 24.0
        u = (t - 0.5) * ln
        w = math.sin(t * math.pi) ** 0.7 * wd / 2
        pts.append((u, -w)); skin.append((u, -w))
    for i in range(24, -1, -1):
        t = i / 24.0
        u = (t - 0.5) * ln
        w = math.sin(t * math.pi) ** 0.7 * wd / 2
        pts.append((u, w * 0.8))
    def tr(p): return (cx + p[0] * ca - p[1] * sa, cy + p[0] * sa + p[1] * ca)
    poly = [tr(p) for p in pts]
    d = ImageDraw.Draw(im)
    d.polygon(sc(poly), fill=FLESH, outline=OL)
    # the grain, and a shade along the inner edge
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(5):
        u0 = (-0.4 + k * 0.2) * ln
        gd.line(sc([tr((u0, -wd * 0.3)), tr((u0 + ln * 0.08, wd * 0.35))]), fill=FLESH2[:3] + (150,), width=int(0.8 * S))
    gd.line(sc([tr(((t / 10.0 - 0.5) * ln * 0.8, wd * 0.25)) for t in range(11)]), fill=FLESH2[:3] + (200,), width=int(1.6 * S))
    gd.line(sc([tr(((t / 10.0 - 0.5) * ln * 0.7, -wd * 0.12)) for t in range(11)]), fill=FLESHHI[:3] + (220,), width=int(1.0 * S))
    m = Image.new('L', (128 * S, 128 * S), 0); ImageDraw.Draw(m).polygon(sc(poly), fill=255)
    within(im, g, m)
    d = ImageDraw.Draw(im)
    sk = [tr(p) for p in skin[2:-2]]
    d.line(sc(sk), fill=OL, width=int(2.6 * S))
    d.line(sc(sk), fill=SKIN, width=int(1.5 * S))
    for k in range(5):
        x, y = sk[rnd.randint(1, len(sk) - 2)]
        d.ellipse(sc([(x - 0.7, y - 0.7), (x + 0.7, y + 0.7)]), fill=FRECK)


def sashimi():
    im = new()
    rnd = random.Random(71)
    d = ImageDraw.Draw(im)
    # the slate: a thick round plate, its rim catching a little light
    d.ellipse(sc([(10, 26), (118, 112)]), fill=SLATE2, outline=OL)
    d.ellipse(sc([(10, 20), (118, 106)]), fill=SLATE, outline=OL)
    t = new(); td = ImageDraw.Draw(t)
    for k in range(10):
        a = rnd.uniform(0, 6.28); r = rnd.uniform(10, 46)
        x, y = 64 + math.cos(a) * r, 63 + math.sin(a) * r * 0.78
        td.line(sc([(x, y), (x + rnd.uniform(-6, 6), y + rnd.uniform(-2, 2))]), fill=SLATE3[:3] + (120,), width=int(0.8 * S))
    td.arc(sc([(14, 23), (114, 103)]), 190, 290, fill=SLATE3[:3] + (220,), width=int(1.6 * S))
    within(im, t, ell_mask(10, 20, 118, 106))
    # the coil: slices laid overlapping round a spiral, the outermost first
    n = 19
    for i in range(n):
        f = i / float(n - 1)
        a = 3.3 * math.pi * (1 - f) + 0.6
        r = 13 + 27 * (1 - f)
        cx, cy = 64 + math.cos(a) * r, 62 + math.sin(a) * r * 0.74
        slice_(im, cx, cy, a + math.pi / 2 + 0.35, 30 - 9 * f, 15 - 4 * f, rnd)
    d = ImageDraw.Draw(im)
    # the little glass dish and its one bead of venom
    d.ellipse(sc([(56, 56), (72, 68)]), fill=(196, 222, 228, 255), outline=OL)
    d.ellipse(sc([(58, 57), (70, 65)]), fill=(232, 246, 248, 255))
    d.ellipse(sc([(61, 59), (67, 64)]), fill=VENOM, outline=(150, 120, 30, 255))
    d.ellipse(sc([(62, 59.5), (64, 61)]), fill=(255, 255, 240, 255))
    # the fine brush across the plate
    d.line(sc([(76, 76), (104, 92)]), fill=OL, width=int(3 * S))
    d.line(sc([(76, 76), (104, 92)]), fill=(150, 96, 52, 255), width=int(1.6 * S))
    d.polygon(sc([(70, 72), (77, 74.5), (75.5, 78)]), fill=VENOM, outline=OL)
    return im


def hotpot():
    im = new()
    rnd = random.Random(72)
    d = ImageDraw.Draw(im)
    # the pot: a squat iron pot, its handles, the rim, the broth
    d.ellipse(sc([(14, 52), (108, 112)]), fill=IRON2, outline=OL)
    d.rectangle(sc([(14, 70), (108, 82)]), fill=IRON2)
    d.line(sc([(14, 70), (14, 82)]), fill=OL, width=int(1 * S)); d.line(sc([(108, 70), (108, 82)]), fill=OL, width=int(1 * S))
    for x in (6, 106):
        d.rounded_rectangle(sc([(x, 64), (x + 16, 72)]), radius=3 * S, fill=IRON, outline=OL)
    d.ellipse(sc([(12, 40), (110, 92)]), fill=IRON, outline=OL)
    d.arc(sc([(14, 42), (108, 90)]), 200, 300, fill=IRONHI, width=int(1.6 * S))
    d.ellipse(sc([(20, 46), (102, 86)]), fill=BROTH, outline=OL)
    b = new(); bd = ImageDraw.Draw(b)
    for k in range(9):
        x, y = rnd.uniform(28, 94), rnd.uniform(52, 80)
        r = rnd.uniform(1.5, 3.5)
        bd.ellipse(sc([(x - r, y - r * 0.6), (x + r, y + r * 0.6)]), fill=BROTH2[:3] + (200,))
    within(im, b, ell_mask(20, 46, 102, 86))
    d = ImageDraw.Draw(im)
    # chunks of the pale flesh with their freckled yellow skin
    for (cx, cy, r) in ((42, 60, 9), (66, 56, 8), (82, 66, 9), (54, 74, 8), (72, 78, 7)):
        d.rounded_rectangle(sc([(cx - r, cy - r * 0.7), (cx + r, cy + r * 0.7)]), radius=3 * S, fill=FLESH, outline=OL)
        d.rounded_rectangle(sc([(cx - r, cy - r * 0.7), (cx + r, cy - r * 0.15)]), radius=3 * S, fill=SKIN, outline=OL)
        for k in range(3):
            x, y = cx + rnd.uniform(-r * 0.7, r * 0.7), cy - r * 0.45 + rnd.uniform(-1, 1)
            d.ellipse(sc([(x - 0.8, y - 0.6), (x + 0.8, y + 0.6)]), fill=FRECK)
        d.line(sc([(cx - r * 0.6, cy + r * 0.1), (cx + r * 0.3, cy + r * 0.1)]), fill=FLESHHI, width=int(1 * S))
    # greens and chilli
    for (x, y, a) in ((30, 70, 0.4), (90, 54, -0.6), (60, 64, 1.2), (36, 54, -0.3)):
        ca, sa = math.cos(a), math.sin(a)
        pts = [(x + ca * u * 8 - sa * v * 3, y + sa * u * 8 + ca * v * 3) for (u, v) in ((-1, 0), (0, -1), (1, 0), (0, 1))]
        d.polygon(sc(pts), fill=GREEN, outline=OL)
        d.line(sc([pts[0], pts[2]]), fill=GREEN2, width=int(0.8 * S))
    for (x, y) in ((48, 66), (76, 70), (62, 48), (88, 76), (40, 78)):
        d.ellipse(sc([(x - 2, y - 1.2), (x + 2, y + 1.2)]), fill=CHILLI, outline=OL)
    # the empty vial lying beside the pot, in front of it
    d.polygon(sc([(76, 108), (104, 100), (106, 107), (78, 115)]), fill=(206, 232, 236, 255), outline=OL)
    d.polygon(sc([(78, 110), (90, 107), (92, 112), (80, 115)]), fill=VENOM, outline=None)
    d.line(sc([(78, 109), (103, 102)]), fill=(255, 255, 255, 255), width=int(1 * S))
    d.ellipse(sc([(107, 99), (115, 107)]), fill=(150, 104, 64, 255), outline=OL)        # the stopper, out
    # a curl of steam
    sm = new(); sd = ImageDraw.Draw(sm)
    for (x0, ph) in ((50, 0.0), (72, 1.7)):
        pts = [(x0 + 5 * math.sin(k * 0.7 + ph), 50 - k * 3.2) for k in range(13)]
        sd.line(sc(pts), fill=(236, 236, 240, 150), width=int(4 * S), joint='curve')
    im.alpha_composite(sm.filter(ImageFilter.GaussianBlur(2 * S)))
    return im


for name, fn in (('SignatureLashViper', sashimi), ('SignatureViperHotpot', hotpot)):
    im = fn()
    bb = im.getbbox()
    side = max(bb[2] - bb[0], bb[3] - bb[1]) + 6 * S
    out = Image.new('RGBA', (side, side), (0, 0, 0, 0))
    out.alpha_composite(im.crop(bb), ((side - (bb[2] - bb[0])) // 2, (side - (bb[3] - bb[1])) // 2))
    out.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))
print('ok')
