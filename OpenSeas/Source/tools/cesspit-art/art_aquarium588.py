# Round 588 (14 Dec): the upturned aquarium's feed carts (a keeper's iron cart on two wheels with a bucket of
# shrimp, a bucket of greens and a long-handled scoop across it), its stepping stools (a worn wooden two-step stool,
# a child's footprints in the silt on it), its gift stands (a little stall of shelves: glass fish, shells, a rack of
# postcards of the tanks, a cash tin) and its shell cases (a glass-topped case on legs, shells laid out on blue
# velvet, each with its little card). Seen from above. 128.
#   python art_aquarium588.py <OpenSeas Textures>/Cesspit/Features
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



VELVET, VELVETD = (50, 70, 130, 255), (30, 42, 86, 255)
SHELLS = [(240, 220, 200, 255), (230, 170, 140, 255), (250, 240, 230, 255), (200, 150, 110, 255), (240, 200, 210, 255)]
GLASSF = [(120, 200, 230, 220), (240, 160, 80, 220), (200, 120, 220, 220), (120, 220, 160, 220)]
SHRIMP, GREENS = (230, 120, 100, 255), (80, 150, 80, 255)


def cart():
    rnd = random.Random(5881)
    im = new(); shadow(im, (16, 30, 114, 104), 4, 100)
    d = ImageDraw.Draw(im)
    for y in (32, 92): d.rounded_rectangle(sc([(40, y - 6), (88, y + 6)]), radius=3 * S, fill=(40, 40, 42, 255), outline=OL)   # the two wheels, seen from above
    d.rectangle(sc([(26, 38), (102, 86)]), fill=IRON, outline=OL, width=lw(1.6))
    d.rectangle(sc([(30, 42), (98, 82)]), fill=IROND)
    d.line(sc([(102, 50), (120, 50)]), fill=OL, width=lw(3.4)); d.line(sc([(102, 74), (120, 74)]), fill=OL, width=lw(3.4))     # the handles
    d.line(sc([(120, 48), (120, 76)]), fill=IRONL, width=lw(3))
    for bx, col in ((48, SHRIMP), (80, GREENS)):
        d.ellipse(sc([(bx - 15, 47), (bx + 15, 77)]), fill=(150, 154, 158, 255), outline=OL, width=lw(1.2))
        d.ellipse(sc([(bx - 12, 50), (bx + 12, 74)]), fill=col)
        for _ in range(10):
            x, y = bx + rnd.uniform(-9, 9), 62 + rnd.uniform(-8, 8)
            d.ellipse(sc([(x - 2.4, y - 1.6), (x + 2.4, y + 1.6)]), fill=tuple(max(0, c - 40) for c in col[:3]) + (255,))
    d.line(sc([(20, 30), (100, 90)]), fill=OL, width=lw(3)); d.line(sc([(20, 30), (100, 90)]), fill=(170, 130, 80, 255), width=lw(1.8))   # the scoop's long handle
    d.ellipse(sc([(12, 22), (28, 36)]), fill=(150, 154, 158, 255), outline=OL)
    save(im, 'FeedCart')


def stool():
    im = new(); shadow(im, (34, 34, 96, 98), 3, 100)
    d = ImageDraw.Draw(im)
    d.rectangle(sc([(36, 30), (92, 94)]), fill=WOODD, outline=OL, width=lw(1.4))                     # the lower step
    d.rectangle(sc([(36, 30), (92, 62)]), fill=WOOD, outline=OL, width=lw(1.4))                      # the upper step
    for y in (40, 50, 72, 84): d.line(sc([(40, y), (88, y)]), fill=(120, 84, 50, 255), width=lw(0.8))
    d.ellipse(sc([(56, 40), (72, 50)]), fill=(180, 140, 100, 255))                                   # worn pale in the middle
    for x, y in ((52, 76), (68, 80)):                                                                # small footprints in the silt on the step
        d.ellipse(sc([(x - 4, y - 6), (x + 4, y + 6)]), fill=(150, 134, 110, 200))
        for k in range(4): d.ellipse(sc([(x - 4 + k * 2.4, y - 9), (x - 2.6 + k * 2.4, y - 7.4)]), fill=(150, 134, 110, 200))
    save(im, 'SteppingStool')


