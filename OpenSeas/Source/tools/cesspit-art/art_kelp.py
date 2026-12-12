# Round 166 of the perfect cesspit: the kelp cathedral gets things to take away. 128x128 each.
#   SnaggedAnchor.png  a ship's anchor dragged down into the kelp and fouled there: an old iron anchor with its stock
#                      across, one fluke caught under the knotted roots of a holdfast, its chain going up out of sight.
#   WrackHeap.png      a heap of kelp the storms tore loose and the current piled against the trunks: tangled gold and
#                      brown blades, the golden floats among them, a little crab on top.
#   python art_kelp.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = sys.argv[1]
S = 4
OL = (30, 28, 26, 255)
IRON, IRON2, RUST = (78, 82, 88, 255), (56, 58, 64, 255), (150, 84, 48, 255)
ROOT, ROOT2 = (104, 74, 40, 255), (72, 50, 28, 255)
GOLD, BROWN, FLOAT = (178, 140, 54, 255), (122, 92, 40, 255), (222, 182, 70, 255)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def thick(d, pts, col, w):
    d.line(sc(pts), fill=OL, width=int((w + 3) * S), joint='curve')
    d.line(sc(pts), fill=col, width=int(w * S), joint='curve')


# ---------------------------------------------------------------- the snagged anchor
im, d = canvas()
d.ellipse(sc([(14, 92), (116, 122)]), fill=(26, 24, 22, 90))                           # shadow
# the holdfast: a knot of roots gripping the floor
rnd = random.Random(4)
for k in range(14):
    a = rnd.uniform(math.pi * 0.9, math.pi * 2.1)
    x0, y0 = 74 + rnd.uniform(-6, 6), 92 + rnd.uniform(-4, 4)
    pts = [(x0, y0)]
    for s in range(4):
        x0 += math.cos(a) * 7 + rnd.uniform(-2, 2); y0 += -math.sin(a) * 4 + rnd.uniform(-1, 2) + 2
        pts.append((x0, y0))
    thick(d, pts, ROOT if k % 2 else ROOT2, 3)
# the anchor: shank leaning, the ring and chain at the top, the arms and flukes at the bottom
top, bot = (44, 24), (70, 96)
thick(d, [top, bot], IRON, 7)
thick(d, [(26, 34), (62, 16)], (116, 84, 52, 255), 6)                                   # the wooden stock, across
d.ellipse(sc([(38, 10), (50, 22)]), outline=OL, width=int(4.5 * S))
d.ellipse(sc([(38, 10), (50, 22)]), outline=IRON, width=int(2.5 * S))
arm = [(42, 82), (54, 98), (70, 96), (88, 92), (98, 76)]
thick(d, arm, IRON, 6)
d.polygon(sc([(36, 72), (48, 80), (42, 90)]), fill=IRON2, outline=OL, width=2 * S)      # the free fluke
d.polygon(sc([(92, 70), (106, 72), (98, 84)]), fill=IRON2, outline=OL, width=2 * S)     # the caught one
for k in range(4):                                                                     # roots over the caught fluke
    x = 90 + k * 4
    thick(d, [(x, 64), (x + 2, 74), (x - 1, 86)], ROOT, 2.5)
for (x, y) in ((56, 52), (63, 70), (48, 36), (80, 94)):                                 # rust
    d.ellipse(sc([(x - 3, y - 2), (x + 3, y + 2)]), fill=RUST)
# the chain going up out of sight, link by link
for k in range(4):
    x, y = 42 - k * 2.5, 8 - k * 6
    if k % 2: d.rectangle(sc([(x - 1, y - 3.5), (x + 1, y + 3.5)]), fill=IRON2, outline=OL, width=S)
    else:
        d.ellipse(sc([(x - 3, y - 3.8), (x + 3, y + 3.8)]), outline=OL, width=int(3.4 * S))
        d.ellipse(sc([(x - 3, y - 3.8), (x + 3, y + 3.8)]), outline=IRON, width=int(1.6 * S))
# a blade of kelp caught on the stock, trailing in the current
blade = [(58, 20)] + [(58 + t * 4, 20 + math.sin(t * 0.9) * 3 + t * 0.6) for t in range(1, 10)]
d.line(sc(blade), fill=(60, 44, 20, 255), width=int(6 * S), joint='curve')
d.line(sc(blade), fill=GOLD, width=int(4 * S), joint='curve')
d.ellipse(sc([(91, 22), (99, 30)]), fill=FLOAT, outline=OL, width=int(1.5 * S))
save(im, 'SnaggedAnchor')

# ---------------------------------------------------------------- the wrack heap
im, d = canvas()
rnd = random.Random(9)
body = []
for i in range(40):                                                                    # a low, lumpy, long mound
    a = i / 40 * 2 * math.pi
    rr = 1 + 0.12 * math.sin(a * 3 + 1) + 0.07 * math.sin(a * 7)
    body.append((64 + 52 * rr * math.cos(a), 82 + 24 * rr * math.sin(a)))
d.polygon(sc([(x + 3, y + 6) for x, y in body]), fill=(26, 24, 22, 90))               # shadow
d.polygon(sc(body), fill=BROWN, outline=(60, 44, 20, 255), width=2 * S)
for k in range(34):                                                                    # tangled blades over it, some trailing off it
    x, y = rnd.uniform(16, 112), rnd.uniform(62, 100)
    a = rnd.uniform(-0.5, 0.5) + (math.pi if rnd.random() < 0.5 else 0)
    pts = [(x, y)]
    for s_ in range(6):
        a += rnd.uniform(-0.5, 0.5)
        x += math.cos(a) * 5.5; y += math.sin(a) * 2.4
        pts.append((x, y))
    col = GOLD if k % 3 else (146, 112, 46, 255)
    d.line(sc(pts), fill=(60, 44, 20, 255), width=int(4.6 * S), joint='curve')
    d.line(sc(pts), fill=col, width=int(3 * S), joint='curve')
for k in range(9):                                                                     # the golden floats
    x, y = rnd.uniform(22, 104), rnd.uniform(66, 98)
    d.ellipse(sc([(x - 4, y - 3), (x + 4, y + 3)]), fill=FLOAT, outline=OL, width=int(1.5 * S))
    d.ellipse(sc([(x - 2, y - 2), (x, y - 1)]), fill=(250, 226, 150, 255))
# a little crab on top
d.ellipse(sc([(60, 62), (74, 72)]), fill=(196, 84, 54, 255), outline=OL, width=int(1.5 * S))
for s in (-1, 1):
    d.line(sc([(67 + s * 6, 66), (67 + s * 11, 62), (67 + s * 12, 58)]), fill=OL, width=int(1.5 * S))
    d.ellipse(sc([(67 + s * 12 - 2, 55), (67 + s * 12 + 2, 59)]), fill=(196, 84, 54, 255), outline=OL, width=S)
save(im, 'WrackHeap')
print('ok')
