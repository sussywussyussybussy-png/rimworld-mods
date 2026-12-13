# The Steeple Crab's two dishes (Design/PitLeviathans.md). 128x128, in the cooking art's manner: thick dark outlines,
# flat colour with a highlight.
#   Cooking/SignatureSteepleCrab.png   steeple crab nigiri: a long grey slate off the spire, two nail holes at its end; on it
#                                      a row of four nigiri, each a long piece of white leg meat streaked red-orange on
#                                      top, tied to its rice with a band of dark seaweed; a line of pink-orange roe down
#                                      the slate beside them
#   Cooking/SignatureBellClaw.png      bell-copper claw: a wooden board, and on it a length of the great claw boiled
#                                      scarlet with cream bands, cracked open along the top to show the white meat; a few
#                                      crystals of sea salt, and the little wooden mallet lying across the board
#   python art_steepledishes.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops

T = sys.argv[1]
S = 4
OL = (26, 22, 24, 255)
SLATE, SLATE2, SLATEHI = (92, 100, 116, 255), (64, 70, 84, 255), (140, 150, 168, 255)
RICE, RICE2 = (246, 244, 236, 255), (214, 210, 198, 255)
MEAT, MEAT2, RED = (250, 246, 238, 255), (226, 216, 200, 255), (226, 92, 60, 255)
NORI = (30, 44, 36, 255)
ROE = (250, 140, 90, 255)
WOOD, WOOD2, WOODHI = (150, 104, 62, 255), (110, 74, 42, 255), (186, 140, 92, 255)
SHELL, SHELL2, CREAM = (214, 52, 36, 255), (150, 30, 22, 255), (246, 226, 196, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def shadow(im, pts, dx=2, dy=3, a=90):
    lay = new(); ImageDraw.Draw(lay).polygon(sc([(x + dx, y + dy) for x, y in pts]), fill=(20, 16, 14, a))
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(2 * S)))


def nigiri():
    rnd = random.Random(11)
    im = new()
    slate = [(10, 40), (118, 30), (122, 88), (14, 98)]
    shadow(im, slate)
    d = ImageDraw.Draw(im)
    d.polygon(sc(slate), fill=SLATE, outline=OL, width=int(1.4 * S))
    for k in range(7):
        y0 = 42 + k * 8
        d.line(sc([(14, y0 + rnd.uniform(-1, 1)), (118, y0 - 9 + rnd.uniform(-1, 1))]), fill=SLATE2, width=max(1, int(0.6 * S)))
    d.line(sc([(12, 42), (118, 32)]), fill=SLATEHI, width=int(1 * S))
    for (x, y) in ((106, 38), (110, 80)):
        d.ellipse(sc([(x - 2.2, y - 2.2), (x + 2.2, y + 2.2)]), fill=(26, 28, 34, 255), outline=SLATE2)
    # the line of roe down the slate
    for k in range(26):
        x = 18 + k * 3.4 + rnd.uniform(-0.6, 0.6); y = 88 - k * 0.8 + rnd.uniform(-1, 1)
        d.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=ROE, outline=(170, 70, 40, 255))
        d.ellipse(sc([(x - 0.7, y - 0.9), (x - 0.1, y - 0.3)]), fill=(255, 220, 190, 255))
    # four nigiri
    for i in range(4):
        cx, cy = 26 + i * 24, 62 - i * 2.4
        d.rounded_rectangle(sc([(cx - 9, cy - 4), (cx + 9, cy + 10)]), radius=5 * S, fill=RICE, outline=OL, width=int(1.1 * S))
        for k in range(10):
            gx, gy = cx + rnd.uniform(-7, 7), cy + rnd.uniform(2, 9)
            d.ellipse(sc([(gx - 1, gy - 0.6), (gx + 1, gy + 0.6)]), fill=RICE2)
        meat = [(cx - 11, cy - 2), (cx - 8, cy - 10), (cx + 9, cy - 11), (cx + 12, cy - 3), (cx + 8, cy + 1), (cx - 9, cy + 2)]
        d.polygon(sc(meat), fill=MEAT, outline=OL, width=int(1.1 * S))
        for k in range(4):
            x = cx - 7 + k * 4.6
            d.line(sc([(x, cy - 9.5), (x + 2.2, cy - 1)]), fill=RED, width=int(1.3 * S))
        d.line(sc([(cx - 7, cy - 8), (cx + 6, cy - 9)]), fill=(255, 255, 255, 220), width=int(0.8 * S))
        d.polygon(sc([(cx - 2.5, cy - 11), (cx + 2.5, cy - 11), (cx + 2.5, cy + 9), (cx - 2.5, cy + 9)]), fill=NORI, outline=OL)
    return im


