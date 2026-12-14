# Round 589 (14 Dec): the glass garden's keepers. A glass skep (a domed straw beehive blown in pale gold glass, its
# coils showing, its glass bees still inside and one on the landing board), a glass watering can (a long-spouted can in
# clear green glass, the rose on the spout a little pierced disc), a glass birdbath (a fluted bowl on a stem, a lit
# glass bird on its rim) and the glassblower's bench (a wooden bench with a steel marver plate, blowpipes laid across it,
# a little firebrick furnace cold at one end and a half-made flower on the end of a pipe). Seen from above. 128.
#   python art_glass589.py <OpenSeas Textures>/Cesspit/Features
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



GL, GLD, GLL = (190, 230, 240, 150), (120, 170, 190, 230), (245, 252, 255, 220)
GOLDG, GOLDGD = (240, 210, 120, 190), (180, 140, 60, 230)
GREENG, GREENGD = (140, 210, 160, 170), (70, 140, 100, 230)


def glint(im, x, y, r):
    g = new(); ImageDraw.Draw(g).ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(220, 250, 255, 110))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(r * 0.6 * S)))


def skep():
    rnd = random.Random(5891)
    im = new(); shadow(im, (28, 30, 100, 102), 4, 90)
    glint(im, 64, 62, 34)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(30, 28), (98, 96)]), fill=GOLDG, outline=GOLDGD, width=lw(1.4))
    for r in (28, 22, 16, 10, 5):   # the coils, seen from above
        d.ellipse(sc([(64 - r, 62 - r), (64 + r, 62 + r)]), outline=GOLDGD, width=lw(1))
    for _ in range(9):   # glass bees inside
        x, y = 64 + rnd.uniform(-20, 20), 62 + rnd.uniform(-20, 20)
        d.ellipse(sc([(x - 2.4, y - 1.6), (x + 2.4, y + 1.6)]), fill=(250, 220, 90, 230), outline=(120, 90, 30, 255))
        d.line(sc([(x - 0.6, y - 1.6), (x - 0.6, y + 1.6)]), fill=(60, 50, 30, 255), width=lw(0.6))
    d.rectangle(sc([(56, 94), (72, 104)]), fill=GOLDG, outline=GOLDGD)   # the landing board
    d.ellipse(sc([(60, 97), (66, 101)]), fill=(250, 220, 90, 240), outline=(120, 90, 30, 255))
    d.ellipse(sc([(54, 40), (64, 50)]), fill=(255, 255, 255, 160))
    save(im, 'GlassSkep')


def can():
    im = new(); shadow(im, (24, 40, 100, 96), 3, 90)
    glint(im, 56, 68, 26)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(30, 44), (82, 92)]), fill=GREENG, outline=GREENGD, width=lw(1.4))   # the body
    d.ellipse(sc([(44, 56), (68, 80)]), fill=(200, 240, 210, 120), outline=GREENGD, width=lw(0.8))   # its filling hole
    d.line(sc([(76, 60), (110, 36)]), fill=GREENGD, width=lw(5)); d.line(sc([(76, 60), (110, 36)]), fill=GREENG, width=lw(3))   # the long spout
    d.ellipse(sc([(104, 28), (118, 42)]), fill=GREENG, outline=GREENGD)   # the rose
    for k in range(6):
        a = k * math.pi / 3
        d.ellipse(sc([(111 + math.cos(a) * 3.6 - 0.8, 35 + math.sin(a) * 3.6 - 0.8), (111 + math.cos(a) * 3.6 + 0.8, 35 + math.sin(a) * 3.6 + 0.8)]), fill=GREENGD)
    d.arc(sc([(18, 50), (50, 88)]), 100, 260, fill=GREENGD, width=lw(4))   # the handle
    d.arc(sc([(18, 50), (50, 88)]), 100, 260, fill=GREENG, width=lw(2.4))
    d.ellipse(sc([(40, 50), (50, 58)]), fill=(255, 255, 255, 170))
    save(im, 'GlassWateringCan')


