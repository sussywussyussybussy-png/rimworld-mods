# Round 172 of the perfect cesspit: the twilight shelf gets the gear the trawlers lost on it. 128x128 each.
#   GhostNet.png   (1x1, drawn at 1.6) a tangle of lost trawl net heaped on the slate, green twine gone grey, a few
#                  cork floats still on its head rope, a fish caught in it, silver, and a crab.
#   TrawlDoor.png  (2x1, drawn at 2.6: the door fills the middle band of the square) a trawl door (an otter board)
#                  lying flat where it tore loose: an oblong of heavy planks bound in iron, the steel shoe along its
#                  foot worn bright, the bracket and the chain to the warp, rust and a little weed.
#   python art_twilight.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = sys.argv[1]
S = 4
OL = (26, 30, 36, 255)
TWINE, TWINE2 = (118, 130, 112, 255), (86, 96, 84, 255)
CORK = (196, 150, 90, 255)
WOOD, WOOD2 = (110, 84, 60, 255), (80, 60, 42, 255)
IRON, RUST, BRIGHT = (70, 72, 78, 255), (150, 80, 46, 255), (190, 196, 204, 255)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


# ---------------------------------------------------------------- the ghost net
im, d = canvas()
rnd = random.Random(5)
body = []
for i in range(30):
    a = i / 30 * 2 * math.pi
    rr = 1 + 0.18 * math.sin(a * 3 + 0.7) + 0.1 * math.sin(a * 7)
    body.append((64 + 52 * rr * math.cos(a), 70 + 38 * rr * math.sin(a)))
d.polygon(sc([(x + 3, y + 6) for x, y in body]), fill=(20, 24, 30, 90))
d.polygon(sc(body), fill=(70, 78, 70, 200), outline=None)
# the mesh: two sets of wavy lines crossing, clipped to the heap
mask = Image.new('L', im.size, 0)
ImageDraw.Draw(mask).polygon(sc(body), fill=255)
mesh = Image.new('RGBA', im.size, (0, 0, 0, 0))
g = ImageDraw.Draw(mesh)
for k in range(-6, 22):
    pts = [(x, 6 * k + 4 * math.sin(x * 0.12 + k) + x * 0.35) for x in range(0, 130, 6)]
    g.line(sc(pts), fill=TWINE if k % 2 else TWINE2, width=int(1.6 * S), joint='curve')
    pts = [(x, 6 * k + 4 * math.sin(x * 0.1 - k) - x * 0.35 + 40) for x in range(0, 130, 6)]
    g.line(sc(pts), fill=TWINE2 if k % 2 else TWINE, width=int(1.6 * S), joint='curve')
im.paste(mesh, (0, 0), Image.composite(mesh, Image.new('RGBA', im.size, (0, 0, 0, 0)), mask).split()[3])
d = ImageDraw.Draw(im)
# folds: darker ridges
for k in range(5):
    x = rnd.uniform(24, 100)
    d.line(sc([(x, 44), (x + rnd.uniform(-10, 10), 70), (x + rnd.uniform(-10, 10), 98)]), fill=(50, 58, 52, 255), width=int(2.4 * S), joint='curve')
# the head rope with cork floats
rope = [(14, 60), (34, 46), (58, 40), (84, 44), (108, 56)]
d.line(sc(rope), fill=OL, width=int(3.4 * S), joint='curve')
d.line(sc(rope), fill=(150, 130, 96, 255), width=int(1.8 * S), joint='curve')
for (x, y) in ((24, 53), (46, 42), (72, 41), (96, 49)):
    d.ellipse(sc([(x - 5, y - 3.5), (x + 5, y + 3.5)]), fill=CORK, outline=OL, width=int(1.5 * S))
# a fish caught in it, and a crab
d.polygon(sc([(46, 78), (64, 70), (80, 76), (64, 84)]), fill=(196, 204, 212, 255), outline=OL, width=int(1.5 * S))
d.polygon(sc([(80, 76), (90, 68), (88, 84)]), fill=(170, 178, 188, 255), outline=OL, width=int(1.5 * S))
d.ellipse(sc([(50, 75), (54, 79)]), fill=OL)
for k in range(3): d.line(sc([(56 + k * 7, 70), (60 + k * 7, 86)]), fill=TWINE2, width=int(1.2 * S))   # the twine over it
d.ellipse(sc([(26, 82), (38, 92)]), fill=(178, 70, 50, 255), outline=OL, width=int(1.5 * S))
for s in (-1, 1): d.line(sc([(32 + s * 5, 86), (32 + s * 10, 80)]), fill=OL, width=int(1.4 * S))
save(im, 'GhostNet')

# ---------------------------------------------------------------- the trawl door
im, d = canvas()
TOP, BOT = 42, 86
d.rectangle(sc([(14, TOP + 6), (118, BOT + 6)]), fill=(20, 24, 30, 90))
d.rounded_rectangle(sc([(8, TOP), (116, BOT)]), 8 * S, fill=WOOD, outline=OL, width=3 * S)     # the planks
for y in range(TOP + 9, BOT - 4, 9):
    d.line(sc([(12, y), (112, y)]), fill=WOOD2, width=int(1.6 * S))
for x in (30, 62, 94):                                                                    # iron straps across
    d.rectangle(sc([(x - 3, TOP + 1), (x + 3, BOT - 1)]), fill=IRON, outline=OL, width=S)
    for y in (TOP + 6, BOT - 6): d.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=BRIGHT)
d.rectangle(sc([(8, BOT - 6), (116, BOT)]), fill=BRIGHT, outline=OL, width=2 * S)         # the steel shoe, worn bright
# the bracket on its face and the chain to the warp
d.polygon(sc([(52, TOP + 14), (72, TOP + 14), (66, TOP + 28), (58, TOP + 28)]), fill=IRON, outline=OL, width=2 * S)
for k in range(5):
    x, y = 62 + k * 7, TOP + 20 - k * 5
    d.ellipse(sc([(x - 4, y - 2.5), (x + 4, y + 2.5)]), outline=OL, width=int(2.6 * S))
    d.ellipse(sc([(x - 4, y - 2.5), (x + 4, y + 2.5)]), outline=IRON, width=int(1.2 * S))
# rust and weed
for (x, y) in ((28, TOP + 20), (94, BOT - 14), (40, BOT - 10)):
    d.ellipse(sc([(x - 4, y - 2), (x + 4, y + 2)]), fill=RUST)
for x in (16, 22, 104, 110):
    d.line(sc([(x, TOP + 2), (x + 3, TOP - 6)]), fill=(80, 120, 80, 255), width=int(1.6 * S))
save(im, 'TrawlDoor')
print('ok')
