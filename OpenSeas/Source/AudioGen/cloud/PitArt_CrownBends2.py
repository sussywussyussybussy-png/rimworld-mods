# Art for the crownfish's favour (Source/PitCrown.cs), in the style of CesspitArt.py. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitArt_CrownBends2.py crownspine      (one piece, by its function's name; none: all)
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *


def crownspine():
    # round 1668: a crownfish spine: one long tapering spine laid on the slant, deep purple at the root (a little
    # rounded knob of purple flesh where it grew), going to gold along its last third and to a bright point, with a
    # thin webbed fin-edge along one side, faint growth rings, and light from the upper left
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    purple, pshade, plit = (92, 46, 128, 255), (62, 28, 90, 255), (150, 104, 190, 255)
    gold, gshade, glit = (232, 186, 72, 255), (176, 128, 40, 255), (255, 240, 170, 255)
    a, b = (24, 106), (110, 16)                                    # root and tip
    def at(t):
        return (a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t)
    ux, uy = (b[0] - a[0]), (b[1] - a[1]); L = math.hypot(ux, uy); ux, uy = ux / L, uy / L
    nx, ny = -uy, ux                                               # the side toward the lower right
    # the spine itself: a tapering shaft, outlined, purple then gold
    def shaft(t0, t1, col, w0, w1):
        x0, y0 = at(t0); x1, y1 = at(t1)
        d.polygon([(x0 - nx * w0, y0 - ny * w0), (x1 - nx * w1, y1 - ny * w1), (x1 + nx * w1, y1 + ny * w1), (x0 + nx * w0, y0 + ny * w0)], fill=col)
    def width(t):
        return 9.5 * (1 - t) + 1.2
    # outline pass
    x0, y0 = at(0.0); x1, y1 = at(1.0)
    d.polygon([(x0 - nx * (width(0) + 3), y0 - ny * (width(0) + 3)), (x1 + ux * 3, y1 + uy * 3), (x0 + nx * (width(0) + 3), y0 + ny * (width(0) + 3))], fill=OUTLINE)
    # the webbed fin-edge along the lower right side, a violet membrane scalloped between fine ribs
    web = [at(0.1)]
    for k in range(1, 9):
        t = 0.1 + k * 0.065
        x, y = at(t); w = width(t) + (13 if k % 2 else 6)
        web.append((x + nx * w, y + ny * w))
    web.append(at(0.68))
    d.polygon(web, fill=(150, 104, 186, 255), outline=OUTLINE)
    for k in range(1, 9, 2):                                       # its fine ribs, to the scallop points
        t = 0.1 + k * 0.065
        x, y = at(t); w = width(t) + 13
        d.line([(x, y), (x + nx * w, y + ny * w)], fill=(104, 62, 142, 255), width=2)
    steps = 24
    for k in range(steps):
        t0, t1 = k / float(steps), (k + 1) / float(steps)
        if t1 <= 0.48: col = purple
        elif t0 >= 0.6: col = gold
        else:                                                      # the purple turning to gold
            f = (t0 - 0.48) / 0.12
            col = tuple(int(purple[i] + (gold[i] - purple[i]) * f) for i in range(3)) + (255,)
        shaft(t0, t1, col, width(t0), width(t1))
    # shade along the lower right edge, light along the upper left
    for k in range(steps):
        t0, t1 = k / float(steps), (k + 1) / float(steps)
        p0, p1 = at(t0), at(t1)
        sh = pshade if t0 < 0.54 else gshade
        li = plit if t0 < 0.54 else glit
        d.line([(p0[0] + nx * width(t0) * 0.6, p0[1] + ny * width(t0) * 0.6), (p1[0] + nx * width(t1) * 0.6, p1[1] + ny * width(t1) * 0.6)], fill=sh, width=3)
        d.line([(p0[0] - nx * width(t0) * 0.45, p0[1] - ny * width(t0) * 0.45), (p1[0] - nx * width(t1) * 0.45, p1[1] - ny * width(t1) * 0.45)], fill=li, width=2)
    for t in (0.2, 0.3, 0.4):                              # faint growth rings
        x, y = at(t); w = width(t)
        d.line([(x - nx * w, y - ny * w), (x + nx * w, y + ny * w)], fill=pshade, width=2)
    gx, gy = at(0.93)                                              # a glint at the gold point
    d.ellipse([gx - 3, gy - 3, gx + 3, gy + 3], fill=(255, 252, 224, 255))
    # the root: a ragged little cuff of purple flesh where it tore from the crown, flaring out
    rx, ry = a
    cuff = []
    for k in range(10):
        ang = math.atan2(-uy, -ux) + (k / 9.0 - 0.5) * 2.6
        r = 13 if k % 2 == 0 else 9
        cuff.append((rx + r * math.cos(ang), ry + r * math.sin(ang)))
    x2, y2 = at(0.08)
    cuff = [(x2 + nx * 8, y2 + ny * 8)] + cuff[::-1] + [(x2 - nx * 8, y2 - ny * 8)]
    d.polygon(cuff, fill=pshade, outline=OUTLINE)
    d.line([(x2 - nx * 8, y2 - ny * 8), (x2 + nx * 8, y2 + ny * 8)], fill=OUTLINE, width=3)
    d.line([(rx - 6, ry - 6), (rx - 2, ry - 9)], fill=plit, width=2)
    im.save(OUT + 'PitCrownSpine.png')


if __name__ == '__main__':
    names = sys.argv[1:] or ['crownspine']
    for n in names: globals()[n]()
