# Round 567 of the perfect cesspit: the salt cathedral's furnishings (PitPlacesF.cs, SaltLayout).
#   SaltFont          inside the doors on the nave's line: a deep basin cut from one block of rose salt on a fluted
#                     foot, its rim worn into a dip on one side, full to the brim with clear brine
#   SaltConfessional  in the aisle between two saints: two narrow stalls cut in the white salt like sentry boxes,
#                     each with its arched door, a fine rose-lit grille between them, a cross cut over the top
#   MinersTools       against a gallery wall in the old workings: a pick leaned up with its haft worn pale, a lamp on
#                     a hook, a dented lunch tin with its lid on, the salt grown over all of it in white fur
#   128x128 each, drawn at 4x and brought down.
#   python art_salt567.py "<staged Textures>/OpenSeas/Cesspit/Features"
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



ROSE, ROSED, ROSEL = (226, 170, 166, 255), (170, 112, 110, 255), (246, 214, 208, 255)
WHITE, WHITED, WHITEL = (236, 232, 222, 255), (186, 178, 164, 255), (252, 250, 244, 255)
BRINE = (150, 196, 200, 230)


def fur(d, rnd, box, n=40):
    x0, y0, x1, y1 = box
    for _ in range(n):
        x, y = rnd.uniform(x0, x1), rnd.uniform(y0, y1)
        d.line(sc([(x, y), (x + rnd.uniform(-1.2, 1.2), y - rnd.uniform(1, 2.6))]), fill=(250, 250, 246, 220), width=lw(0.7))


def font():
    rnd = random.Random(5671)
    im = new()
    shadow(im, (22, 86, 108, 122))
    d = ImageDraw.Draw(im)
    # the fluted foot
    d.polygon(sc([(46, 112), (82, 112), (76, 76), (52, 76)]), fill=ROSE, outline=OL)
    for k in range(5):
        x = 54 + k * 5
        d.line(sc([(x, 80), (x - 2 + k, 110)]), fill=ROSED, width=lw(1))
    d.ellipse(sc([(40, 104), (88, 118)]), fill=ROSE, outline=OL)
    d.ellipse(sc([(44, 106), (84, 114)]), fill=ROSEL)
    # the basin: a deep bowl seen from a little above, the brine inside it
    d.ellipse(sc([(14, 28), (114, 86)]), fill=ROSE, outline=OL)
    d.chord(sc([(14, 40), (114, 86)]), 0, 180, fill=ROSED)
    d.ellipse(sc([(22, 32), (106, 72)]), fill=ROSED, outline=OL)                   # the inner wall
    d.ellipse(sc([(26, 38), (102, 72)]), fill=BRINE)                               # the brine, to the brim
    d.arc(sc([(34, 42), (70, 62)]), 190, 290, fill=(230, 250, 250, 220), width=lw(1.6))
    for k in range(4):
        x = 40 + k * 14
        d.ellipse(sc([(x - 1.2, 54 + (k % 2) * 4), (x + 1.2, 56.4 + (k % 2) * 4)]), fill=(240, 252, 252, 200))
    # the dip worn in the rim where the hands went
    d.chord(sc([(84, 28), (104, 42)]), 180, 360, fill=ROSEL)
    d.arc(sc([(84, 28), (104, 42)]), 180, 360, fill=OL, width=lw(1))
    # hopper crystals grown on the rim
    for k in range(6):
        a = math.radians(200 + k * 24); x, y = 64 + math.cos(a) * 50, 57 + math.sin(a) * 29
        d.rectangle(sc([(x - 2, y - 2), (x + 2, y + 2)]), fill=WHITEL, outline=WHITED)
    return im


