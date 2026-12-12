# Round 164 of the perfect cesspit: the blazing reef gets things of its own besides the coral heads. 128x128 each.
#   BrainCoral/BrainCoral{A,B,C}.png  a great round boulder of brain coral (2x2, drawn at 2.5), its face wound all over
#                                     with grooves like a brain; ochre, lilac and lemon.
#   BrainCoralSpawning/...         its night twin (round 165), below.
#   ReefSchooner.png                  a two-masted schooner driven up onto the reef and lying there (6x3, drawn at 6.6:
#                                     the hull fills the middle band of the square), seen from above: the deck planked,
#                                     the foremast broken and lying over the side, a hole stove in her bilge with the
#                                     ribs showing and coral grown into it, the mainsail rotting over the deckhouse.
#   python art_reef.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OL = (32, 28, 30, 255)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def done(im, path):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(path)


def sc(pts): return [(x * S, y * S) for x, y in pts]


# ---------------------------------------------------------------- brain coral
def brain(path, base, groove, light, seed):
    rnd = random.Random(seed)
    im, d = canvas()
    d.ellipse(sc([(12, 30), (122, 120)]), fill=(30, 26, 24, 90))                       # its shadow on the sand
    cx, cy, r = 62, 62, 50
    pts = []
    for i in range(48):                                                                 # a lumpy round outline
        a = i / 48 * 2 * math.pi
        rr = r * (1 + 0.05 * math.sin(a * 3 + seed) + 0.03 * math.sin(a * 7 + seed * 2))
        pts.append((cx + rr * math.cos(a), cy + rr * math.sin(a) * 0.92))
    d.polygon(sc(pts), fill=base, outline=OL, width=3 * S)
    mask = Image.new('L', (128, 128), 0)
    ImageDraw.Draw(mask).polygon(pts, fill=255)
    # the grooves: a labyrinth grown by reaction and diffusion (Gray-Scott), which is how the real thing looks
    import numpy as np
    rs = np.random.RandomState(seed)
    n = 128
    U = np.ones((n, n)); V = np.zeros((n, n))
    for _ in range(30):
        x, y = rs.randint(10, n - 10, 2); U[y - 3:y + 3, x - 3:x + 3] = 0.5; V[y - 3:y + 3, x - 3:x + 3] = 0.25
    V += rs.rand(n, n) * 0.02
    def lap(Z): return np.roll(Z, 1, 0) + np.roll(Z, -1, 0) + np.roll(Z, 1, 1) + np.roll(Z, -1, 1) - 4 * Z
    Fd, Kd = 0.037, 0.06
    for _ in range(9000):
        uvv = U * V * V
        U += 0.16 * lap(U) - uvv + Fd * (1 - U)
        V += 0.08 * lap(V) + uvv - (Fd + Kd) * V
    small = Image.new('RGBA', (128, 128), (0, 0, 0, 0)); px = small.load(); mk = mask.load()
    for y in range(128):
        for x in range(128):
            if not mk[x, y]: continue
            v = V[y, x]
            dist = math.hypot(x - cx, (y - cy) / 0.92) / r
            shade = max(0.0, min(1.0, 1.15 - 0.55 * dist - 0.004 * ((x - cx) + (y - cy))))  # a dome lit from the top left
            if v > 0.22: c = groove
            elif v > 0.16: c = light
            else: c = base
            px[x, y] = (int(c[0] * (0.7 + 0.3 * shade)), int(c[1] * (0.7 + 0.3 * shade)), int(c[2] * (0.7 + 0.3 * shade)), 255)
    im.alpha_composite(small.resize(im.size, Image.LANCZOS))
    d = ImageDraw.Draw(im)
    d.polygon(sc(pts), outline=OL, width=3 * S)
    # a few small things living on it: a tuft of red weed, a white feather-duster worm
    d.ellipse(sc([(30, 74), (38, 82)]), fill=(200, 60, 60, 255), outline=OL, width=S)
    d.ellipse(sc([(86, 36), (93, 43)]), fill=(240, 240, 232, 255), outline=OL, width=S)
    done(im, path)
    return im


bdir, ndir = os.path.join(D, 'BrainCoral'), os.path.join(D, 'BrainCoralSpawning')
COLS = (('A', (196, 160, 84, 255), (120, 92, 44, 255), (232, 204, 130, 255)),
        ('B', (176, 132, 196, 255), (110, 74, 130, 255), (216, 184, 230, 255)),
        ('C', (222, 210, 96, 255), (150, 136, 40, 255), (246, 240, 160, 255)))