def giftstand():
    rnd = random.Random(5883)
    im = new(); shadow(im, (12, 18, 116, 116), 4, 100)
    d = ImageDraw.Draw(im)
    d.rectangle(sc([(14, 20), (114, 108)]), fill=WOOD, outline=OL, width=lw(1.6))
    for y in (24, 52, 80):                                                                            # three shelves
        d.rectangle(sc([(18, y), (110, y + 24)]), fill=WOODD, outline=OL, width=lw(1))
    for k in range(9):                                                                               # glass fish on the top shelf
        x = 24 + k * 10
        c = GLASSF[k % 4]
        d.polygon(sc([(x - 4, 36), (x + 3, 32), (x + 5, 36), (x + 3, 40)]), fill=c, outline=OL)
        d.polygon(sc([(x - 4, 36), (x - 7, 33), (x - 7, 39)]), fill=c, outline=OL)
    for k in range(10):                                                                              # shells on the middle shelf
        x = 24 + k * 9; c = rnd.choice(SHELLS)
        d.ellipse(sc([(x - 4, 59), (x + 4, 67)]), fill=c, outline=OL)
        d.line(sc([(x, 59), (x, 67)]), fill=(170, 130, 110, 255), width=lw(0.6))
    for k in range(6):                                                                               # postcards of the tanks
        x = 24 + k * 15
        d.rectangle(sc([(x, 84), (x + 12, 100)]), fill=(236, 232, 220, 255), outline=OL)
        d.rectangle(sc([(x + 2, 86), (x + 10, 94)]), fill=(70, 130, 160, 255))
        d.ellipse(sc([(x + 4, 88), (x + 8, 91)]), fill=(240, 160, 60, 255))
    d.rectangle(sc([(92, 10), (112, 22)]), fill=(150, 30, 30, 255), outline=OL)                    # the cash tin on top
    save(im, 'GiftStand')


def shellcase():
    rnd = random.Random(5884)
    im = new(); shadow(im, (16, 26, 112, 108), 4, 100)
    d = ImageDraw.Draw(im)
    d.rectangle(sc([(18, 28), (110, 100)]), fill=WOODD, outline=OL, width=lw(1.6))
    d.rectangle(sc([(24, 34), (104, 94)]), fill=VELVET)
    for k in range(12):
        x, y = 34 + (k % 4) * 20, 44 + (k // 4) * 18
        c = rnd.choice(SHELLS)
        if k % 3 == 0:                                                                                # a spiral shell
            d.ellipse(sc([(x - 6, y - 5), (x + 6, y + 5)]), fill=c, outline=OL)
            d.arc(sc([(x - 4, y - 3), (x + 2, y + 3)]), 0, 300, fill=(150, 110, 90, 255), width=lw(0.8))
        elif k % 3 == 1:                                                                              # a scallop
            d.pieslice(sc([(x - 7, y - 6), (x + 7, y + 8)]), 200, 340, fill=c, outline=OL)
            for j in range(4): d.line(sc([(x, y + 1), (x - 5 + j * 3.3, y - 4)]), fill=(170, 120, 100, 255), width=lw(0.6))
        else:                                                                                         # a cowrie
            d.ellipse(sc([(x - 6, y - 4), (x + 6, y + 4)]), fill=c, outline=OL)
            d.line(sc([(x - 4, y), (x + 4, y)]), fill=(120, 80, 60, 255), width=lw(0.8))
        d.rectangle(sc([(x - 4, y + 7), (x + 4, y + 10)]), fill=(236, 232, 220, 255))                 # its little card
    gl = new(); ImageDraw.Draw(gl).polygon(sc([(24, 34), (60, 34), (40, 94), (24, 94)]), fill=(255, 255, 255, 40))   # the glass top's shine
    im.alpha_composite(gl)
    d = ImageDraw.Draw(im)
    d.rectangle(sc([(24, 34), (104, 94)]), outline=(200, 220, 230, 255), width=lw(1))
    save(im, 'ShellCase')


cart(); stool(); giftstand(); shellcase()
