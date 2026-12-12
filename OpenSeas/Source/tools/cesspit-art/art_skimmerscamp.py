# Round 220 of the perfect cesspit: the pitch skimmers' camp in the tar pits. 128x128 each.
#   PitchKettle.png      1x1: a squat iron kettle on three stones over a fire pit, black pitch in it with a paddle stood
#                        in it, split wood beside; by day the fire banked to a few embers in the ash and a thread of smoke.
#   PitchKettleLit.png   the same at night, the fire built up round the kettle.
#   SkimmersShelter.png  2x1: a lean-to of tarred sailcloth on two poles, a bedroll under it, a coil of rope and a pair
#                        of tar-blacked boots by the open side.
#   python art_skimmerscamp.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OL = (28, 24, 24, 255)
STONE, STONE2 = (128, 120, 112, 255), (96, 90, 84, 255)
ASH, ASH2 = (120, 114, 110, 255), (92, 86, 84, 255)
EMBER, EMBER2 = (226, 92, 40, 255), (255, 170, 80, 255)
IRON, IRON2, IRON3 = (64, 64, 70, 255), (90, 90, 98, 255), (44, 44, 50, 255)
PITCH, PITCH2 = (22, 20, 22, 255), (70, 66, 74, 255)
WOOD, WOOD2, WOODEND = (142, 100, 62, 255), (104, 72, 44, 255), (196, 160, 110, 255)
FLAME, FLAME2, FLAME3 = (240, 120, 40, 255), (255, 196, 80, 255), (255, 246, 200, 255)
CANVAS, CANVAS2, CANVAS3 = (74, 66, 60, 255), (56, 50, 46, 255), (96, 86, 76, 255)
POLE = (126, 92, 58, 255)
BED, BED2 = (150, 64, 52, 255), (112, 46, 40, 255)
ROPE, ROPE2 = (200, 176, 126, 255), (150, 128, 88, 255)
BOOT, BOOT2 = (40, 34, 32, 255), (70, 60, 54, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def blob(cx, cy, rx, ry, n, jit, seed):
    rnd = random.Random(seed)
    return [(cx + math.cos(2 * math.pi * i / n) * rx * (1 + rnd.uniform(-jit, jit)),
             cy + math.sin(2 * math.pi * i / n) * ry * (1 + rnd.uniform(-jit, jit))) for i in range(n)]


def log(d, x0, y0, x1, y1, w):
    d.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=int((w + 2) * S))
    d.line(sc([(x0, y0), (x1, y1)]), fill=WOOD, width=int(w * S))
    d.line(sc([(x0, y0 + w * 0.25), (x1, y1 + w * 0.25)]), fill=WOOD2, width=int(w * 0.3 * S))
    d.ellipse(sc([(x1 - w / 2 - 0.6, y1 - w / 2 - 0.6), (x1 + w / 2 + 0.6, y1 + w / 2 + 0.6)]), fill=WOODEND, outline=OL, width=int(1.2 * S))


def kettle(lit):
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    glow = Image.new('RGBA', im.size, (0, 0, 0, 0))
    g = ImageDraw.Draw(glow)
    g.ellipse(sc([(32, 46), (96, 104)]), fill=(255, 130, 50, 190 if lit else 40))
    im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(8 * S)))
    d = ImageDraw.Draw(im)
    # the fire pit: a ring of ash
    d.polygon(sc(blob(64, 80, 30, 22, 18, 0.08, 3)), fill=ASH, outline=OL, width=int(2 * S))
    d.polygon(sc(blob(64, 82, 22, 15, 16, 0.1, 5)), fill=ASH2)
    if not lit:
        rnd = random.Random(7)
        for _ in range(9):
            x, y = 64 + rnd.uniform(-18, 18), 84 + rnd.uniform(-9, 10)
            d.ellipse(sc([(x - 1.8, y - 1.3), (x + 1.8, y + 1.3)]), fill=EMBER if rnd.random() < 0.6 else EMBER2)
        log(d, 40, 92, 54, 86, 4.5)
        log(d, 90, 94, 76, 87, 4.5)
    # the three stones the kettle sits on
    for (x, y) in ((44, 84), (84, 84), (64, 98)):
        d.polygon(sc(blob(x, y, 8, 6, 9, 0.15, x + y)), fill=STONE, outline=OL, width=int(1.6 * S))
        d.line(sc([(x - 4, y + 2), (x + 3, y + 2.6)]), fill=STONE2, width=int(1.4 * S))
    if lit:
        # flames licking up round the kettle's belly
        for (x, y, h, w) in ((42, 92, 26, 9), (54, 98, 30, 9), (74, 98, 30, 9), (86, 92, 26, 9), (64, 102, 22, 8)):
            d.polygon(sc([(x - w, y), (x - w * 0.4, y - h * 0.6), (x, y - h), (x + w * 0.4, y - h * 0.6), (x + w, y)]), fill=FLAME, outline=OL, width=int(1.4 * S))
            d.polygon(sc([(x - w * 0.55, y), (x, y - h * 0.62), (x + w * 0.55, y)]), fill=FLAME2)
            d.polygon(sc([(x - w * 0.25, y), (x, y - h * 0.3), (x + w * 0.25, y)]), fill=FLAME3)
    # the kettle: a squat iron belly, seen from a little above, full to the brim with pitch
    d.ellipse(sc([(36, 50), (92, 96)]), fill=IRON, outline=OL, width=int(2.4 * S))
    d.arc(sc([(40, 56), (88, 92)]), 30, 150, fill=IRON3, width=int(3 * S))
    d.ellipse(sc([(38, 46), (90, 70)]), fill=IRON2, outline=OL, width=int(2.4 * S))
    d.ellipse(sc([(42, 49), (86, 67)]), fill=PITCH)
    d.arc(sc([(48, 51), (76, 62)]), 200, 300, fill=PITCH2, width=int(1.6 * S))
    d.ellipse(sc([(66, 59), (71, 62)]), outline=PITCH2, width=int(1 * S))
    # the lugs
    for x in (35, 93):
        d.ellipse(sc([(x - 3.5, 56), (x + 3.5, 63)]), fill=IRON2, outline=OL, width=int(1.4 * S))
    # the paddle stood in the pitch, leaning up and out
    d.line(sc([(58, 60), (78, 14)]), fill=OL, width=int(5 * S))
    d.line(sc([(58, 60), (78, 14)]), fill=WOOD, width=int(3 * S))
    d.polygon(sc([(52, 64), (60, 50), (66, 54), (58, 66)]), fill=PITCH, outline=OL, width=int(1.4 * S))
    d.line(sc([(76, 18), (72, 28)]), fill=PITCH, width=int(2.4 * S))   # pitch run down the handle
    # split wood stacked to the right
    for (x0, y0, x1, y1) in ((98, 108, 120, 100), (100, 114, 122, 106), (96, 103, 116, 96)):
        log(d, x0, y0, x1, y1, 4.5)
    # smoke: a thread by day, a column at night
    st = Image.new('RGBA', im.size, (0, 0, 0, 0))
    sd = ImageDraw.Draw(st)
    puffs = ((52, 40, 5), (46, 28, 6), (50, 16, 6)) if not lit else ((50, 40, 8), (44, 26, 9), (48, 12, 8))
    for (x, y, r) in puffs:
        sd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(120, 116, 118, 110 if not lit else 140))
    im.alpha_composite(st.filter(ImageFilter.GaussianBlur(2.4 * S)))
    return im


