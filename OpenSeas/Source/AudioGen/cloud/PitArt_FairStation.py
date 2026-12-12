# Art for the drowned fairground's and the drowned railway station's newer pieces (Source/PitFair.cs,
# Source/PitStation.cs), in the style of CesspitArt.py. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitArt_FairStation.py coconutshy      (one piece, by its function's name; none: all)
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *


def _coconut(d, cx, cy, r, seed):
    # a hairy brown coconut crusted with barnacles: dark outline, fibres, three dark eyes, and little white volcano
    # shells, light from the upper left
    rnd = random.Random(seed)
    brown, dark, hi = (122, 80, 44, 255), (78, 50, 28, 255), (176, 128, 80, 255)
    d.ellipse([cx - r, cy - r, cx + r, cy + int(r * 0.9)], fill=OUTLINE)
    d.ellipse([cx - r + 3, cy - r + 3, cx + r - 3, cy + int(r * 0.9) - 3], fill=dark)
    d.ellipse([cx - r + 3, cy - r + 3, cx + r - 6, cy + int(r * 0.9) - 7], fill=brown)
    d.arc([cx - r + 6, cy - r + 6, cx + r - 8, cy + int(r * 0.9) - 8], 190, 260, fill=hi, width=3)
    for k in range(int(r * 1.4)):                                                       # fibres
        a = rnd.uniform(0, 2 * math.pi); rr = rnd.uniform(0.3, 0.85) * r
        x, y = cx + rr * math.cos(a), cy + rr * math.sin(a) * 0.9
        d.line([(x, y), (x + rnd.uniform(-3, 3), y + rnd.uniform(1, 4))], fill=(150, 104, 62, 255) if rnd.random() < 0.6 else dark, width=1)
    for (ex, ey) in ((-0.22, -0.35), (0.1, -0.42), (-0.05, -0.15)):                     # the three eyes
        x, y = cx + ex * r, cy + ey * r
        d.ellipse([x - r * 0.09, y - r * 0.08, x + r * 0.09, y + r * 0.08], fill=(46, 28, 16, 255))
    for k in range(max(3, int(r / 4))):                                                 # barnacles
        a = 2 * math.pi * k / max(3, int(r / 4)) + rnd.uniform(-0.4, 0.4); rr = rnd.uniform(0.3, 0.72) * r
        x, y = cx + rr * math.cos(a), cy + rr * math.sin(a) * 0.85
        s = rnd.uniform(0.12, 0.2) * r
        d.ellipse([x - s, y - s * 0.85, x + s, y + s * 0.85], fill=(234, 232, 220, 255), outline=OUTLINE, width=1)
        d.ellipse([x - s * 0.4, y - s * 0.35, x + s * 0.4, y + s * 0.35], fill=(120, 116, 104, 255))


def barnaclecoconut():
    # round 1569: a coconut won at the drowned fairground's shy, crusted with barnacles
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([24, 96, 108, 116], fill=(20, 30, 34, 70))                                # its shadow
    _coconut(d, 64, 64, 40, 1569)
    im.save(OUT + 'PitBarnacleCoconut.png')


def coconutshy():
    # round 1569: the drowned fairground's coconut shy, seen from the front a little above: a striped red and cream
    # awning on two posts, a sacking backdrop, a wooden rail with three tall cups on poles, a barnacle coconut in each
    # (the middle cup knocked empty), a board sign, and a bucket of wooden balls at the front
    W_, H_ = 256, 192
    im = Image.new('RGBA', (W_, H_), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    red, cream, wood, woodsh = (196, 44, 48, 255), (238, 228, 204, 255), (170, 120, 70, 255), (124, 84, 46, 255)
    d.ellipse([14, 166, 242, 190], fill=(20, 30, 34, 70))                               # shadow
    d.rectangle([30, 46, 226, 150], fill=(150, 128, 92, 255), outline=OUTLINE, width=3)  # the sacking at the back
    for y in range(56, 148, 10): d.line([(34, y), (222, y)], fill=(132, 110, 78, 255), width=1)
    for x0 in (24, 222):                                                                 # the two posts
        d.rectangle([x0, 30, x0 + 10, 176], fill=wood, outline=OUTLINE, width=3)
        d.line([(x0 + 3, 34), (x0 + 3, 172)], fill=(210, 166, 110, 255), width=2)
    # the awning: stripes, a scalloped edge
    d.polygon([(10, 14), (246, 14), (240, 40), (16, 40)], fill=cream, outline=OUTLINE)
    n = 8
    for k in range(n):
        if k % 2: continue
        x0 = 10 + k * 236 / float(n); x1 = 10 + (k + 1) * 236 / float(n)
        d.polygon([(x0, 14), (x1, 14), (x1 - 0.8, 40), (x0 + 0.8, 40)], fill=red)
    for k in range(n):
        x0 = 16 + k * 224 / float(n); x1 = x0 + 224 / float(n)
        d.chord([x0, 30, x1, 52], 0, 180, fill=red if k % 2 == 0 else cream, outline=OUTLINE, width=2)
    d.line([(10, 14), (246, 14)], fill=OUTLINE, width=3)
    d.line([(14, 18), (240, 18)], fill=(255, 250, 236, 255), width=2)                   # light along the top
    # the sign, nailed to the left post
    d.rectangle([36, 58, 70, 78], fill=(240, 220, 150, 255), outline=OUTLINE, width=2)
    for k in range(3): d.line([(40 + k * 10, 64), (46 + k * 10, 64)], fill=red, width=2)
    for k in range(2): d.line([(42 + k * 12, 71), (50 + k * 12, 71)], fill=(60, 50, 40, 255), width=2)
    # three cups on poles, a coconut in two of them
    for i, cx in enumerate((90, 128, 166)):
        d.rectangle([cx - 3, 96, cx + 3, 150], fill=woodsh, outline=OUTLINE, width=2)
        d.polygon([(cx - 12, 88), (cx + 12, 88), (cx + 7, 100), (cx - 7, 100)], fill=wood, outline=OUTLINE)
        if i != 1: _coconut(d, cx, 76, 15, 1569 + i)
    # the rail in front
    d.rectangle([30, 142, 226, 154], fill=wood, outline=OUTLINE, width=3)
    d.line([(34, 145), (222, 145)], fill=(210, 166, 110, 255), width=2)
    # the knocked-off coconut on the ground and a bucket of balls at the front
    _coconut(d, 196, 168, 12, 1572)
    d.polygon([(46, 150), (78, 150), (74, 180), (50, 180)], fill=(96, 110, 120, 255), outline=OUTLINE)
    d.line([(50, 154), (52, 176)], fill=(150, 164, 172, 255), width=2)
    for (x, y) in ((54, 148), (64, 146), (72, 149), (60, 142)):
        d.ellipse([x - 6, y - 6, x + 6, y + 6], fill=(214, 180, 120, 255), outline=OUTLINE, width=2)
    folder = OUT + 'Features/'
    os.makedirs(folder, exist_ok=True)
    im.save(folder + 'CoconutShy.png')


if __name__ == '__main__':
    names = sys.argv[1:] or ['barnaclecoconut', 'coconutshy']
    for n in names: globals()[n]()
