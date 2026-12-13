# The Lantern Thief, the pressing dark's leviathan (Design/PitLeviathans.md): a gulper the size of a whale, nearly all
# mouth, black on black, with one blue light on a long rod over its jaws and a red light at the tip of its whip tail.
#   FishAnimal/Fish_Pit_LanternThief_{east,north,south}.png   224x224, side view facing east, top view head north/south
#   Cesspit/Fish/Fish_Pit_LanternThief.png                     128x128, the item's picture (the side view, small)
#   Cesspit/PitLanternLure.png                                 128x128, its lure, set on a stand of its own rod
#   python art_lanternthief.py "<mod>/Textures/OpenSeas"
import sys, os, math
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

T = sys.argv[1]
S = 4
W = 224
BODY, BODY2, BELLY = (34, 38, 54, 255), (74, 84, 112, 255), (22, 24, 34, 255)
OL = (6, 6, 10, 255)
GAPE, TOOTH = (70, 16, 30, 255), (214, 212, 196, 255)
BLUE, BLUEC = (110, 190, 255), (230, 248, 255)
RED = (255, 90, 80)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def glow(size, at, r, col, strength=1.0):
    g = Image.new('RGBA', size, (0, 0, 0, 0))
    d = ImageDraw.Draw(g)
    x, y = at
    for k in range(10, 0, -1):
        rr = r * k / 10
        a = int(255 * strength * (1 - k / 10) ** 1.6)
        d.ellipse([(x - rr) * S, (y - rr) * S, (x + rr) * S, (y + rr) * S], fill=col + (a,))
    return g.filter(ImageFilter.GaussianBlur(r * S * 0.25))


def tube_side(spine, radii):
    top, bot = [], []
    for i, (x, y) in enumerate(spine):
        j = min(i + 1, len(spine) - 1); h = max(i - 1, 0)
        dx, dy = spine[j][0] - spine[h][0], spine[j][1] - spine[h][1]
        L = math.hypot(dx, dy) or 1
        nx, ny = -dy / L, dx / L
        top.append((x + nx * radii[i], y + ny * radii[i]))
        bot.append((x - nx * radii[i], y - ny * radii[i]))
    return top, bot


def body_spine(x0, y0, x1, y1, n=48, amp=6.0, waves=1.6, ph=0.0):
    pts = []
    for i in range(n):
        t = i / (n - 1)
        x = x0 + (x1 - x0) * t
        y = y0 + (y1 - y0) * t + amp * t * math.sin(t * waves * 2 * math.pi + ph)
        pts.append((x, y))
    return pts


def draw_body(d, spine, radii, outline=True):
    top, bot = tube_side(spine, radii)
    poly = top + bot[::-1]
    if outline:
        d.polygon(sc(poly), fill=OL)
        top2, bot2 = tube_side(spine, [max(0.0, r - 1.6) for r in radii])
        d.polygon(sc(top2 + bot2[::-1]), fill=BODY)
    else:
        d.polygon(sc(poly), fill=BODY)
    # a sheen along the back, a darker belly
    hi = [((a[0] * 0.65 + s[0] * 0.35), (a[1] * 0.65 + s[1] * 0.35)) for a, s in zip(top, spine)]
    d.line(sc(hi[2:-6]), fill=BODY2, width=int(2.2 * S), joint='curve')
    lo = [((b[0] * 0.6 + s[0] * 0.4), (b[1] * 0.6 + s[1] * 0.4)) for b, s in zip(bot, spine)]
    d.line(sc(lo[2:-6]), fill=BELLY, width=int(2.6 * S), joint='curve')
    return top, bot


def photophores(d, pts, every=4):
    for i in range(3, len(pts) - 8, every):
        x, y = pts[i]
        d.ellipse(sc([(x - 0.7, y - 0.7), (x + 0.7, y + 0.7)]), fill=(120, 190, 255, 230))