def shelter():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    # 2x1: the cloth slopes from the ridge pole (back, high) down to the ground (front), seen from above
    # the canvas
    d.polygon(sc([(14, 46), (114, 46), (120, 84), (8, 84)]), fill=CANVAS, outline=OL, width=int(2.4 * S))
    for x in (34, 56, 78, 100):   # seams
        d.line(sc([(x, 47), (x + (x - 64) * 0.08, 83)]), fill=CANVAS2, width=int(1.4 * S))
    d.line(sc([(16, 52), (112, 52)]), fill=CANVAS3, width=int(1.4 * S))
    for (x, y) in ((26, 66), (68, 72), (92, 60)):   # tar daubed over the patches
        d.polygon(sc(blob(x, y, 7, 4, 9, 0.25, x)), fill=CANVAS2)
    # the ridge pole and its two uprights
    d.line(sc([(8, 45), (120, 45)]), fill=OL, width=int(5 * S))
    d.line(sc([(8, 45), (120, 45)]), fill=POLE, width=int(3 * S))
    for x in (16, 112):
        d.ellipse(sc([(x - 3.5, 41.5), (x + 3.5, 48.5)]), fill=WOODEND, outline=OL, width=int(1.4 * S))
    # the bedroll pulled half out from under the low side
    d.rounded_rectangle(sc([(18, 76), (44, 96)]), 6 * S, fill=BED, outline=OL, width=int(2 * S))
    d.line(sc([(26, 78), (26, 95)]), fill=BED2, width=int(1.6 * S))
    d.line(sc([(36, 78), (36, 95)]), fill=BED2, width=int(1.6 * S))
    d.line(sc([(10, 84), (118, 84)]), fill=OL, width=int(2.4 * S))
    # pegs and guy lines along the front edge
    for x in (12, 64, 116):
        d.line(sc([(x, 84), (x + (x - 64) * 0.04, 92)]), fill=ROPE2, width=int(1.2 * S))
        d.ellipse(sc([(x - 2, 91), (x + 2, 95)]), fill=WOOD2, outline=OL, width=int(1 * S))
    # the coil of rope by the right end
    for r in (9, 6, 3):
        d.ellipse(sc([(100 - r, 100 - r * 0.7), (100 + r, 100 + r * 0.7)]), outline=OL, width=int(2.6 * S))
        d.ellipse(sc([(100 - r, 100 - r * 0.7), (100 + r, 100 + r * 0.7)]), outline=ROPE, width=int(1.4 * S))
    # boots, tar to the shins
    for (x, y) in ((50, 96), (60, 99)):
        d.rounded_rectangle(sc([(x - 3.5, y - 7), (x + 3.5, y + 4)]), 2 * S, fill=BOOT, outline=OL, width=int(1.4 * S))
        d.ellipse(sc([(x - 4, y + 1), (x + 4, y + 8)]), fill=BOOT, outline=OL, width=int(1.4 * S))
        d.line(sc([(x - 2, y - 5), (x - 2, y - 1)]), fill=BOOT2, width=int(1 * S))
    return im


save(kettle(False), 'PitchKettle')
save(kettle(True), 'PitchKettleLit')
save(shelter(), 'SkimmersShelter')
print('ok')
