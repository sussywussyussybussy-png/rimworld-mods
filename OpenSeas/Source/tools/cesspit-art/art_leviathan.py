# Round 193 of the perfect cesspit: the leviathan's road gets the people who tried to catch it. 128x128.
#   ChainedHook.png  (1x1, drawn at 1.5) a great barbed iron hook as long as a person, its heavy chain run in loops to a
#                    ring-bolt driven into the stone, the bait long gone but a scrap of bone still on the barb.
#   HuntersBlind.png (1x1, drawn at 1.4) a low curved screen of great ribs stood in the floor and lashed with stretched
#                    hide, a long whaling spear leant on it and a horn hung from one rib.
#   python art_leviathan.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math
from PIL import Image, ImageDraw

D = sys.argv[1]
S = 4
OL = (24, 22, 26, 255)
IRON, IRON2, IRON3 = (78, 80, 90, 255), (112, 116, 128, 255), (156, 160, 172, 255)
RUST = (150, 82, 50, 255)
BONE, BONE2 = (226, 214, 182, 255), (186, 170, 132, 255)
HIDE, HIDE2 = (150, 110, 74, 255), (118, 84, 54, 255)
WOOD, WOOD3 = (130, 96, 62, 255), (168, 132, 90, 255)
HORN = (214, 196, 150, 255)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def thick(d, pts, w, col):
    d.line(sc(pts), fill=OL, width=int((w + 2.8) * S), joint='curve')
    d.line(sc(pts), fill=col, width=int(w * S), joint='curve')


def arcpts(cx, cy, r, a0, a1, n=24):
    return [(cx + r * math.cos(math.radians(a0 + (a1 - a0) * k / n)), cy + r * math.sin(math.radians(a0 + (a1 - a0) * k / n))) for k in range(n + 1)]


# ---------------------------------------------------------------- the hook
im, d = canvas()
d.ellipse(sc([(8, 100), (120, 124)]), fill=(10, 10, 16, 100))
# the ring-bolt in the stone
d.ellipse(sc([(4, 98), (28, 112)]), fill=(60, 60, 68, 255), outline=OL, width=2 * S)
d.ellipse(sc([(9, 90), (23, 104)]), outline=OL, width=int(5 * S))
d.ellipse(sc([(9, 90), (23, 104)]), outline=IRON2, width=int(2.6 * S))
# the chain from the bolt to the hook's eye, in a slack loop on the floor
path = [(16, 92), (24, 84), (36, 82), (46, 90), (40, 100), (28, 98), (22, 74), (20, 58), (22, 42), (26, 34)]
for k in range(len(path) - 1):
    (x0, y0), (x1, y1) = path[k], path[k + 1]
    mx, my = (x0 + x1) / 2, (y0 + y1) / 2
    ang = math.degrees(math.atan2(y1 - y0, x1 - x0))
    L = math.hypot(x1 - x0, y1 - y0) / 2 + 2
    ca, sa = math.cos(math.radians(ang)), math.sin(math.radians(ang))
    if k % 2 == 0:
        pts = [(mx + ca * L * math.cos(t) - sa * 3.4 * math.sin(t), my + sa * L * math.cos(t) + ca * 3.4 * math.sin(t)) for t in [i * 0.2 for i in range(32)]]
        d.polygon(sc(pts), outline=OL, width=int(4.4 * S))
        d.line(sc(pts + [pts[0]]), fill=IRON3, width=int(1.8 * S))
    else:
        thick(d, [(mx - ca * L * 0.8, my - sa * L * 0.8), (mx + ca * L * 0.8, my + sa * L * 0.8)], 2, IRON2)
# the hook lying on its side: the eye, the long shank, the bend and the barbed point
d.ellipse(sc([(20, 22), (36, 38)]), outline=OL, width=int(6.4 * S))
d.ellipse(sc([(20, 22), (36, 38)]), outline=IRON2, width=int(3.2 * S))
cx, cy, r = 84, 66, 20
shank_end = (cx + r * math.cos(math.radians(135)), cy + r * math.sin(math.radians(135)))
bend = arcpts(cx, cy, r, 135, -55, 30)
thick(d, [(34, 36)] + bend, 8, IRON)
thick(d, [(36, 36), (shank_end[0] - 2, shank_end[1] - 4)], 3, IRON2)                                    # the shine
tip = bend[-1]
tx, ty = math.cos(math.radians(-55 - 90)), math.sin(math.radians(-55 - 90))                          # along the point
nx, ny = math.cos(math.radians(-55)), math.sin(math.radians(-55))
point = (tip[0] + tx * 14, tip[1] + ty * 14)
d.polygon(sc([(tip[0] + nx * 6, tip[1] + ny * 6), point, (tip[0] - nx * 6, tip[1] - ny * 6)]), fill=IRON2, outline=OL, width=2 * S)
barb = (tip[0] + tx * 4 - nx * 12, tip[1] + ty * 4 - ny * 12)
d.polygon(sc([(tip[0] - nx * 4 + tx * 9, tip[1] - ny * 4 + ty * 9), barb, (tip[0] - nx * 4, tip[1] - ny * 4)]), fill=IRON2, outline=OL, width=2 * S)
for (x, y) in ((54, 54), (86, 86), (100, 74)):
    d.ellipse(sc([(x - 3, y - 2), (x + 3, y + 2)]), fill=RUST)
# a scrap of bone still on the point
d.polygon(sc([(point[0] - 6, point[1] + 6), (point[0] + 8, point[1] + 2), (point[0] + 2, point[1] + 12)]), fill=BONE, outline=OL, width=2 * S)
save(im, 'ChainedHook')

# ---------------------------------------------------------------- the blind
im, d = canvas()
d.ellipse(sc([(6, 100), (122, 124)]), fill=(10, 10, 16, 100))
xs = [14, 34, 56, 78, 100, 116]
tops = [44, 30, 24, 26, 34, 50]
# the hide stretched between the ribs
poly = [(xs[0], 108)] + [(x + 4, t + 8) for x, t in zip(xs, tops)] + [(xs[-1], 106)]
d.polygon(sc(poly), fill=HIDE, outline=OL, width=3 * S)
for k in range(len(xs) - 1):
    d.line(sc([((xs[k] + xs[k + 1]) / 2 + 4, (tops[k] + tops[k + 1]) / 2 + 14), ((xs[k] + xs[k + 1]) / 2 + 2, 104)]), fill=HIDE2, width=int(2 * S))
# the ribs
for x, t in zip(xs, tops):
    thick(d, [(x, 110), (x - 2, (t + 110) / 2), (x + 4, t)], 4, BONE)
    for y in (t + 16, 90):                                                                           # lashings
        d.line(sc([(x - 3, y), (x + 5, y + 3)]), fill=OL, width=int(1.6 * S))
# the spear leant on it
thick(d, [(96, 116), (40, 6)], 2.6, WOOD3)
d.polygon(sc([(40, 6), (34, 18), (44, 16)]), fill=IRON3, outline=OL, width=2 * S)
# the horn hung from a rib
d.line(sc([(34, 40), (30, 52)]), fill=OL, width=S)
d.polygon(sc([(22, 52), (40, 50), (36, 60), (20, 58)]), fill=HORN, outline=OL, width=2 * S)
d.ellipse(sc([(36, 49), (42, 61)]), fill=(120, 100, 70, 255), outline=OL, width=S)
save(im, 'HuntersBlind')
print('ok')
