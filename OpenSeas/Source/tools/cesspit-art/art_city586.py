# Round 586 (14 Dec): the sunken city's market stalls (CityStall) (a counter of baskets of fruit gone to stone under a striped
# awning rotted through in places, scalloped hem, a pole at each corner), its horse troughs (a long stone trough full
# of water, a spout block with an iron ring for the reins, a coin in it), its iron lamp posts (a lantern cage on a
# scroll bracket, lit, or dark with the glass cracked) and the tables in its houses (a round table with three stools,
# three plates set and a jug, a knife left, silt on it). Seen from above. 128.
#   python art_city586.py <OpenSeas Textures>/Cesspit/Features
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

ROOT = sys.argv[1]
S = 4
W = 128 * S
OL = (24, 20, 18, 255)
IRON, IRONL, IROND = (70, 66, 64, 255), (118, 112, 106, 255), (40, 36, 34, 255)
EMBER, EMBERL = (250, 120, 40, 255), (255, 210, 120, 255)
SAND, SANDD = (214, 190, 140, 255), (170, 146, 100, 255)
EGG, EGGD, EGGL = (246, 222, 222, 230), (190, 150, 156, 255), (255, 246, 246, 255)
SUIT, SUITD, SUITL = (150, 132, 96, 255), (96, 84, 60, 255), (190, 172, 132, 255)
BRASS, BRASSD = (206, 168, 84, 255), (130, 98, 40, 255)
GLASS = (150, 190, 200, 200)
TIN, TIND = (190, 194, 198, 255), (110, 114, 120, 255)
CANV, CANVD, CANVL = (40, 40, 46, 255), (22, 22, 26, 255), (70, 70, 78, 255)
WOOD, WOODD = (150, 106, 64, 255), (96, 64, 36, 255)


def save(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(ROOT, name + '.png'))


def sc(pts): return [(x * S, y * S) for x, y in pts]
def new(): return Image.new('RGBA', (W, W), (0, 0, 0, 0))
def lw(w): return max(1, int(w * S))


def shadow(im, box, blur=3, a=90):
    s = new(); ImageDraw.Draw(s).ellipse(sc([box[:2], box[2:]]), fill=(0, 0, 0, a))
    im.alpha_composite(s.filter(ImageFilter.GaussianBlur(blur * S)))


def glow(im, x, y, r, col, blur):
    g = new(); ImageDraw.Draw(g).ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col)
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(blur * S)))


def egg(d, x, y, r, a=0.0):
    ux, uy = math.cos(a), math.sin(a)
    pts = []
    for k in range(24):
        t = k / 24 * 2 * math.pi
        rr = r * (1.0 + 0.18 * math.cos(t))
        px, py = math.cos(t) * rr * 1.25, math.sin(t) * r
        pts.append((x + px * ux - py * uy, y + px * uy + py * ux))
    d.polygon(sc(pts), fill=EGG, outline=EGGD)
    d.ellipse(sc([(x - r * 0.5, y - r * 0.6), (x - r * 0.05, y - r * 0.2)]), fill=EGGL)




STONE, STONED, STONEL = (138, 134, 124, 255), (90, 86, 80, 255), (176, 172, 160, 255)
WATER = (60, 110, 120, 230)
AWN1, AWN2 = (150, 60, 50, 255), (210, 196, 160, 255)
FRUIT = [(170, 120, 60, 255), (120, 140, 70, 255), (200, 170, 90, 255), (110, 70, 90, 255)]
PLATE = (220, 214, 200, 255)


def stall():
    rnd = random.Random(5861)
    im = new(); shadow(im, (16, 22, 116, 120), 4, 100)
    d = ImageDraw.Draw(im)
    # the counter with its baskets showing under the front of the awning
    d.rectangle(sc([(22, 70), (106, 106)]), fill=WOODD, outline=OL, width=lw(1.4))
    for k in range(4):
        x = 30 + k * 20
        d.ellipse(sc([(x - 8, 80), (x + 8, 100)]), fill=(120, 90, 50, 255), outline=OL, width=lw(1))
        for j in range(6):
            fx, fy = x + rnd.uniform(-5, 5), 90 + rnd.uniform(-6, 6)
            d.ellipse(sc([(fx - 2.4, fy - 2.4), (fx + 2.4, fy + 2.4)]), fill=FRUIT[k], outline=OL)
    # the striped awning, rotted through in places, the poles at the corners
    aw = [(14, 18), (114, 18), (110, 72), (18, 72)]
    stripes = new(); sd = ImageDraw.Draw(stripes)
    for k in range(10):
        x0 = 14 + k * 10
        sd.polygon(sc([(x0, 18), (x0 + 10, 18), (x0 + 9.6, 72), (x0 + 0.4, 72)]), fill=AWN1 if k % 2 else AWN2)
    mask = Image.new('L', (W, W), 0); md = ImageDraw.Draw(mask); md.polygon(sc(aw), fill=255)
    for _ in range(5):                                                          # holes rotted in it
        x, y, r = rnd.uniform(26, 100), rnd.uniform(28, 62), rnd.uniform(4, 8)
        md.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=0)
    stripes.putalpha(Image.composite(stripes.split()[3], Image.new('L', (W, W), 0), mask))
    im.alpha_composite(stripes)
    d = ImageDraw.Draw(im)
    d.polygon(sc(aw), outline=OL, width=lw(1.4))
    for k in range(10): d.arc(sc([(14 + k * 10, 66), (24 + k * 10, 78)]), 0, 180, fill=AWN1 if k % 2 else AWN2, width=lw(2))   # the scalloped hem
    for x, y in ((16, 20), (112, 20), (20, 104), (108, 104)): d.ellipse(sc([(x - 3, y - 3), (x + 3, y + 3)]), fill=WOOD, outline=OL)
    d.line(sc([(40, 40), (52, 36), (60, 48)]), fill=(80, 140, 110, 200), width=lw(2))   # weed grown over it
    save(im, 'CityStall')