def side():
    im = Image.new('RGBA', ((W + 24) * S, W * S), (0, 0, 0, 0))      # wider while drawing, so the lure's glow is whole
    d = ImageDraw.Draw(im)
    hx, hy = 118, 112                                  # the jaws' hinge
    spine = body_spine(hx + 4, hy, 22, 120, amp=-9, waves=1.3, ph=0.4)
    radii = [13.0 * (1 - i / (len(spine) - 1)) ** 1.3 + 0.8 for i in range(len(spine))]
    # the fringe of fin along the back
    top, bot = tube_side(spine, [r + 3.2 for r in radii])
    fr = top[4:-4]
    d.line(sc(fr), fill=(60, 70, 96, 200), width=int(2.4 * S), joint='curve')
    tp, bt = draw_body(d, spine, radii)
    photophores(d, bt, 3)
    # the lower jaw: a vast pouch hanging under the head
    pouch = [(hx - 2, hy + 6), (152, 168), (176, 160), (204, 140), (206, 132), (hx + 10, hy + 2)]
    d.polygon(sc(pouch), fill=OL)
    d.polygon(sc([(hx + 1, hy + 7), (152, 164), (174, 157), (201, 138), (201, 134), (hx + 12, hy + 4)]), fill=BODY)
    d.line(sc([(hx + 8, hy + 10), (150, 156), (170, 150)]), fill=BELLY, width=3 * S, joint='curve')
    for k in range(5):                         # the folds of the pouch
        t = (k + 1) / 6
        a = (hx + 6 + (198 - hx - 6) * t, hy + 6 + (136 - hy - 6) * t)
        b = (a[0] - 8 + 6 * t, a[1] + 26 * (1 - abs(t - 0.45) * 1.4))
        d.line(sc([a, b]), fill=(50, 56, 78, 255), width=S)
    # the gape: inside the mouth, dark red, between the jaws
    gape = [(hx + 8, hy + 1), (206, 96), (207, 132), (hx + 12, hy + 4)]
    d.polygon(sc(gape), fill=GAPE)
    # the upper jaw: a long thin bar from the little skull to the snout
    up = [(hx - 6, hy - 9), (hx + 10, hy - 13), (210, 92), (208, 97), (hx + 8, hy - 2), (hx - 4, hy + 2)]
    d.polygon(sc(up), fill=OL)
    d.polygon(sc([(hx - 3, hy - 7), (hx + 10, hy - 10), (206, 93), (205, 95), (hx + 8, hy - 4), (hx - 2, hy)]), fill=BODY2)
    for k in range(16):                        # teeth, both jaws
        t = k / 15
        x, y = hx + 14 + (204 - hx - 14) * t, (hy - 3) + (95 - hy + 3) * t
        d.polygon(sc([(x, y), (x + 1.2, y + 3.0), (x + 2.2, y)]), fill=TOOTH)
        x2, y2 = hx + 14 + (204 - hx - 14) * t, (hy + 5) + (133 - hy - 5) * t
        d.polygon(sc([(x2, y2), (x2 + 1.2, y2 - 3.0), (x2 + 2.2, y2)]), fill=TOOTH)
    # the eye, small and pale, at the snout
    d.ellipse(sc([(192, 92), (197.5, 97.5)]), fill=OL)
    d.ellipse(sc([(193.2, 93.2), (196.4, 96.4)]), fill=(170, 200, 220, 255))
    # the rod, arching up over the jaws, and its light
    rod = [(hx + 4, hy - 10)]
    for k in range(1, 30):
        t = k / 29
        rod.append((hx + 4 + 90 * t, hy - 10 - 70 * math.sin(t * math.pi * 0.62) + 8 * t * t))
    d.line(sc(rod), fill=OL, width=int(3.4 * S), joint='curve')
    d.line(sc(rod), fill=(70, 82, 110, 255), width=int(1.6 * S), joint='curve')
    bx, by = rod[-1]
    im.alpha_composite(glow(im.size, (bx, by + 3), 22, BLUE, 0.9))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(bx - 5, by - 1), (bx + 5, by + 9)]), fill=OL)
    d.ellipse(sc([(bx - 4, by), (bx + 4, by + 8)]), fill=BLUE + (255,))
    d.ellipse(sc([(bx - 2, by + 1.5), (bx + 1.5, by + 5)]), fill=BLUEC + (255,))
    # the red light at the tip of the tail
    tx, ty = spine[-1]
    im.alpha_composite(glow(im.size, (tx, ty), 9, RED, 0.85))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(tx - 2, ty - 2), (tx + 2, ty + 2)]), fill=RED + (255,))
    return im.crop((12 * S, 0, (W + 12) * S, W * S))


