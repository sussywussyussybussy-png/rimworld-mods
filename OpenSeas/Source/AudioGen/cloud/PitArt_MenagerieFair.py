# Art for the drowned menagerie's and the drowned fairground's newer pieces (Source/PitMenagerie.cs, Source/PitFair.cs),
# in the style of CesspitArt.py. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitArt_MenagerieFair.py mermaidring      (one piece, by its function's name; none: all)
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *


def mermaidring():
    # round 1506: the mermaid's ring, a silver band seen three-quarter on, lying a little tilted, with a piece of her
    # scale cut small and set in a claw setting like a stone: green shading to pale at the rounded edge, ridged, with a
    # streak of pink, blue and gold sheen; light from the upper left
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    silver, shade, hi = (206, 212, 220, 255), (128, 136, 150, 255), (250, 252, 255, 255)
    d.ellipse([22, 100, 106, 118], fill=(20, 30, 34, 60))                                                  # its shadow
    d.ellipse([20, 62, 108, 112], fill=OUTLINE)                                                            # the band, a thin ellipse
    d.ellipse([23, 65, 105, 109], fill=shade)
    d.ellipse([24, 65, 103, 106], fill=silver)
    d.ellipse([31, 71, 97, 103], fill=OUTLINE)                                                             # the hole through it
    d.ellipse([34, 73, 94, 101], fill=(0, 0, 0, 0))
    d.arc([23, 65, 105, 109], 140, 230, fill=hi, width=3)                                                  # light, upper left
    d.arc([33, 73, 95, 101], 200, 340, fill=(90, 96, 108, 255), width=3)                                   # the inside, in shade
    # the bezel on top of the band, a little silver cup the scale sits in
    d.polygon([(42, 58), (86, 58), (80, 72), (48, 72)], fill=silver, outline=OUTLINE)
    d.line([(46, 61), (50, 70)], fill=hi, width=2)
    # the scale itself: a rounded fan, the round edge up, cut small
    cx, cy, r = 64, 58, 24
    d.pieslice([cx - r, cy - r, cx + r, cy + r], 180, 360, fill=(60, 150, 120, 255), outline=OUTLINE, width=3)
    d.line([(cx - r, cy), (cx + r, cy)], fill=OUTLINE, width=3)
    d.pieslice([cx - 18, cy - 18, cx + 18, cy + 18], 185, 355, fill=(110, 186, 160, 255))
    d.pieslice([cx - 9, cy - 9, cx + 9, cy + 9], 190, 350, fill=(196, 226, 220, 255))
    for a in range(196, 350, 16):                                                                          # ridges
        t = math.radians(a)
        d.line([(cx, cy), (cx + 22 * math.cos(t), cy + 22 * math.sin(t))], fill=(40, 110, 90, 200), width=1)
    for col, a in (((240, 160, 200, 220), 220), ((140, 190, 250, 220), 270), ((240, 210, 120, 220), 320)):  # the sheen
        t = math.radians(a)
        d.line([(cx + 9 * math.cos(t), cy + 9 * math.sin(t)), (cx + 20 * math.cos(t), cy + 20 * math.sin(t))], fill=col, width=3)
    d.arc([cx - r, cy - r, cx + r, cy + r], 195, 250, fill=(236, 246, 244, 255), width=3)                 # its lit edge
    for (x, y) in ((cx - r + 2, cy - 2), (cx + r - 2, cy - 2), (cx - 10, cy - r + 2), (cx + 10, cy - r + 2)):   # the claws
        d.ellipse([x - 3, y - 3, x + 3, y + 3], fill=silver, outline=OUTLINE, width=1)
    im.save(OUT + 'PitMermaidRing.png')