# Round 165: the night twin, BrainCoralSpawning/BrainCoralSpawning{A,B,C}.png. On a few nights the brain coral spawns:
# the same boulder dusked, and all over its ridges little round bundles of eggs, pink and orange, pushed out of the
# polyps, some already lifting off it and rising in a loose cloud above, a faint glow round it.
def spawning(big, path, seed):
    rnd = random.Random(seed + 50)
    im = big.copy(); px = im.load()
    for y in range(im.height):
        for x in range(im.width):
            r, g, b, a = px[x, y]
            if a: px[x, y] = (int(r * 0.52), int(g * 0.5), int(b * 0.62), a)
    glow = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ImageDraw.Draw(glow).ellipse(sc([(4, 4), (122, 118)]), fill=(255, 150, 190, 70))
    glow = glow.filter(ImageFilter.GaussianBlur(9 * S))
    out = Image.alpha_composite(glow, im)
    d = ImageDraw.Draw(out)
    cols = ((255, 150, 180, 255), (255, 186, 120, 255), (255, 210, 220, 255))
    for k in range(70):                                                                 # on the ridges
        a = rnd.uniform(0, 2 * math.pi); rr = 44 * math.sqrt(rnd.random())
        x, y = 62 + rr * math.cos(a), 62 + rr * math.sin(a) * 0.9
        d.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=rnd.choice(cols), outline=(120, 50, 70, 255), width=S // 2)
    for k in range(26):                                                                 # lifting off, rising
        x, y = rnd.uniform(8, 120), rnd.uniform(2, 60)
        rad = rnd.uniform(1.4, 2.4)
        d.ellipse(sc([(x - rad, y - rad), (x + rad, y + rad)]), fill=rnd.choice(cols)[:3] + (rnd.randint(170, 240),), outline=(120, 50, 70, 200), width=S // 2)
    done(out, path)


for i, (k, base, groove, light) in enumerate(COLS):
    big = brain(os.path.join(bdir, 'BrainCoral' + k + '.png'), base, groove, light, i + 1)
    spawning(big, os.path.join(ndir, 'BrainCoralSpawning' + k + '.png'), i + 1)

# ---------------------------------------------------------------- the schooner on the reef
im, d = canvas()
TOP, BOT = 37, 91                                                                       # the 3-cell band
mid = (TOP + BOT) / 2
d.polygon(sc([(8, TOP + 6), (98, TOP + 4), (124, mid + 3), (100, BOT + 4), (10, BOT + 2)]), fill=(28, 26, 30, 90))   # shadow
hull = [(6, TOP + 3), (88, TOP), (104, TOP + 6), (120, mid), (104, BOT - 6), (88, BOT), (6, BOT - 3)]
d.polygon(sc(hull), fill=(96, 70, 48, 255), outline=OL, width=3 * S)                  # the hull's sides
deck = [(11, TOP + 8), (86, TOP + 6), (100, TOP + 11), (112, mid), (100, BOT - 11), (86, BOT - 6), (11, BOT - 8)]
d.polygon(sc(deck), fill=(170, 132, 88, 255), outline=(70, 50, 34, 255), width=2 * S)  # the deck
for y in range(TOP + 12, BOT - 9, 5):                                                  # its planks
    d.line(sc([(13, y), (98, y)]), fill=(132, 100, 64, 255), width=S)
for x in (30, 56, 80):                                                                 # butt joints
    d.line(sc([(x, TOP + 9), (x, BOT - 9)]), fill=(132, 100, 64, 255), width=S)
# the hole stove in her bilge, the ribs showing, coral grown into it
hole = [(40, BOT - 9), (46, BOT - 15), (58, BOT - 16), (66, BOT - 11), (64, BOT + 1), (44, BOT + 1)]
d.polygon(sc(hole), fill=(24, 22, 26, 255), outline=OL, width=2 * S)
for x in (47, 53, 59):
    d.line(sc([(x, BOT - 14), (x + 1, BOT)]), fill=(150, 112, 74, 255), width=int(1.6 * S))
for (x, y, c) in ((50, BOT - 4, (230, 96, 120, 255)), (57, BOT - 6, (250, 170, 60, 255)), (61, BOT - 2, (120, 190, 230, 255))):
    d.ellipse(sc([(x - 3, y - 3), (x + 3, y + 3)]), fill=c, outline=OL, width=S)
# the deckhouse aft, the mainsail rotting over it
d.rectangle(sc([(16, mid - 9), (32, mid + 9)]), fill=(120, 88, 58, 255), outline=OL, width=2 * S)
d.polygon(sc([(20, mid - 14), (40, mid - 11), (44, mid + 4), (30, mid + 14), (18, mid + 6)]), fill=(206, 196, 168, 230), outline=(90, 84, 70, 255))
for x in (26, 33, 39): d.line(sc([(x, mid - 12), (x - 3, mid + 10)]), fill=(170, 160, 136, 255), width=S)
d.polygon(sc([(30, mid + 2), (36, mid + 1), (33, mid + 7)]), fill=(24, 22, 26, 200))   # torn through
# the mainmast, standing (a stump with its cap), and the foremast broken off and lying over the side
d.ellipse(sc([(45, mid - 4), (53, mid + 4)]), fill=(110, 80, 52, 255), outline=OL, width=2 * S)
d.ellipse(sc([(77, mid - 4), (85, mid + 4)]), fill=(110, 80, 52, 255), outline=OL, width=2 * S)
d.line(sc([(81, mid), (60, TOP - 6)]), fill=OL, width=int(5.5 * S))
d.line(sc([(81, mid), (60, TOP - 6)]), fill=(140, 104, 66, 255), width=int(3.5 * S))
d.line(sc([(66, TOP + 4), (52, TOP - 2)]), fill=(70, 64, 56, 255), width=S)               # the stay, slack
# the bowsprit and the hatch
d.line(sc([(118, mid), (127, mid - 1)]), fill=OL, width=int(4 * S))
d.line(sc([(118, mid), (126, mid - 1)]), fill=(140, 104, 66, 255), width=int(2 * S))
d.rectangle(sc([(60, mid - 6), (70, mid + 6)]), fill=(80, 58, 38, 255), outline=OL, width=2 * S)
d.line(sc([(60, mid), (70, mid)]), fill=OL, width=S)
# weed along the waterline, a coral head grown on the bow
for x in range(10, 96, 7):
    d.line(sc([(x, BOT - 3), (x + 2, BOT + 2)]), fill=(70, 120, 60, 255), width=int(1.5 * S))
d.ellipse(sc([(100, TOP + 6), (108, TOP + 14)]), fill=(236, 110, 150, 255), outline=OL, width=S)
done(im, os.path.join(D, 'ReefSchooner.png'))
print('ok')
