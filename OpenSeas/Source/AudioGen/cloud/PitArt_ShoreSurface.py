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


def _gull(fish):
    # a gull from above, flying up the picture (its head at the top): white head and body, pale grey wings spread wide
    # and bent at the wrist, the arm reaching forward and the hand swept back to a point, black wingtips with a white
    # spot, a white trailing edge, a yellow beak, a short white fan of a tail. With fish, a silver glass minnow
    # crosswise in its beak.
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    white, grey, black, shade = (246, 248, 250, 255), (172, 182, 196, 255), (34, 36, 42, 255), (208, 216, 226, 255)
    for side in (-1, 1):
        def P(pts): return [(64 + side * x, y) for (x, y) in pts]
        wing = [(6, 50), (20, 43), (34, 38), (44, 40), (54, 46), (62, 56), (52, 57), (42, 58), (30, 61), (18, 66), (6, 68)]
        d.polygon(P(wing), fill=grey, outline=OUTLINE)
        d.polygon(P([(46, 41), (54, 46), (62, 56), (52, 57), (46, 56), (44, 49)]), fill=black, outline=OUTLINE)  # the black tip
        d.ellipse([64 + side * 53 - 2, 49, 64 + side * 53 + 2, 53], fill=white)                                 # its white spot
        d.line(P([(8, 66), (20, 63), (32, 59), (42, 56)]), fill=(240, 244, 248, 255), width=3)                  # white trailing edge
        d.line(P([(10, 50), (22, 44), (34, 40)]), fill=(214, 222, 232, 255), width=2)                           # light on the leading edge
    d.polygon([(64, 36), (72, 46), (73, 62), (70, 78), (58, 78), (55, 62), (56, 46)], fill=white, outline=OUTLINE)  # the body
    d.polygon([(58, 76), (70, 76), (76, 90), (64, 93), (52, 90)], fill=white, outline=OUTLINE)                       # the tail
    d.line([(58, 52), (58, 74)], fill=shade, width=3)                                                                # shade, lower right side
    d.ellipse([56, 24, 72, 42], fill=white, outline=OUTLINE)                                                         # the head
    d.polygon([(61, 25), (67, 25), (64, 13)], fill=(240, 200, 60, 255), outline=OUTLINE)                            # the beak
    d.point((64, 19), fill=(210, 50, 40, 255))
    d.ellipse([59, 28, 63, 31], fill=(255, 255, 255, 255))                                                           # light on the crown
    if fish:
        d.polygon([(48, 16), (58, 13), (76, 15), (82, 11), (82, 20), (76, 17), (58, 20)], fill=(214, 230, 236, 255), outline=OUTLINE)
        d.line([(53, 16), (74, 16)], fill=(150, 200, 214, 255), width=1)
        d.point((52, 15), fill=OUTLINE)
    im.save(OUT + ('PitGullFish.png' if fish else 'PitGull.png'))

def gull():
    # round 1608: the gulls over the boil (PitGulls.cs), flying with wings spread, and with a minnow in its beak
    _gull(False); _gull(True)

def gulldive():
    # round 1608: a gull diving, from above: wings folded back tight to the body in a narrow arrow, head down first
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    white, grey, mid, black = (246, 248, 250, 255), (176, 186, 198, 255), (136, 146, 160, 255), (34, 36, 42, 255)
    for side in (-1, 1):
        def X(v): return 64 + side * v
        d.polygon([(X(4), 50), (X(16), 56), (X(22), 76), (X(20), 98), (X(14), 104), (X(6), 84)], fill=grey, outline=OUTLINE)
        d.polygon([(X(18), 84), (X(22), 76), (X(20), 98), (X(14), 108)], fill=black, outline=OUTLINE)
        d.line([(X(6), 54), (X(16), 60)], fill=(210, 218, 228, 255), width=2)
    d.polygon([(64, 34), (71, 46), (70, 80), (64, 94), (58, 80), (57, 46)], fill=white, outline=OUTLINE)
    d.ellipse([57, 26, 71, 42], fill=white, outline=OUTLINE)
    d.polygon([(61, 27), (67, 27), (64, 14)], fill=(240, 200, 60, 255), outline=OUTLINE)
    d.line([(60, 48), (60, 78)], fill=(214, 220, 228, 255), width=2)
    im.save(OUT + 'PitGullDive.png')


if __name__ == '__main__':
    names = sys.argv[1:] or ['carpbubble', 'gull', 'gulldive']
    for n in names: globals()[n]()