def trough():
    im = new(); shadow(im, (14, 36, 118, 100), 4, 100)
    d = ImageDraw.Draw(im)
    d.rounded_rectangle(sc([(14, 34), (114, 94)]), radius=8 * S, fill=STONE, outline=OL, width=lw(1.6))
    d.rounded_rectangle(sc([(22, 42), (106, 86)]), radius=5 * S, fill=WATER, outline=STONED, width=lw(1.2))
    for k in range(4): d.arc(sc([(30 + k * 18, 56), (44 + k * 18, 66)]), 200, 340, fill=(140, 190, 200, 200), width=lw(1))
    d.line(sc([(16, 40), (112, 40)]), fill=STONEL, width=lw(1))
    for x in (40, 72, 98): d.line(sc([(x, 34), (x - 2, 42)]), fill=STONED, width=lw(1))   # cracks
    d.rectangle(sc([(56, 22), (72, 36)]), fill=STONE, outline=OL, width=lw(1.2))             # the spout block, and the iron ring for the reins
    d.ellipse(sc([(60, 14), (68, 22)]), outline=IRON, width=lw(1.6))
    d.ellipse(sc([(36, 62), (46, 70)]), fill=(220, 180, 60, 255), outline=OL)                 # a coin somebody threw in
    save(im, 'HorseTrough')


def lamp(lit):
    im = new(); shadow(im, (44, 46, 84, 84), 3, 100)
    if lit: glow(im, 64, 60, 30, (255, 200, 110, 150), 10)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(52, 98), (76, 112)]), fill=IROND, outline=OL)                              # the foot of the post
    d.line(sc([(64, 104), (64, 74)]), fill=OL, width=lw(5)); d.line(sc([(64, 104), (64, 74)]), fill=IRON, width=lw(3))
    d.line(sc([(64, 78), (50, 70), (64, 62)]), fill=IRON, width=lw(1.6))                       # the scroll bracket
    # the lantern cage, seen from above: a square, its glass
    d.polygon(sc([(48, 46), (80, 46), (84, 74), (44, 74)]), fill=IRON, outline=OL, width=lw(1.4))
    gl = (255, 220, 140, 255) if lit else (60, 76, 80, 255)
    d.polygon(sc([(52, 50), (76, 50), (79, 70), (49, 70)]), fill=gl)
    if lit:
        d.ellipse(sc([(58, 54), (70, 66)]), fill=(255, 250, 220, 255))
    else:
        d.line(sc([(52, 50), (66, 62), (60, 70)]), fill=(150, 170, 176, 255), width=lw(1))    # cracked
        d.line(sc([(76, 50), (68, 58)]), fill=(150, 170, 176, 255), width=lw(1))
    d.line(sc([(64, 46), (64, 74)]), fill=IROND, width=lw(1.2)); d.line(sc([(46, 60), (82, 60)]), fill=IROND, width=lw(1.2))
    d.polygon(sc([(56, 46), (64, 36), (72, 46)]), fill=IROND, outline=OL)                      # the cap
    save(im, 'StreetLamp' if lit else 'StreetLampOut')


def table():
    rnd = random.Random(5864)
    im = new(); shadow(im, (16, 18, 112, 114), 4, 100)
    d = ImageDraw.Draw(im)
    for a in (30, 150, 270):                                                                   # the stools
        x, y = 64 + 40 * math.cos(math.radians(a)), 64 + 40 * math.sin(math.radians(a))
        d.ellipse(sc([(x - 12, y - 12), (x + 12, y + 12)]), fill=WOOD, outline=OL, width=lw(1.2))
        d.ellipse(sc([(x - 8, y - 8), (x + 8, y + 8)]), outline=WOODD, width=lw(1))
    d.ellipse(sc([(30, 30), (98, 98)]), fill=WOOD, outline=OL, width=lw(1.6))                  # the round table
    for k in range(5): d.arc(sc([(36 + k * 3, 36 + k * 3), (92 - k * 3, 92 - k * 3)]), 200 + k * 20, 260 + k * 20, fill=WOODD, width=lw(0.8))
    for a in (30, 150, 270):                                                                   # three places set
        x, y = 64 + 20 * math.cos(math.radians(a)), 64 + 20 * math.sin(math.radians(a))
        d.ellipse(sc([(x - 8, y - 8), (x + 8, y + 8)]), fill=PLATE, outline=OL)
        d.ellipse(sc([(x - 5, y - 5), (x + 5, y + 5)]), outline=(180, 172, 156, 255), width=lw(0.8))
    d.ellipse(sc([(58, 58), (70, 70)]), fill=(110, 130, 120, 255), outline=OL)                 # the jug in the middle
    d.ellipse(sc([(61, 61), (67, 67)]), fill=(40, 60, 60, 255))
    d.line(sc([(80, 46), (92, 40)]), fill=(200, 200, 204, 255), width=lw(1.6))                 # a knife left by a plate
    for _ in range(14):                                                                        # silt settled on it
        x, y = rnd.uniform(34, 94), rnd.uniform(34, 94)
        if (x - 64) ** 2 + (y - 64) ** 2 < 30 ** 2: d.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=(150, 140, 120, 160))
    save(im, 'HouseTable')


stall(); trough(); lamp(True); lamp(False); table()