def confessional():
    rnd = random.Random(5672)
    im = new()
    shadow(im, (10, 100, 118, 124))
    d = ImageDraw.Draw(im)
    # the block cut in the salt, two stalls side by side
    d.polygon(sc([(10, 116), (118, 116), (118, 34), (10, 34)]), fill=WHITE, outline=OL)
    d.polygon(sc([(10, 34), (118, 34), (106, 22), (22, 22)]), fill=WHITEL, outline=OL)   # the top, cut back
    for (x0, x1) in ((16, 54), (74, 112)):
        # an arched door
        d.rectangle(sc([(x0, 58), (x1, 114)]), fill=(150, 112, 80, 255), outline=OL)
        d.pieslice(sc([(x0, 40), (x1, 76)]), 180, 360, fill=(150, 112, 80, 255), outline=OL)
        d.line(sc([(x0 + 1, 58), (x1 - 1, 58)]), fill=(150, 112, 80, 255), width=lw(2))
        for k in range(1, 4):
            x = x0 + (x1 - x0) * k / 4
            d.line(sc([(x, 50 if k == 2 else 54), (x, 113)]), fill=(110, 80, 56, 255), width=lw(0.8))
        d.ellipse(sc([(x1 - 8, 84), (x1 - 4, 88)]), fill=(200, 170, 90, 255), outline=OL)      # the latch
    # the grille between them, rose-lit
    g = new(); gd = ImageDraw.Draw(g)
    gd.rectangle(sc([(56, 50), (72, 96)]), fill=(255, 190, 170, 160))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.rectangle(sc([(57, 52), (71, 94)]), fill=ROSEL, outline=OL)
    for k in range(5): d.line(sc([(59 + k * 3, 52), (59 + k * 3, 94)]), fill=WHITED, width=lw(0.8))
    for k in range(7): d.line(sc([(57, 56 + k * 6), (71, 56 + k * 6)]), fill=WHITED, width=lw(0.8))
    # a cross cut over the top
    d.line(sc([(64, 24), (64, 36)]), fill=WHITED, width=lw(2.4))
    d.line(sc([(59, 28), (69, 28)]), fill=WHITED, width=lw(2.4))
    fur(d, rnd, (12, 36, 116, 114), 30)
    return im


def tools():
    rnd = random.Random(5673)
    im = new()
    shadow(im, (10, 96, 120, 122))
    d = ImageDraw.Draw(im)
    # the gallery wall behind, salt, rough
    d.polygon(sc([(0, 0), (128, 0), (128, 40), (100, 46), (64, 42), (30, 48), (0, 44)]), fill=WHITED, outline=OL)
    for k in range(12):
        x = rnd.uniform(4, 124); y = rnd.uniform(6, 40)
        d.line(sc([(x, y), (x + rnd.uniform(4, 10), y + rnd.uniform(-2, 2))]), fill=(160, 152, 138, 255), width=lw(0.8))
    # the lamp on a hook driven into the wall
    d.line(sc([(26, 22), (26, 32)]), fill=OL, width=lw(1.6))
    d.polygon(sc([(20, 32), (32, 32), (34, 52), (18, 52)]), fill=(120, 116, 104, 255), outline=OL)
    d.rectangle(sc([(21, 36), (31, 48)]), fill=(240, 200, 120, 255), outline=OL)
    d.ellipse(sc([(24, 40), (28, 46)]), fill=(255, 240, 180, 255))
    # the pick, leaned up against the wall, its haft worn pale where the hands went
    d.line(sc([(70, 112), (92, 30)]), fill=OL, width=lw(5)); d.line(sc([(70, 112), (92, 30)]), fill=(150, 108, 66, 255), width=lw(3.2))
    d.line(sc([(76, 90), (82, 68)]), fill=(214, 186, 140, 255), width=lw(2.6))
    d.line(sc([(84, 62), (88, 46)]), fill=(214, 186, 140, 255), width=lw(2.6))
    head = [(66, 36), (90, 28), (114, 36), (112, 40), (92, 34), (70, 40)]
    d.polygon(sc(head), fill=(100, 100, 108, 255), outline=OL)
    d.line(sc([(70, 38), (110, 37)]), fill=(150, 150, 158, 255), width=lw(1))
    # the lunch tin, dented, its lid on
    d.rounded_rectangle(sc([(20, 86), (56, 112)]), radius=int(3 * S), fill=(110, 120, 100, 255), outline=OL, width=lw(1))
    d.rounded_rectangle(sc([(18, 80), (58, 90)]), radius=int(2 * S), fill=(130, 140, 118, 255), outline=OL, width=lw(1))
    d.arc(sc([(30, 72), (46, 86)]), 180, 360, fill=OL, width=lw(1.6))
    d.chord(sc([(38, 96), (50, 108)]), 100, 260, fill=(90, 100, 82, 255))
    # the salt fur grown over everything
    fur(d, rnd, (18, 78, 58, 112), 22)
    fur(d, rnd, (64, 28, 114, 110), 18)
    fur(d, rnd, (18, 30, 34, 52), 8)
    for k in range(10):
        x = rnd.uniform(14, 120); y = rnd.uniform(110, 118)
        d.rectangle(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=WHITEL, outline=WHITED)
    return im


save(font(), 'SaltFont')
save(confessional(), 'SaltConfessional')
save(tools(), 'MinersTools')
print('ok')