def claw():
    rnd = random.Random(12)
    im = new()
    board = [(8, 52), (110, 26), (122, 74), (20, 104)]
    shadow(im, board)
    d = ImageDraw.Draw(im)
    d.polygon(sc(board), fill=WOOD, outline=OL, width=int(1.4 * S))
    for k in range(6):
        t = (k + 1) / 7
        a = (8 + (110 - 8) * 0, 52)
        d.line(sc([(8 + 12 * t, 52 + 52 * t), (110 + 12 * t, 26 + 48 * t)]), fill=WOOD2, width=max(1, int(0.7 * S)))
    d.line(sc([(8, 52), (110, 26)]), fill=WOODHI, width=int(1 * S))
    # the length of claw: a swollen palm and two curved fingers a little open, scarlet with cream bands, cracked on top
    def curve3(p0, p1, p2, n=12):
        return [((1 - t) ** 2 * p0[0] + 2 * (1 - t) * t * p1[0] + t * t * p2[0], (1 - t) ** 2 * p0[1] + 2 * (1 - t) * t * p1[1] + t * t * p2[1]) for t in [k / n for k in range(n + 1)]]
    palm = curve3((24, 74), (26, 50), (60, 46)) + curve3((60, 46), (84, 42), (90, 56)) + curve3((90, 56), (92, 72), (70, 80)) + curve3((70, 80), (40, 92), (24, 74))
    fixed = curve3((86, 52), (104, 40), (118, 44)) + curve3((118, 44), (106, 50), (90, 62))
    moving = curve3((88, 62), (108, 62), (116, 54)) + curve3((116, 54), (108, 68), (86, 70))
    d.polygon(sc(moving), fill=SHELL2, outline=OL, width=int(1.1 * S))
    d.polygon(sc(fixed), fill=SHELL, outline=OL, width=int(1.1 * S))
    for k in range(4):
        t = 0.3 + k * 0.17
        x, y = 90 + (116 - 90) * t, 61 - (61 - 49) * t
        d.polygon(sc([(x, y), (x + 1.5, y + 2.2), (x + 3, y)]), fill=CREAM, outline=OL)
    d.polygon(sc(palm), fill=SHELL)
    band = new(); bd = ImageDraw.Draw(band)
    for x in (42, 62):
        bd.polygon(sc([(x, 40), (x + 7, 40), (x + 9, 96), (x + 2, 96)]), fill=CREAM)
    pm = Image.new('L', (128 * S, 128 * S), 0); ImageDraw.Draw(pm).polygon(sc(palm), fill=255)
    band.putalpha(ImageChops.multiply(band.split()[3], pm)); im.alpha_composite(band)
    hi = new(); ImageDraw.Draw(hi).ellipse(sc([(36, 50), (80, 58)]), fill=(255, 190, 170, 140))
    hi = hi.filter(ImageFilter.GaussianBlur(2 * S)); hi.putalpha(ImageChops.multiply(hi.split()[3], pm)); im.alpha_composite(hi)
    d = ImageDraw.Draw(im)
    d.polygon(sc(palm), outline=OL, width=int(1.3 * S))
    # the crack along the top, the white meat showing in it, shell edges broken back
    crack = [(34, 64), (46, 58), (60, 57), (74, 56), (84, 60), (74, 66), (58, 67), (44, 68)]
    d.polygon(sc(crack), fill=MEAT, outline=OL)
    for k in range(6):
        x = 40 + k * 7
        d.line(sc([(x, 61), (x + 3, 65)]), fill=MEAT2, width=max(1, int(0.6 * S)))
    for (x, y) in ((40, 60), (64, 55), (78, 57)):
        d.polygon(sc([(x, y), (x + 3, y - 4), (x + 5, y + 1)]), fill=SHELL2, outline=OL)
    # salt crystals
    for _ in range(18):
        x, y = rnd.uniform(24, 108), rnd.uniform(60, 92)
        if 30 < x < 90 and 46 < y < 84: continue
        r = rnd.uniform(0.8, 1.6)
        d.polygon(sc([(x - r, y), (x, y - r), (x + r, y), (x, y + r)]), fill=(250, 250, 255, 255), outline=(170, 176, 190, 255))
    # the little mallet across the board
    d.line(sc([(70, 96), (112, 80)]), fill=OL, width=int(4.2 * S))
    d.line(sc([(70, 96), (112, 80)]), fill=WOODHI, width=int(2.6 * S))
    d.rounded_rectangle(sc([(58, 88), (72, 104)]), radius=2 * S, fill=WOOD2, outline=OL, width=int(1.1 * S))
    return im


for name, fn in (('SignatureSteepleCrab', nigiri), ('SignatureBellClaw', claw)):
    im = fn()
    bb = im.getbbox()
    side = max(bb[2] - bb[0], bb[3] - bb[1]) + 6 * S
    out = Image.new('RGBA', (side, side), (0, 0, 0, 0))
    out.alpha_composite(im.crop(bb), ((side - (bb[2] - bb[0])) // 2, (side - (bb[3] - bb[1])) // 2))
    out.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))
print('ok')