def highstriker():
    # round 1507: the drowned fairground's test-your-strength, a high striker: a tall red post with a white track up its
    # front marked off in bands (painted words reduced to coloured bars), a brass bell on top under a little gold
    # crown, a striking pad on a wooden base at the foot, the iron puck stopped halfway up, and the big wooden mallet
    # leaning against it; a string of fairground bulbs up one side. Drawn tall (Graphic_Single, 1 x 2).
    W_, H_ = 128, 256
    im = Image.new('RGBA', (W_, H_), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    red, redsh, cream = (196, 44, 48, 255), (140, 28, 34, 255), (238, 228, 204, 255)
    gold, goldsh = (232, 190, 80, 255), (170, 128, 44, 255)
    d.ellipse([18, 224, 112, 248], fill=(20, 30, 34, 70))                                                  # shadow
    d.polygon([(20, 214), (92, 214), (108, 226), (36, 226)], fill=(170, 120, 70, 255), outline=OUTLINE)   # the base, top
    d.polygon([(20, 214), (36, 226), (36, 240), (20, 228)], fill=(128, 86, 48, 255), outline=OUTLINE)     # its front faces
    d.polygon([(36, 226), (108, 226), (108, 240), (36, 240)], fill=(150, 104, 58, 255), outline=OUTLINE)
    d.ellipse([28, 212, 56, 224], fill=(60, 60, 66, 255), outline=OUTLINE, width=2)                        # the striking pad
    d.ellipse([32, 213, 52, 219], fill=(110, 110, 118, 255))
    # the post
    px0, px1, ptop, pbot = 56, 80, 40, 218
    d.rectangle([px0, ptop, px1, pbot], fill=red, outline=OUTLINE, width=3)
    d.rectangle([px1 - 7, ptop + 3, px1 - 2, pbot - 2], fill=redsh)                                        # its shaded side
    d.line([(px0 + 4, ptop + 4), (px0 + 4, pbot - 4)], fill=(236, 110, 104, 255), width=2)                 # lit edge
    # the track up the front, banded: the painted levels, WEAKLING at the bottom to the bell at the top
    tx0, tx1 = 62, 72
    d.rectangle([tx0, ptop + 6, tx1, pbot - 8], fill=cream, outline=OUTLINE, width=2)
    bands = [(90, 150, 90), (120, 170, 220), (240, 200, 80), (236, 140, 60), (210, 60, 60)]
    n = len(bands)
    span = (pbot - 8) - (ptop + 6)
    for k in range(n):
        y1 = pbot - 8 - k * span / float(n)
        d.rectangle([tx0 + 2, y1 - span / float(n) + 6, tx1 - 2, y1 - 6], fill=bands[k] + (255,))
        d.line([(px0 - 4, y1), (px0, y1)], fill=OUTLINE, width=2)                                          # the marks
    # the puck, stopped half way
    py = 132
    d.rectangle([tx0 - 3, py - 5, tx1 + 3, py + 5], fill=(70, 72, 80, 255), outline=OUTLINE, width=2)
    d.line([(tx0 - 1, py - 3), (tx1, py - 3)], fill=(150, 154, 164, 255), width=2)
    # the bell and the crown on top
    d.rectangle([px0 - 2, ptop - 6, px1 + 2, ptop + 2], fill=goldsh, outline=OUTLINE, width=2)
    d.chord([50, 8, 86, 44], 180, 360, fill=gold, outline=OUTLINE, width=3)
    d.rectangle([50, 25, 86, 34], fill=gold, outline=OUTLINE, width=3)
    d.arc([54, 12, 82, 40], 200, 250, fill=(255, 240, 170, 255), width=3)
    d.ellipse([64, 30, 72, 38], fill=goldsh, outline=OUTLINE, width=2)                                    # the clapper
    d.polygon([(58, 10), (60, 2), (64, 8), (68, 0), (72, 8), (76, 2), (78, 10)], fill=gold, outline=OUTLINE)  # a crown
    # a string of bulbs up the left side, some still lit
    for k in range(8):
        y = ptop + 10 + k * 22
        lit = k % 3 != 1
        d.ellipse([px0 - 14, y - 4, px0 - 6, y + 4], fill=((255, 236, 150, 255) if lit else (120, 110, 90, 255)), outline=OUTLINE, width=1)
    d.line([(px0 - 10, ptop + 6), (px0 - 10, pbot - 10)], fill=(40, 40, 40, 160), width=1)
    # the mallet, leaning against the base on the right
    d.line([(100, 222), (86, 120)], fill=OUTLINE, width=9)
    d.line([(100, 222), (86, 120)], fill=(196, 150, 96, 255), width=5)
    d.polygon([(70, 108), (100, 102), (104, 124), (74, 130)], fill=(150, 100, 56, 255), outline=OUTLINE)  # its head
    d.polygon([(70, 108), (100, 102), (101, 108), (71, 114)], fill=(196, 146, 90, 255))
    d.line([(70, 108), (74, 130)], fill=OUTLINE, width=3); d.line([(100, 102), (104, 124)], fill=OUTLINE, width=3)
    folder = OUT + 'Features/'
    os.makedirs(folder, exist_ok=True)
    im.save(folder + 'HighStriker.png')


if __name__ == '__main__':
    names = sys.argv[1:] or ['mermaidring', 'highstriker']
    for n in names: globals()[n]()
