# Art for the cesspit's own sea, the crystal shallows (Source/PitBubble.cs, Source/PitGulls.cs), in the style of
# CesspitArt.py. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitArt_ShoreSurface.py carpbubble      (one piece, by its function's name; none: all)
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *


def carpbubble():
    # round 1607: the bubble carp's bubble, seen from above, drawn over the carp as it hides behind it: a clear ball of
    # air, nearly invisible inside, with a thin rim that runs pink to blue to green round it like a soap bubble, a
    # bright window of light at the upper left, a smaller one at the lower right, and a faint pale crescent of shadow
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
    px = im.load()
    c, r = 63.5, 58.0
    for y in range(S):
        for x in range(S):
            dx, dy = x - c, y - c
            d = math.sqrt(dx * dx + dy * dy) / r
            if d > 1.04: continue
            ang = math.atan2(dy, dx)
            # the rim's colours turn round it, as a soap film's do
            hue = (ang / (2 * math.pi) + 0.5 + 0.15 * math.sin(ang * 3)) % 1.0
            rr = 0.5 + 0.5 * math.cos(2 * math.pi * (hue + 0.0))
            gg = 0.5 + 0.5 * math.cos(2 * math.pi * (hue + 0.33))
            bb = 0.5 + 0.5 * math.cos(2 * math.pi * (hue + 0.67))
            rim = math.exp(-((d - 0.96) / 0.045) ** 2)                         # the thin film at the edge
            inner = 0.10 * max(0.0, d) ** 3                                     # faintly thicker towards the edge
            a = min(1.0, rim * 0.9 + inner)
            col = (int(170 + 85 * rr), int(170 + 85 * gg), int(180 + 75 * bb))
            edge = math.exp(-((d - 1.0) / 0.018) ** 2) * (0.55 + 0.25 * math.sin(ang - 2.4))   # a soft dark line, darker lower right
            if d > 1.0: a *= max(0.0, 1 - (d - 1.0) / 0.04)
            if edge > a:
                t = edge / (edge + a + 1e-6)
                col = tuple(int(v * (1 - t) + o * t) for v, o in zip(col, (44, 62, 84)))
                a = max(a, edge * 0.7)
            px[x, y] = col + (int(255 * a),)
    # the window of light, upper left, a rounded square bent to the ball, and a small one lower right
    win = Image.new('RGBA', (S, S), (0, 0, 0, 0)); w = ImageDraw.Draw(win)
    w.rounded_rectangle([26, 24, 52, 46], radius=8, fill=(255, 255, 255, 235))
    w.ellipse([56, 20, 66, 28], fill=(255, 255, 255, 200))
    w.ellipse([84, 86, 98, 98], fill=(255, 255, 255, 170))
    win = win.filter(ImageFilter.GaussianBlur(1.2))
    im.alpha_composite(win)
    # a pale crescent where the light comes through the far side, lower right
    cres = Image.new('RGBA', (S, S), (0, 0, 0, 0)); k = ImageDraw.Draw(cres)
    k.arc([14, 14, 113, 113], 10, 80, fill=(230, 250, 255, 120), width=5)
    cres = cres.filter(ImageFilter.GaussianBlur(1.5))
    im.alpha_composite(cres)
    im.save(OUT + 'PitCarpBubble.png')


if __name__ == '__main__':
    names = sys.argv[1:] or ['carpbubble']
    for n in names: globals()[n]()
