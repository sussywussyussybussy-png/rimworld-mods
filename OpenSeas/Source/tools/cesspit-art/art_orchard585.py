# Round 585 (14 Dec): the egg orchard's brooding stoves (squat iron orchard heaters on three legs, a stubby chimney,
# a grate glowing orange, a ring of warming eggs set on the rim in a dish of sand), its scare-thieves (an old diving
# suit stuffed with weed and hung on a cross-pole in the rows, arms out, its helmet's glass cracked, strings of tin
# lids and spent shells tied off its arms to rattle at the egg thieves) and its candling booth (2x2: a little black
# canvas booth with its flap tied back, the candling lamp glowing inside it, a rack of eggs on the bench, and a stool).
# Seen from above. 128 for 1.4, the booth for 2.5.
#   python art_orchard585.py <OpenSeas Textures>/Cesspit/Features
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


def stove():
    rnd = random.Random(5851)
    im = new()
    glow(im, 64, 66, 54, (255, 140, 60, 70), 10)
    shadow(im, (18, 26, 112, 118), 3, 110)
    d = ImageDraw.Draw(im)
    for a in (90, 210, 330):   # three iron legs splayed out under it
        ux, uy = math.cos(math.radians(a)), math.sin(math.radians(a))
        d.line(sc([(64 + ux * 30, 66 + uy * 30), (64 + ux * 44, 66 + uy * 44)]), fill=OL, width=lw(4.4))
        d.line(sc([(64 + ux * 30, 66 + uy * 30), (64 + ux * 44, 66 + uy * 44)]), fill=IRONL, width=lw(2.4))
    d.ellipse(sc([(20, 22), (108, 110)]), fill=IRON, outline=OL, width=lw(1.4))          # the rim, a wide dish
    d.ellipse(sc([(26, 28), (102, 104)]), fill=SAND, outline=SANDD, width=lw(1))         # a ring of sand on it
    for k in range(9):   # the warming eggs set round in the sand
        a = k * 2 * math.pi / 9 + 0.2
        egg(d, 64 + math.cos(a) * 30, 66 + math.sin(a) * 30, 5.4, a + 1.57)
    d.ellipse(sc([(42, 44), (86, 88)]), fill=IROND, outline=OL, width=lw(1.2))          # the fire box
    glow(im, 64, 66, 18, (255, 160, 60, 220), 3)
    d = ImageDraw.Draw(im)
    for k in range(5):   # the grate's bars over the coals
        y = 52 + k * 7
        d.line(sc([(46 + abs(2 - k) * 2, y), (82 - abs(2 - k) * 2, y)]), fill=OL, width=lw(1.8))
    for _ in range(14):
        x, y = rnd.uniform(50, 78), rnd.uniform(52, 82)
        d.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=rnd.choice([EMBER, EMBERL]))
    d.ellipse(sc([(76, 30), (92, 46)]), fill=IRONL, outline=OL, width=lw(1.2))         # the stubby chimney, seen down its throat
    d.ellipse(sc([(80, 34), (88, 42)]), fill=IROND)
    save(im, 'BroodingStove')


