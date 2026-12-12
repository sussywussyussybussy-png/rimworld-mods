# Round 171 of the perfect cesspit: the brinicle field gets what the brinicles left. 128x128 each, 1x1.
#   FrozenCatch.png    where a brinicle touched down: a round of clear blue ice on the floor, and frozen in it what the
#                      ice found as it spread: a starfish, two urchins, a little fish caught mid-turn, frost at its edge.
#   BrineCrystals.png  a crust of salt crystals grown on the rim of a brine pool: stepped white cubes, hollow-faced
#                      (hopper crystals), faintly pink, glistening, on a grey crust.
#   python art_brinicle.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = sys.argv[1]
S = 4
OL = (30, 36, 44, 255)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def icy(c, k=0.55):                       # a colour seen through ice: washed toward pale blue
    return (int(c[0] * (1 - k) + 196 * k), int(c[1] * (1 - k) + 224 * k), int(c[2] * (1 - k) + 242 * k), 255)


# ---------------------------------------------------------------- the frozen catch
im, d = canvas()
d.ellipse(sc([(10, 22), (118, 114)]), fill=(206, 230, 244, 255), outline=OL, width=3 * S)    # the round of ice
d.ellipse(sc([(18, 28), (110, 106)]), outline=(232, 244, 252, 255), width=2 * S)
# a starfish
cx, cy = 46, 62
pts = []
for i in range(10):
    a = -math.pi / 2 + i * math.pi / 5
    r = 18 if i % 2 == 0 else 7
    pts.append((cx + r * math.cos(a), cy + r * math.sin(a)))
d.polygon(sc(pts), fill=icy((232, 120, 50)), outline=icy((120, 50, 20), 0.4), width=2 * S)
for i in range(5):
    a = -math.pi / 2 + i * 2 * math.pi / 5
    for t in (5, 9, 13): d.ellipse(sc([(cx + t * math.cos(a) - 1, cy + t * math.sin(a) - 1), (cx + t * math.cos(a) + 1, cy + t * math.sin(a) + 1)]), fill=icy((250, 200, 140), 0.4))
# two urchins
for (ux, uy, r) in ((82, 52, 9), (72, 84, 7)):
    for k in range(20):
        a = k * math.pi / 10
        d.line(sc([(ux, uy), (ux + (r + 6) * math.cos(a), uy + (r + 6) * math.sin(a))]), fill=icy((80, 40, 90), 0.45), width=S)
    d.ellipse(sc([(ux - r, uy - r), (ux + r, uy + r)]), fill=icy((110, 50, 120), 0.45), outline=icy((60, 30, 70), 0.35), width=S)
# a little fish, caught mid-turn
d.polygon(sc([(30, 90), (46, 84), (56, 90), (46, 96)]), fill=icy((150, 160, 170), 0.4), outline=icy((60, 70, 80), 0.3), width=S)
d.polygon(sc([(56, 90), (64, 84), (62, 96)]), fill=icy((150, 160, 170), 0.4), outline=icy((60, 70, 80), 0.3), width=S)
d.ellipse(sc([(34, 88), (37, 91)]), fill=icy((20, 20, 30), 0.3))
# cracks and frost
d.line(sc([(20, 48), (36, 40), (44, 30)]), fill=(240, 250, 255, 255), width=int(1.4 * S))
d.line(sc([(96, 96), (88, 78), (104, 70)]), fill=(240, 250, 255, 255), width=int(1.2 * S))
rnd = random.Random(3)
for k in range(26):
    a = rnd.uniform(0, 2 * math.pi)
    x, y = 64 + 54 * math.cos(a), 68 + 46 * math.sin(a)
    for j in range(3):
        b = a + (j - 1) * 0.7
        d.line(sc([(x, y), (x + 4 * math.cos(b), y + 4 * math.sin(b))]), fill=(246, 252, 255, 255), width=S)
d.arc(sc([(22, 30), (72, 70)]), 200, 260, fill=(255, 255, 255, 255), width=int(2.4 * S))    # the shine
save(im, 'FrozenCatch')

# ---------------------------------------------------------------- the brine crystals
im, d = canvas()
d.ellipse(sc([(12, 84), (118, 120)]), fill=(26, 28, 32, 80))
d.polygon(sc([(14, 100), (30, 86), (58, 90), (84, 82), (114, 94), (108, 110), (66, 116), (20, 112)]), fill=(150, 150, 152, 255), outline=OL, width=2 * S)   # the crust


def cube(x, y, s, tint):
    top = [(x, y - s * 0.5), (x + s, y - s), (x + 2 * s, y - s * 0.5), (x + s, y)]
    left = [(x, y - s * 0.5), (x + s, y), (x + s, y + s), (x, y + s * 0.5)]
    right = [(x + s, y), (x + 2 * s, y - s * 0.5), (x + 2 * s, y + s * 0.5), (x + s, y + s)]
    d.polygon(sc(left), fill=(222, 218, 222, 255) if not tint else (236, 214, 220, 255), outline=OL, width=int(1.6 * S))
    d.polygon(sc(right), fill=(192, 192, 200, 255) if not tint else (212, 188, 198, 255), outline=OL, width=int(1.6 * S))
    d.polygon(sc(top), fill=(250, 250, 252, 255), outline=OL, width=int(1.6 * S))
    # the hopper face: a stepped hollow in the top
    h = [(x + s * 0.5, y - s * 0.5), (x + s, y - s * 0.75), (x + s * 1.5, y - s * 0.5), (x + s, y - s * 0.25)]
    d.polygon(sc(h), fill=(214, 220, 230, 255), outline=(170, 176, 190, 255))


for (x, y, s, t) in sorted(((52, 84, 16, False), (26, 96, 12, True), (80, 96, 12, False), (40, 74, 9, True), (84, 78, 8, True), (16, 104, 7, False), (100, 104, 7, True), (60, 106, 8, False)), key=lambda q: q[1]):
    cube(x, y, s, t)
for (x, y) in ((62, 62), (36, 82), (92, 82), (22, 92)):                                     # glints
    d.line(sc([(x - 3, y), (x + 3, y)]), fill=(255, 255, 255, 255), width=S)
    d.line(sc([(x, y - 3), (x, y + 3)]), fill=(255, 255, 255, 255), width=S)
save(im, 'BrineCrystals')
print('ok')