def birdbath():
    im = new(); shadow(im, (26, 30, 102, 104), 4, 90)
    glint(im, 64, 64, 36)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(52, 52), (76, 76)]), fill=GLD)   # the stem, under
    pts = [(64 + math.cos(k * math.pi / 16) * (36 + (3 if k % 2 else 0)), 64 + math.sin(k * math.pi / 16) * (36 + (3 if k % 2 else 0))) for k in range(32)]
    d.polygon(sc(pts), fill=GL, outline=GLD)   # the fluted bowl
    d.ellipse(sc([(36, 36), (92, 92)]), fill=(120, 190, 220, 150), outline=GLD, width=lw(0.8))   # water in it
    for k in range(16):
        a = k * math.pi / 8
        d.line(sc([(64 + math.cos(a) * 30, 64 + math.sin(a) * 30), (64 + math.cos(a) * 38, 64 + math.sin(a) * 38)]), fill=GLL, width=lw(0.8))
    # the lit glass bird on the rim
    bx, by = 88, 40
    b = new(); ImageDraw.Draw(b).ellipse(sc([(bx - 12, by - 12), (bx + 12, by + 12)]), fill=(255, 220, 140, 120))
    im.alpha_composite(b.filter(ImageFilter.GaussianBlur(4 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(bx - 7, by - 4), (bx + 5, by + 4)]), fill=(250, 230, 170, 230), outline=GLD)
    d.ellipse(sc([(bx + 2, by - 4), (bx + 9, by + 2)]), fill=(250, 230, 170, 230), outline=GLD)
    d.polygon(sc([(bx + 9, by - 1), (bx + 13, by), (bx + 9, by + 1)]), fill=(240, 180, 80, 255))
    d.polygon(sc([(bx - 7, by), (bx - 13, by - 3), (bx - 12, by + 3)]), fill=(250, 230, 170, 230), outline=GLD)
    save(im, 'GlassBirdbath')


def blower():
    rnd = random.Random(5894)
    im = new(); shadow(im, (10, 34, 118, 100), 4, 100)
    d = ImageDraw.Draw(im)
    d.rectangle(sc([(12, 40), (100, 92)]), fill=WOOD, outline=OL, width=lw(1.6))   # the bench
    for y in (50, 62, 74, 86): d.line(sc([(16, y), (96, y)]), fill=WOODD, width=lw(0.8))
    d.rectangle(sc([(20, 46), (54, 70)]), fill=(150, 156, 164, 255), outline=OL, width=lw(1.2))   # the steel marver plate
    d.line(sc([(24, 50), (50, 50)]), fill=(200, 206, 214, 255), width=lw(1))
    d.rectangle(sc([(100, 34), (122, 98)]), fill=(150, 70, 50, 255), outline=OL, width=lw(1.4))   # the cold firebrick furnace
    for y in range(38, 96, 8): d.line(sc([(100, y), (122, y)]), fill=(100, 44, 30, 255), width=lw(0.8))
    d.ellipse(sc([(104, 58), (118, 72)]), fill=(40, 30, 30, 255), outline=OL)   # its glory hole, cold
    for k, y in enumerate((58, 76, 84)):   # blowpipes across it
        d.line(sc([(8, y + k * 2), (96, y - 4)]), fill=OL, width=lw(3)); d.line(sc([(8, y + k * 2), (96, y - 4)]), fill=(170, 176, 180, 255), width=lw(1.6))
    # a half-made flower on the end of a pipe
    fx, fy = 8, 60
    for k in range(5):
        a = k * 2 * math.pi / 5
        d.ellipse(sc([(fx + math.cos(a) * 5 - 4, fy + math.sin(a) * 5 - 4), (fx + math.cos(a) * 5 + 4, fy + math.sin(a) * 5 + 4)]), fill=(200, 160, 240, 200), outline=GLD)
    d.ellipse(sc([(fx - 2.4, fy - 2.4), (fx + 2.4, fy + 2.4)]), fill=(255, 240, 160, 255))
    for _ in range(6):   # glass offcuts and drips on the bench
        x, y = rnd.uniform(58, 94), rnd.uniform(44, 90)
        d.ellipse(sc([(x - 2, y - 1.4), (x + 2, y + 1.4)]), fill=rnd.choice([GL, GOLDG, GREENG]), outline=GLD)
    save(im, 'GlassblowerBench')


skep(); can(); birdbath(); blower()
