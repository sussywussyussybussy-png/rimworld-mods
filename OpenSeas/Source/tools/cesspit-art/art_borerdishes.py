# The Wreck-Borer's two dishes (Design/PitLeviathans.md). 128x128, in the cooking art's manner: thick dark outlines,
# flat colour with a highlight.
#   Cooking/SignatureWreckBorer.png   borer sashimi: a plank of old ship's oak with wormholes in it, seen a little from
#                                     above; on it long white ribbons of the borer's flesh folded back and forth, faintly
#                                     pearly, a little heap of shaved radish and a leaf of shiso
#   Cooking/SignatureKeelSmoked.png   keel-smoked borer: a split board with a twist of rope round one end; on it thick
#                                     rounds of the white flesh smoked gold at the edges with dark grill lines, a wedge of
#                                     lemon, a wisp of blue smoke curling up
#   python art_borerdishes.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops

T = sys.argv[1]
S = 4
OL = (26, 22, 24, 255)
OAK, OAK2, OAK3 = (128, 92, 58, 255), (92, 64, 40, 255), (162, 122, 80, 255)
WHITE, WHITE2, PEARL = (246, 242, 234, 255), (214, 206, 196, 255), (236, 226, 240, 255)
RADISH, SHISO, SHISO2 = (250, 250, 246, 255), (70, 130, 60, 255), (110, 170, 80, 255)
GOLD, GOLD2, CHAR = (226, 170, 80, 255), (196, 130, 50, 255), (70, 44, 26, 255)
LEMON, LEMON2, ROPE, ROPE2 = (250, 226, 80, 255), (252, 246, 200, 255), (190, 160, 110, 255), (140, 112, 72, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def within(im, layer, mask):
    layer.putalpha(ImageChops.multiply(layer.split()[3], mask))
    im.alpha_composite(layer)


def mask_of(pts):
    m = Image.new('L', (128 * S, 128 * S), 0)
    ImageDraw.Draw(m).polygon(sc(pts), fill=255)
    return m


def plank(im, x0, y0, x1, y1, rnd, holes=True):
    d = ImageDraw.Draw(im)
    # the edge, then the top
    d.polygon(sc([(x0, y0 + 6), (x1, y0 + 6), (x1 - 2, y1 + 6), (x0 + 2, y1 + 6)]), fill=OAK2, outline=OL)
    top = [(x0, y0), (x1, y0), (x1 - 2, y1), (x0 + 2, y1)]
    d.polygon(sc(top), fill=OAK, outline=OL)
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(9):
        y = y0 + 3 + k * (y1 - y0 - 6) / 8.0
        gd.line(sc([(x0 + 3, y), ((x0 + x1) / 2, y + rnd.uniform(-1.2, 1.2)), (x1 - 3, y + rnd.uniform(-0.8, 0.8))]), fill=OAK2[:3] + (150,), width=int(0.8 * S))
    gd.line(sc([(x0 + 3, y0 + 2), (x1 - 3, y0 + 2)]), fill=OAK3[:3] + (200,), width=int(1.2 * S))
    within(im, g, mask_of(top))
    d = ImageDraw.Draw(im)
    if holes:
        for _ in range(9):
            x, y = rnd.uniform(x0 + 5, x1 - 5), rnd.uniform(y0 + 4, y1 - 4)
            d.ellipse(sc([(x - 1.2, y - 1.0), (x + 1.2, y + 1.0)]), fill=(36, 24, 14, 255))
    return top


def ribbon(im, pts, w):
    # a long flat ribbon of white flesh folded back and forth: a band along the path, each fold shaded where it turns
    # under, a pearly sheen along the top edge, square cut ends
    top, bot = [], []
    for i in range(len(pts)):
        x0, y0 = pts[max(0, i - 1)]; x1, y1 = pts[min(len(pts) - 1, i + 1)]
        a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a)
        top.append((pts[i][0] - nx * w / 2, pts[i][1] - ny * w / 2)); bot.append((pts[i][0] + nx * w / 2, pts[i][1] + ny * w / 2))
    band = top + bot[::-1]
    d = ImageDraw.Draw(im)
    d.polygon(sc(band), fill=WHITE, outline=OL)
    sh = new(); sd = ImageDraw.Draw(sh)
    for i in range(len(pts) - 1):
        slope = pts[i + 1][1] - pts[i][1]
        if slope > 0.2:
            sd.polygon(sc([top[i], top[i + 1], bot[i + 1], bot[i]]), fill=WHITE2[:3] + (255,))
    within(im, sh.filter(ImageFilter.GaussianBlur(1.2 * S)), mask_of(band))
    hl = new(); hd = ImageDraw.Draw(hl)
    hd.line(sc([(x, y + 1.2) for (x, y) in top]), fill=PEARL[:3] + (230,), width=int(1.4 * S))
    within(im, hl, mask_of(band))
    d = ImageDraw.Draw(im)
    d.polygon(sc(band), outline=OL)
    for i in range(2, len(pts) - 2):
        if (pts[i][1] - pts[i - 1][1]) * (pts[i + 1][1] - pts[i][1]) < 0:
            d.line(sc([top[i], bot[i]]), fill=(150, 140, 130, 255), width=int(0.9 * S))


