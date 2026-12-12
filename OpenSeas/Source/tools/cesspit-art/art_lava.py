# Round 177 of the perfect cesspit: the lava gardens get the cone's thrown rocks and somebody's cooking. 128x128 each.
#   VolcanicBomb.png  (1x1, drawn at 1.4) a spindle-shaped lump of lava thrown out by the cone and cooled in flight, its
#                     black skin split like a bread crust with orange still glowing in the splits, sunk in a little
#                     crater of ash.
#   CrackPot.png      (1x1, drawn at 1.3) a black iron pot wedged over a glowing crack in the black glass, lid pushed
#                     aside, eggs in the boiling water, steam coming off it.
#   python art_lava.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OL = (20, 16, 16, 255)
ROCK, ROCK2, ROCK3 = (56, 50, 52, 255), (38, 34, 36, 255), (86, 78, 78, 255)
EMBER, EMBER2, EMBER3 = (255, 150, 50, 255), (230, 80, 30, 255), (255, 230, 140, 255)
IRON, IRON2, IRON3 = (62, 62, 68, 255), (42, 42, 48, 255), (100, 100, 108, 255)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def glow_under(im, box, col, blur):
    g = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ImageDraw.Draw(g).ellipse(sc(box), fill=col)
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(blur * S)))


# ---------------------------------------------------------------- the volcanic bomb
im, d = canvas()
rnd = random.Random(5)
d.ellipse(sc([(18, 82), (110, 116)]), fill=(70, 66, 64, 200), outline=OL, width=2 * S)          # the ash crater
d.ellipse(sc([(26, 88), (102, 112)]), fill=(46, 42, 42, 220))
glow_under(im, [(26, 30), (102, 100)], (255, 120, 40, 90), 10)
d = ImageDraw.Draw(im)
# the spindle: fat in the middle, twisted tails at each end, lying slantwise
cx, cy, L, W, ang = 64, 66, 44, 20, math.radians(-24)
pts = []
for i in range(41):
    t = -1 + i / 20.0
    w = W * (1 - t * t) ** 0.8 + 2
    pts.append((t * L, w))
outline = [(x, -w) for x, w in pts] + [(x, w) for x, w in pts[::-1]]
def rot(p): return (cx + p[0] * math.cos(ang) - p[1] * math.sin(ang), cy + p[0] * math.sin(ang) + p[1] * math.cos(ang))
body = [rot(p) for p in outline]
d.polygon(sc(body), fill=ROCK, outline=OL, width=3 * S)
d.polygon(sc([rot((x, w * 0.3)) for x, w in pts] + [rot((x, w)) for x, w in pts[::-1]]), fill=ROCK2)   # the shade underneath
d.polygon(sc([rot((x, -w * 0.9)) for x, w in pts[8:33]] + [rot((x, -w * 0.5)) for x, w in pts[8:33][::-1]]), fill=ROCK3)
# the bread-crust splits, glowing: a long split down its back and cross splits off it
def split(seg, wide):
    d.line(sc([rot(q) for q in seg]), fill=OL, width=int((wide + 1.6) * S), joint='curve')
    d.line(sc([rot(q) for q in seg]), fill=EMBER2, width=int(wide * S), joint='curve')
    d.line(sc([rot(q) for q in seg]), fill=EMBER3, width=int(wide * 0.4 * S), joint='curve')
spine = [(-L * 0.7, -3), (-L * 0.35, -6), (0, -4), (L * 0.35, -7), (L * 0.68, -3)]
split(spine, 3.2)
for k in range(6):
    x0 = -L * 0.55 + k * L * 0.22 + rnd.uniform(-3, 3)
    w = W * (1 - (x0 / L) ** 2) ** 0.8
    y0 = -4 - 1.5 * (k % 2)
    side = 1 if k % 2 == 0 else -1
    split([(x0, y0), (x0 + rnd.uniform(-3, 3), y0 + side * w * 0.45), (x0 + rnd.uniform(-4, 4), y0 + side * w * 0.8)], 2.2)
# the twisted tails
for e in (-1, 1):
    tip = [(e * L * 0.95, 0), (e * (L + 4), -3), (e * (L + 8), 1), (e * (L + 10), -2)]
    d.line(sc([rot(q) for q in tip]), fill=OL, width=int(5 * S), joint='curve')
    d.line(sc([rot(q) for q in tip]), fill=ROCK, width=int(2.6 * S), joint='curve')
d.polygon(sc(body), outline=OL, width=3 * S)
save(im, 'VolcanicBomb')

# ---------------------------------------------------------------- the crack pot
im, d = canvas()
rnd = random.Random(8)
glow_under(im, [(10, 70), (118, 118)], (255, 120, 40, 150), 8)
d = ImageDraw.Draw(im)
crack = [(4, 108), (22, 100), (38, 104), (54, 94), (74, 98), (92, 88), (110, 92), (124, 84)]  # the glowing crack under it
d.line(sc(crack), fill=OL, width=int(8 * S), joint='curve')
d.line(sc(crack), fill=EMBER2, width=int(5 * S), joint='curve')
d.line(sc(crack), fill=EMBER3, width=int(2 * S), joint='curve')
for x in (36, 92):                                                                              # stones wedging it
    d.ellipse(sc([(x - 8, 92), (x + 8, 106)]), fill=ROCK3, outline=OL, width=2 * S)
# the pot
d.chord(sc([(28, 40), (100, 112)]), 0, 180, fill=IRON, outline=OL, width=3 * S)
d.chord(sc([(28, 40), (100, 112)]), 0, 180, outline=OL, width=3 * S)
d.chord(sc([(70, 50), (100, 110)]), 270, 90, fill=IRON2)
d.arc(sc([(34, 46), (94, 106)]), 110, 160, fill=IRON3, width=int(2 * S))
d.chord(sc([(28, 40), (100, 112)]), 0, 180, outline=OL, width=3 * S)
d.ellipse(sc([(24, 64), (104, 84)]), fill=IRON2, outline=OL, width=3 * S)                      # the rim
d.ellipse(sc([(30, 67), (98, 81)]), fill=(150, 190, 190, 255))                                  # the water
for x, y in ((46, 72), (60, 70), (74, 73), (54, 76), (84, 72)):                                 # the eggs
    d.ellipse(sc([(x - 6, y - 4), (x + 6, y + 4)]), fill=(242, 232, 210, 255), outline=OL, width=int(1.4 * S))
for x, y in ((40, 70), (68, 77), (90, 69)):                                                     # bubbles
    d.ellipse(sc([(x - 2, y - 1.5), (x + 2, y + 1.5)]), outline=(230, 250, 250, 255), width=S)
for x in (24, 104):                                                                             # the handle lugs
    d.ellipse(sc([(x - 5, 70), (x + 5, 80)]), outline=OL, width=int(3 * S))
# the lid, pushed aside and leaning against the pot, edge on
d.ellipse(sc([(98, 46), (120, 98)]), fill=IRON, outline=OL, width=3 * S)
d.ellipse(sc([(112, 64), (122, 78)]), fill=IRON3, outline=OL, width=2 * S)
# steam
st = Image.new('RGBA', im.size, (0, 0, 0, 0))
sd = ImageDraw.Draw(st)
for x, y, r in ((50, 54, 9), (60, 40, 11), (48, 26, 10), (62, 14, 8)):
    sd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(240, 244, 244, 130))
im.alpha_composite(st.filter(ImageFilter.GaussianBlur(3 * S)))
save(im, 'CrackPot')
print('ok')