def scarethief():
    rnd = random.Random(5852)
    im = new()
    shadow(im, (20, 40, 110, 110), 3, 90)
    d = ImageDraw.Draw(im)
    # the cross-pole: the upright seen end-on under the body, the arm pole across
    d.line(sc([(10, 56), (118, 56)]), fill=OL, width=lw(4)); d.line(sc([(10, 56), (118, 56)]), fill=WOOD, width=lw(2.4))
    # strings of tin lids and spent shells hanging off the arms, swinging out
    for x0 in (18, 30, 98, 110):
        pts = [(x0, 56)]
        for k in range(1, 4): pts.append((x0 + rnd.uniform(-3, 3), 56 + k * 12))
        d.line(sc(pts), fill=(210, 200, 170, 255), width=lw(0.8))
        for k, (x, y) in enumerate(pts[1:]):
            if (k + x0) % 2:
                d.ellipse(sc([(x - 5, y - 5), (x + 5, y + 5)]), fill=TIN, outline=OL, width=lw(0.8))
                d.ellipse(sc([(x - 2, y - 2), (x + 2, y + 2)]), outline=TIND, width=lw(0.6))
            else:
                d.polygon(sc([(x - 5, y + 4), (x, y - 6), (x + 5, y + 4)]), fill=EGG, outline=EGGD)   # a spent egg shell, split
                d.line(sc([(x - 3, y + 1), (x - 1, y - 1), (x + 1, y + 2), (x + 3, y)]), fill=EGGD, width=lw(0.6))
    # the old suit, stuffed with weed, arms out along the pole
    for s in (-1, 1):
        d.line(sc([(64 + s * 14, 58), (64 + s * 40, 56)]), fill=OL, width=lw(12)); d.line(sc([(64 + s * 14, 58), (64 + s * 40, 56)]), fill=SUIT, width=lw(9.6))
        d.ellipse(sc([(64 + s * 44 - 6, 50), (64 + s * 44 + 6, 62)]), fill=SUITD, outline=OL, width=lw(1))      # the glove
        for k in range(2): d.line(sc([(64 + s * (22 + k * 10), 52), (64 + s * (22 + k * 10), 62)]), fill=SUITD, width=lw(1))
    d.rounded_rectangle(sc([(46, 54), (82, 104)]), radius=10 * S, fill=SUIT, outline=OL, width=lw(1.4))   # the body
    d.line(sc([(64, 60), (64, 100)]), fill=SUITD, width=lw(1))
    for k in range(3): d.line(sc([(50, 70 + k * 10), (78, 70 + k * 10)]), fill=SUITL, width=lw(0.8))
    for _ in range(6):   # weed poking out of a split seam
        x, y = rnd.uniform(52, 76), rnd.uniform(90, 104)
        d.line(sc([(x, y), (x + rnd.uniform(-4, 4), y + rnd.uniform(4, 9))]), fill=(80, 120, 60, 255), width=lw(1))
    # the helmet: brass, round, its front glass cracked
    d.ellipse(sc([(46, 22), (82, 58)]), fill=BRASS, outline=OL, width=lw(1.4))
    d.ellipse(sc([(52, 28), (76, 52)]), fill=GLASS, outline=BRASSD, width=lw(1.4))
    d.line(sc([(56, 32), (63, 40), (60, 47)]), fill=(240, 250, 252, 255), width=lw(0.9))
    d.line(sc([(63, 40), (71, 36)]), fill=(240, 250, 252, 255), width=lw(0.9))
    for a in range(0, 360, 45):
        x, y = 64 + math.cos(math.radians(a)) * 16, 40 + math.sin(math.radians(a)) * 16
        d.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=BRASSD)
    save(im, 'ScareThief')


def booth():
    rnd = random.Random(5853)
    im = new()
    shadow(im, (10, 14, 122, 124), 4, 110)
    d = ImageDraw.Draw(im)
    # the black canvas booth, a small square tent, its ridge across
    d.polygon(sc([(14, 18), (114, 18), (118, 110), (10, 110)]), fill=CANV, outline=OL)
    d.line(sc([(12, 64), (116, 64)]), fill=CANVL, width=lw(1.6))                          # the ridge
    for k in range(5): d.line(sc([(20 + k * 22, 20), (18 + k * 22, 62)]), fill=CANVD, width=lw(0.9))
    for k in range(5): d.line(sc([(18 + k * 22, 66), (16 + k * 22, 108)]), fill=CANVD, width=lw(0.9))
    for (x, y) in ((10, 110), (118, 110), (14, 18), (114, 18)):   # guy lines and pegs
        ox = -8 if x < 64 else 8; oy = -8 if y < 64 else 8
        d.line(sc([(x, y), (x + ox, y + oy)]), fill=(200, 190, 170, 255), width=lw(0.8))
        d.ellipse(sc([(x + ox - 1.6, y + oy - 1.6), (x + ox + 1.6, y + oy + 1.6)]), fill=WOODD)
    # the flap tied back at the front (south), the inside showing: the lamp's glow, the bench, the rack of eggs
    d.polygon(sc([(40, 110), (88, 110), (82, 76), (46, 76)]), fill=(30, 22, 18, 255), outline=OL)
    glow(im, 64, 90, 22, (255, 200, 110, 200), 5)
    d = ImageDraw.Draw(im)
    d.rectangle(sc([(48, 80), (80, 86)]), fill=WOOD, outline=OL)                          # the bench
    for k in range(5): egg(d, 52 + k * 6, 83, 2.6, 1.57)
    d.ellipse(sc([(58, 88), (70, 100)]), fill=BRASS, outline=OL, width=lw(1))             # the candling lamp, its hole lit
    d.ellipse(sc([(62, 92), (66, 96)]), fill=(255, 240, 190, 255))
    d.polygon(sc([(40, 110), (30, 84), (46, 76)]), fill=CANVL, outline=OL)                # the flap rolled to the side
    d.line(sc([(32, 92), (40, 90)]), fill=(200, 180, 120, 255), width=lw(1.2))
    d.ellipse(sc([(92, 92), (104, 104)]), fill=WOOD, outline=OL, width=lw(1))             # the stool outside
    d.ellipse(sc([(95, 95), (101, 101)]), fill=WOODD)
    save(im, 'CandlingBooth')


stove(); scarethief(); booth()