def fold(x0, y, x1, amp, n):
    pts = []
    for i in range(n + 1):
        t = i / n
        x = x0 + (x1 - x0) * t
        pts.append((x, y + amp * math.sin(t * math.pi * 3)))
    return pts


def sashimi():
    im = new()
    rnd = random.Random(61)
    plank(im, 10, 44, 118, 92, rnd)
    ribbon(im, fold(20, 56, 96, 5, 36), 10)
    ribbon(im, fold(16, 69, 100, -5, 36), 10)
    ribbon(im, fold(22, 82, 94, 4, 36), 10)
    d = ImageDraw.Draw(im)
    # the shaved radish, a little white heap, and a leaf of shiso under it
    d.polygon(sc([(98, 54), (116, 50), (118, 66), (102, 70)]), fill=SHISO, outline=OL)
    d.line(sc([(100, 62), (116, 56)]), fill=SHISO2, width=int(1 * S))
    d.ellipse(sc([(100, 54), (114, 66)]), fill=(226, 228, 222, 255), outline=OL)
    for k in range(16):
        x, y = 107 + rnd.uniform(-5, 5), 60 + rnd.uniform(-4, 4)
        d.line(sc([(x, y), (x + rnd.uniform(-3, 3), y + rnd.uniform(-2, 2))]), fill=RADISH, width=int(1.0 * S))
    return im


def smoked():
    im = new()
    rnd = random.Random(62)
    top = plank(im, 12, 50, 116, 96, rnd, holes=False)
    d = ImageDraw.Draw(im)
    # the split down the board
    d.line(sc([(70, 52), (66, 70), (72, 94)]), fill=OAK2, width=int(1.2 * S))
    # a twist of rope round the left end
    d.polygon(sc([(18, 47), (30, 47), (33, 104), (21, 104)]), fill=ROPE2, outline=OL)
    for k in range(15):
        y = 49 + k * 3.8
        d.line(sc([(19 + k * 0.2, y + 3), (31 + k * 0.2, y - 1)]), fill=OL, width=int(1.6 * S))
        d.line(sc([(19 + k * 0.2, y + 3), (31 + k * 0.2, y - 1)]), fill=ROPE, width=int(1.0 * S))
    d = ImageDraw.Draw(im)
    # thick rounds of the flesh, gold at the edges, grill lines across
    for (cx, cy, r) in ((48, 70, 13), (74, 66, 12), (96, 74, 12), (62, 86, 11)):
        d.ellipse(sc([(cx - r, cy - r * 0.72 + 3), (cx + r, cy + r * 0.72 + 3)]), fill=GOLD2, outline=OL)
        d.ellipse(sc([(cx - r, cy - r * 0.72), (cx + r, cy + r * 0.72)]), fill=GOLD, outline=OL)
        d.ellipse(sc([(cx - r * 0.72, cy - r * 0.5), (cx + r * 0.72, cy + r * 0.5)]), fill=WHITE)
        ring = new(); rd = ImageDraw.Draw(ring)
        for k in (-1, 0, 1):
            rd.line(sc([(cx - r + k * 5, cy - r), (cx + r * 0.2 + k * 5, cy + r)]), fill=CHAR[:3] + (130,), width=int(1.0 * S))
        within(im, ring, mask_of([(cx + r * math.cos(a) * 0.98, cy + r * 0.72 * math.sin(a) * 0.98) for a in [i * math.pi / 24 for i in range(48)]]))
        d = ImageDraw.Draw(im)
        d.arc(sc([(cx - r * 0.5, cy - r * 0.4), (cx + r * 0.2, cy + r * 0.1)]), 190, 290, fill=(255, 255, 250, 255), width=int(1 * S))
    # a wedge of lemon
    d.pieslice(sc([(92, 80), (116, 104)]), 180, 300, fill=LEMON, outline=OL)
    d.pieslice(sc([(95, 83), (113, 101)]), 180, 300, fill=LEMON2)
    # a wisp of blue smoke
    sm = new(); sd = ImageDraw.Draw(sm)
    pts = [(74, 56 - k * 3.5) for k in range(14)]
    pts = [(x + 6 * math.sin(k * 0.7), y) for k, (x, y) in enumerate(pts)]
    sd.line(sc(pts), fill=(170, 186, 214, 150), width=int(4 * S), joint='curve')
    im.alpha_composite(sm.filter(ImageFilter.GaussianBlur(2 * S)))
    return im


for name, fn in (('SignatureWreckBorer', sashimi), ('SignatureKeelSmoked', smoked)):
    im = fn()
    bb = im.getbbox()
    side = max(bb[2] - bb[0], bb[3] - bb[1]) + 6 * S
    out = Image.new('RGBA', (side, side), (0, 0, 0, 0))
    out.alpha_composite(im.crop(bb), ((side - (bb[2] - bb[0])) // 2, (side - (bb[3] - bb[1])) // 2))
    out.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))
print('ok')
