# Round 564 of the perfect cesspit: the pressing dark's squeezes (PitPlacesG.cs, DarkLayout).
#   DitchedTank      at a squeeze in a branch tunnel: an air tank and a weight belt a diver shed to get through, the
#                    tank dented, its harness straps trailing, the belt's lead blocks in a row on the silt
#   CrushedLantern   along the main tunnels: a diver's brass lantern the pressure got, its glass imploded into a
#                    glittering heap inside the bent cage, the wick still in it
#   LastWords        at a far dead end: a slab of slate leaned against the wall, scratched all over with a knife in a
#                    hurried hand, the knife lying under it, a burnt-out light beside
#   128x128 each, drawn at 4x and brought down.
#   python art_dark564.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops

ROOT = sys.argv[1]
S = 4
W = 128 * S
OL = (22, 22, 26, 255)


def save(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(ROOT, name + '.png'))


def sc(pts): return [(x * S, y * S) for x, y in pts]
def new(): return Image.new('RGBA', (W, W), (0, 0, 0, 0))
def lw(w): return max(1, int(w * S))


def shadow(im, box, a=110):
    l = new(); ImageDraw.Draw(l).ellipse(sc([box[:2], box[2:]]), fill=(10, 10, 14, a))
    im.alpha_composite(l.filter(ImageFilter.GaussianBlur(3 * S)))


TANK, TANKD, TANKL = (196, 170, 60, 255), (126, 104, 30, 255), (240, 220, 140, 255)
STRAP = (60, 62, 70, 255)
LEAD, LEADD = (110, 114, 124, 255), (70, 72, 80, 255)


def ditched_tank():
    rnd = random.Random(5641)
    im = new()
    shadow(im, (14, 76, 120, 112))
    d = ImageDraw.Draw(im)
    # the weight belt laid out along the silt, its lead blocks in a row, the buckle open
    belt = [(12, 100), (40, 104), (70, 102), (100, 106), (118, 102)]
    d.line(sc(belt), fill=OL, width=lw(5)); d.line(sc(belt), fill=STRAP, width=lw(3.4))
    for k in range(5):
        x = 22 + k * 20; y = 101 + (2 if k % 2 else 0)
        d.rounded_rectangle(sc([(x - 6, y - 5), (x + 6, y + 5)]), radius=int(1.6 * S), fill=LEAD, outline=OL, width=lw(1))
        d.line(sc([(x - 4, y - 3), (x + 3, y - 3)]), fill=(150, 154, 164, 255), width=lw(0.8))
    d.rectangle(sc([(114, 96), (124, 108)]), outline=(200, 200, 206, 255), width=lw(1.6))
    # the tank, lying on its side and dented, its valve and the hose
    body = [(20, 58), (96, 50), (104, 54), (106, 74), (100, 80), (24, 86), (16, 80), (14, 64)]
    d.polygon(sc(body), fill=TANK, outline=OL)
    d.line(sc([(22, 62), (98, 55)]), fill=TANKL, width=lw(2.4))
    d.line(sc([(26, 82), (100, 76)]), fill=TANKD, width=lw(3))
    d.chord(sc([(52, 54), (72, 70)]), 200, 340, fill=TANKD)            # the dent
    d.arc(sc([(52, 54), (72, 70)]), 200, 340, fill=OL, width=lw(1))
    d.rectangle(sc([(104, 58), (114, 70)]), fill=(150, 150, 156, 255), outline=OL)
    d.ellipse(sc([(112, 54), (122, 64)]), fill=(180, 60, 50, 255), outline=OL)
    hose = [(118, 64), (124, 74), (116, 86), (106, 92)]
    d.line(sc(hose), fill=OL, width=lw(3.6)); d.line(sc(hose), fill=(30, 30, 34, 255), width=lw(2.2))
    # harness straps trailing off it
    for (a, b) in (((40, 56), (32, 30)), ((76, 52), (84, 28))):
        pts = [a, ((a[0] + b[0]) / 2 + rnd.uniform(-6, 6), (a[1] + b[1]) / 2), b]
        d.line(sc(pts), fill=OL, width=lw(4.2)); d.line(sc(pts), fill=STRAP, width=lw(2.8))
        d.rectangle(sc([(b[0] - 3, b[1] - 2), (b[0] + 3, b[1] + 2)]), fill=(190, 190, 196, 255), outline=OL)
    for _ in range(14):                                                    # grit on it
        x, y = rnd.uniform(20, 100), rnd.uniform(58, 82)
        d.ellipse(sc([(x - 0.7, y - 0.7), (x + 0.7, y + 0.7)]), fill=(150, 130, 70, 255))
    return im


BRASS, BRASSD, BRASSL = (200, 156, 70, 255), (130, 96, 40, 255), (240, 210, 130, 255)