def top_view():
    im = Image.new('RGBA', (W * S, W * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    cx, hy = 112, 98                                   # the hinge, seen from above; head north
    spine = [(cx + 8 * math.sin(i / 47 * 2.2 * math.pi) * (i / 47), hy + 4 + i / 47 * 108) for i in range(48)]
    radii = [11.0 * (1 - i / 47) ** 1.3 + 0.8 for i in range(48)]
    tp, bt = draw_body(d, spine, radii)
    photophores(d, tp, 4); photophores(d, bt, 4)
    # the jaws from above: a broad fan opening forward, the pouch spread wide under them
    fan = [(cx - 8, hy + 6), (cx - 46, hy - 46), (cx - 30, hy - 66), (cx, hy - 72), (cx + 30, hy - 66), (cx + 46, hy - 46), (cx + 8, hy + 6)]
    d.polygon(sc(fan), fill=OL)
    d.polygon(sc([(cx - 7, hy + 3), (cx - 43, hy - 45), (cx - 28, hy - 63), (cx, hy - 69), (cx + 28, hy - 63), (cx + 43, hy - 45), (cx + 7, hy + 3)]), fill=BODY)
    d.polygon(sc([(cx - 30, hy - 48), (cx, hy - 60), (cx + 30, hy - 48), (cx, hy - 10)]), fill=GAPE)      # the gape, open
    for side in (-1, 1):                     # the upper jaw's two bars, edged with teeth
        bar = [(cx + side * 3, hy - 2), (cx + side * 44, hy - 46), (cx + side * 29, hy - 64), (cx + side * 4, hy - 70)]
        d.line(sc(bar), fill=BODY2, width=int(2.6 * S), joint='curve')
        for k in range(10):
            t = k / 9
            x, y = cx + side * (3 + 41 * t), hy - 2 - 44 * t
            d.polygon(sc([(x, y), (x + side * 2.6, y - 0.6), (x + side * 0.6, y - 2.2)]), fill=TOOTH)
        d.ellipse(sc([(cx + side * 30 - 2.4, hy - 64 - 2.4), (cx + side * 30 + 2.4, hy - 64 + 2.4)]), fill=(170, 200, 220, 255))
    for k in range(6):                        # the pouch's folds
        a = -40 + k * 16
        d.line(sc([(cx, hy - 4), (cx + 40 * math.sin(math.radians(a)), hy - 4 - 52 * math.cos(math.radians(a)))]), fill=(50, 56, 78, 255), width=S)
    d.ellipse(sc([(cx - 9, hy - 6), (cx + 9, hy + 8)]), fill=OL)
    d.ellipse(sc([(cx - 7, hy - 4), (cx + 7, hy + 6)]), fill=BODY2)
    # the rod, forward over the jaws, and its light
    rod = [(cx, hy - 2)]
    for k in range(1, 24):
        t = k / 23
        rod.append((cx + 6 * math.sin(t * math.pi), hy - 2 - 78 * t))
    d.line(sc(rod), fill=OL, width=int(3.4 * S), joint='curve')
    d.line(sc(rod), fill=(70, 82, 110, 255), width=int(1.6 * S), joint='curve')
    bx, by = rod[-1]
    im.alpha_composite(glow(im.size, (bx, by), 22, BLUE, 0.9))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(bx - 5, by - 5), (bx + 5, by + 5)]), fill=OL)
    d.ellipse(sc([(bx - 4, by - 4), (bx + 4, by + 4)]), fill=BLUE + (255,))
    d.ellipse(sc([(bx - 2, by - 2.5), (bx + 1.2, by + 0.8)]), fill=BLUEC + (255,))
    tx, ty = spine[-1]
    im.alpha_composite(glow(im.size, (tx, ty), 9, RED, 0.85))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(tx - 2, ty - 2), (tx + 2, ty + 2)]), fill=RED + (255,))
    return im


def lure():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    # a foot of black stone, the rod rising out of it in a curve, the light at its end
    d.ellipse(sc([(36, 100), (92, 118)]), fill=OL)
    d.ellipse(sc([(38, 101), (90, 115)]), fill=BODY)
    d.ellipse(sc([(46, 102), (74, 108)]), fill=BODY2)
    rod = [(64, 108)]
    for k in range(1, 24):
        t = k / 23
        rod.append((64 - 18 * math.sin(t * math.pi * 0.9), 108 - 76 * t))
    d.line(sc(rod), fill=OL, width=int(4 * S), joint='curve')
    d.line(sc(rod), fill=(70, 80, 106, 255), width=int(2 * S), joint='curve')
    bx, by = rod[-1]
    im.alpha_composite(glow(im.size, (bx + 6, by + 4), 26, BLUE, 1.0))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(bx - 3, by - 4), (bx + 15, by + 14)]), fill=OL)
    d.ellipse(sc([(bx - 1.5, by - 2.5), (bx + 13.5, by + 12.5)]), fill=BLUE + (255,))
    d.ellipse(sc([(bx + 2, by), (bx + 8, by + 6)]), fill=BLUEC + (255,))
    return im


def save(im, path, size):
    os.makedirs(os.path.dirname(path), exist_ok=True)
    im.resize((size, size), Image.LANCZOS).save(path)


e = side()
n = top_view()
save(e, os.path.join(T, 'FishAnimal', 'Fish_Pit_LanternThief_east.png'), 224)
save(n, os.path.join(T, 'FishAnimal', 'Fish_Pit_LanternThief_north.png'), 224)
save(n.transpose(Image.FLIP_TOP_BOTTOM), os.path.join(T, 'FishAnimal', 'Fish_Pit_LanternThief_south.png'), 224)
save(e, os.path.join(T, 'Cesspit', 'Fish', 'Fish_Pit_LanternThief.png'), 128)
save(lure(), os.path.join(T, 'Cesspit', 'PitLanternLure.png'), 128)