def crushed_lantern():
    rnd = random.Random(5642)
    im = new()
    shadow(im, (24, 88, 108, 118))
    d = ImageDraw.Draw(im)
    # the heap of imploded glass inside, glittering
    for _ in range(70):
        x, y = 64 + rnd.gauss(0, 13), 92 + rnd.gauss(0, 5)
        r = rnd.uniform(1.2, 3.2)
        a = rnd.uniform(0, 6.28)
        pts = [(x + math.cos(a + k * 2.1) * r, y + math.sin(a + k * 2.1) * r * 0.7) for k in range(3)]
        d.polygon(sc(pts), fill=rnd.choice([(200, 226, 236, 255), (160, 196, 210, 255), (236, 246, 250, 255)]), outline=(90, 110, 120, 255))
    # the bent cage: the base, the top and the wires, crumpled inward on one side
    d.ellipse(sc([(36, 92), (92, 106)]), fill=BRASSD, outline=OL)
    d.ellipse(sc([(40, 90), (88, 102)]), outline=BRASS, width=lw(2.4))
    d.polygon(sc([(46, 38), (78, 34), (84, 44), (44, 48)]), fill=BRASS, outline=OL)      # the top, knocked askew
    d.ellipse(sc([(56, 22), (68, 36)]), outline=BRASS, width=lw(2.2))                  # the ring
    for (a, b, c) in (((44, 96), (36, 70), (46, 46)), ((60, 100), (64, 72), (58, 46)), ((76, 98), (66, 74), (74, 44)), ((88, 94), (94, 70), (82, 44))):
        d.line(sc([a, b, c]), fill=OL, width=lw(3.4)); d.line(sc([a, b, c]), fill=BRASS, width=lw(2.0))
    # the wick holder still standing in the middle, the wick black
    d.rectangle(sc([(60, 80), (68, 94)]), fill=BRASSD, outline=OL)
    d.line(sc([(64, 80), (65, 72)]), fill=(20, 20, 20, 255), width=lw(1.6))
    for _ in range(8):                                                     # glints
        x, y = 64 + rnd.gauss(0, 12), 90 + rnd.gauss(0, 5)
        d.line(sc([(x - 2, y), (x + 2, y)]), fill=(255, 255, 255, 255), width=lw(0.6))
        d.line(sc([(x, y - 2), (x, y + 2)]), fill=(255, 255, 255, 255), width=lw(0.6))
    return im


SLATE, SLATED, SLATEL = (72, 78, 90, 255), (44, 48, 58, 255), (110, 118, 132, 255)
SCRATCH = (196, 204, 214, 255)


def last_words():
    rnd = random.Random(5643)
    im = new()
    shadow(im, (14, 96, 118, 122))
    d = ImageDraw.Draw(im)
    slab = [(24, 104), (18, 30), (30, 16), (98, 12), (108, 22), (106, 104)]
    d.polygon(sc(slab), fill=SLATE, outline=OL)
    d.line(sc([(22, 34), (32, 20), (98, 16)]), fill=SLATEL, width=lw(1.6))
    d.line(sc([(104, 26), (104, 102)]), fill=SLATED, width=lw(3))
    for _ in range(4):                                                     # the slate's layering
        y = rnd.uniform(30, 96)
        d.line(sc([(24, y), (60, y + rnd.uniform(-2, 2)), (102, y + rnd.uniform(-2, 2))]), fill=SLATED, width=lw(0.7))
    # the scratched writing: hurried lines of marks, smaller and wilder further down, one word ringed
    y = 28
    for row in range(9):
        x = 28 + rnd.uniform(0, 4)
        end = 98 - rnd.uniform(0, 14) - row * 1.4
        while x < end:
            wlen = rnd.uniform(4, 12)
            pts = [(x + t * wlen / 6, y + rnd.uniform(-1.6, 1.6) + row * 0.15 * math.sin(t)) for t in range(7)]
            d.line(sc(pts), fill=SCRATCH, width=lw(0.8))
            x += wlen + rnd.uniform(2, 4)
        y += 7.6 + row * 0.25
    d.ellipse(sc([(52, 50), (78, 62)]), outline=SCRATCH, width=lw(0.8))
    # the knife on the silt under it, and the dead light
    d.polygon(sc([(36, 112), (70, 108), (72, 110), (38, 115)]), fill=(200, 204, 210, 255), outline=OL)
    d.rectangle(sc([(70, 106), (88, 112)]), fill=(70, 50, 34, 255), outline=OL)
    d.rounded_rectangle(sc([(92, 100), (116, 112)]), radius=int(3 * S), fill=(60, 62, 66, 255), outline=OL)
    d.ellipse(sc([(112, 100), (120, 112)]), fill=(90, 96, 100, 255), outline=OL)
    return im


save(ditched_tank(), 'DitchedTank')
save(crushed_lantern(), 'CrushedLantern')
save(last_words(), 'LastWords')
print('ok')
