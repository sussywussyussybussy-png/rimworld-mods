# Art for the drowned school's newer pieces (Source/PitSchool.cs), in the style of CesspitArt.py. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitArt_School.py schoolphoto       (one piece, by its function's name; none: all)
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *

SEPIA_LIGHT = (222, 198, 156, 255)
SEPIA = (200, 170, 124, 255)
SEPIA_DARK = (98, 72, 48, 255)
SEPIA_INK = (62, 44, 30, 255)


def _person(d, cx, base, h, coat):
    # a little sitter in a school photograph: a round pale face, dark hair, a coat to the shoulders, seen from the front
    r = h * 0.22
    d.polygon([(cx - h * 0.3, base), (cx - h * 0.26, base - h * 0.5), (cx + h * 0.26, base - h * 0.5), (cx + h * 0.3, base)], fill=coat)
    d.ellipse([cx - r, base - h * 0.5 - 2 * r, cx + r, base - h * 0.5], fill=(232, 212, 176, 255), outline=SEPIA_INK)
    d.chord([cx - r, base - h * 0.5 - 2 * r, cx + r, base - h * 0.5 - 0.6 * r], 180, 360, fill=SEPIA_INK)     # hair
    d.point((cx - r * 0.4, base - h * 0.5 - r * 0.9), fill=SEPIA_INK); d.point((cx + r * 0.4, base - h * 0.5 - r * 0.9), fill=SEPIA_INK)


def _fish(d, cx, cy, w, body, left=True):
    # a fish sitting up for its photograph, side on, a little tail
    s = -1 if left else 1
    d.ellipse([cx - w / 2.0, cy - w * 0.28, cx + w / 2.0, cy + w * 0.28], fill=body, outline=SEPIA_INK)
    tx = cx - s * w / 2.0
    d.polygon([(tx, cy), (tx - s * w * 0.32, cy - w * 0.24), (tx - s * w * 0.32, cy + w * 0.24)], fill=body, outline=SEPIA_INK)
    d.point((cx + s * w * 0.28, cy - w * 0.06), fill=SEPIA_INK)


def schoolphoto():
    # round 1490: the drowned school photograph, long and low in a dark frame on a little easel: on a cream mount, a
    # sepia print of benches in rows in front of the school's windows, the pencil fish and the chalk forams along the
    # front, the hopscotch frog cross-legged, people from the colony in among them, and the headmaster marabou at the
    # end of the back row, head and shoulders above everyone, in its gown
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.line([(64, 92), (40, 122)], fill=(90, 60, 40, 255), width=5); d.line([(64, 92), (88, 122)], fill=(90, 60, 40, 255), width=5)
    d.line([(64, 92), (64, 118)], fill=(70, 46, 30, 255), width=4)                                            # the easel
    d.rectangle([4, 26, 124, 100], fill=(56, 36, 24, 255), outline=OUTLINE, width=3)                           # the frame
    d.line([(7, 29), (121, 29)], fill=(96, 66, 44, 255), width=2); d.line([(7, 29), (7, 97)], fill=(96, 66, 44, 255), width=2)
    d.rectangle([11, 33, 117, 93], fill=(236, 226, 200, 255))                                                  # the mount
    x0, y0, x1, y1 = 16, 37, 112, 86                                                                           # the print
    d.rectangle([x0, y0, x1, y1], fill=SEPIA)
    d.rectangle([x0, y0, x1, y0 + 20], fill=(168, 136, 96, 255))                                               # the school wall
    for x in range(x0 + 5, x1 - 6, 16):                                                                        # its windows
        d.rectangle([x, y0 + 3, x + 9, y0 + 15], fill=SEPIA_LIGHT, outline=SEPIA_DARK)
        d.line([(x + 4, y0 + 3), (x + 4, y0 + 15)], fill=SEPIA_DARK); d.line([(x, y0 + 9), (x + 9, y0 + 9)], fill=SEPIA_DARK)
    d.rectangle([x0, y1 - 8, x1, y1], fill=(160, 128, 90, 255))                                                # the playground
    for (y, c) in ((y0 + 30, SEPIA_DARK), (y0 + 41, SEPIA_DARK)):                                              # the benches
        d.rectangle([x0 + 2, y, x1 - 14, y + 2], fill=c)
    # the back row, standing: people and fish, and at the end the marabou in its gown
    for i, cx in enumerate(range(x0 + 7, x1 - 16, 10)):
        if i % 2 == 0: _person(d, cx, y0 + 30, 17, (88 + (i * 13) % 30, 64, 44, 255))
        else: _fish(d, cx, y0 + 22, 11, (226, 206, 168, 255), i % 4 == 1)
    mx = x1 - 8                                                                                                # the headmaster marabou
    d.polygon([(mx - 6, y1 - 7), (mx - 5, y0 + 13), (mx + 5, y0 + 13), (mx + 6, y1 - 7)], fill=SEPIA_INK)    # the gown
    d.polygon([(mx - 2, y0 + 13), (mx + 2, y0 + 13), (mx + 1, y0 + 24), (mx - 1, y0 + 24)], fill=(236, 226, 200, 255))   # white front
    d.ellipse([mx - 3, y0 + 5, mx + 3, y0 + 11], fill=(200, 170, 140, 255), outline=SEPIA_INK)                 # bald head
    d.polygon([(mx - 2, y0 + 8), (mx - 7, y0 + 20), (mx, y0 + 10)], fill=(226, 206, 168, 255), outline=SEPIA_INK)   # the long bill, hanging
    # the middle row, sitting on the bench: people and pencil fish in turn
    for i, cx in enumerate(range(x0 + 11, x1 - 18, 10)):
        if i % 2 == 1: _person(d, cx, y0 + 41, 15, (74, 54, 38, 255))
        else:
            d.polygon([(cx - 6, y0 + 36), (cx + 4, y0 + 33), (cx + 6, y0 + 35), (cx - 4, y0 + 38)], fill=(80, 70, 60, 255), outline=SEPIA_INK)   # a pencil fish
            d.line([(cx - 5, y0 + 37), (cx + 4, y0 + 35)], fill=(214, 186, 100, 255))
    # the front row, on the ground: the frog cross-legged in the middle, chalk forams either side
    for cx in range(x0 + 6, x1 - 10, 9):
        if abs(cx - 64) < 6: continue
        d.ellipse([cx - 3, y1 - 11, cx + 3, y1 - 6], fill=(238, 232, 214, 255), outline=SEPIA_INK)            # a foram
        d.arc([cx - 2, y1 - 10, cx + 2, y1 - 7], 0, 270, fill=SEPIA_DARK)
    d.ellipse([57, y1 - 15, 71, y1 - 5], fill=(150, 150, 110, 255), outline=SEPIA_INK)                          # the frog
    d.ellipse([58, y1 - 18, 62, y1 - 14], fill=(170, 170, 130, 255), outline=SEPIA_INK); d.ellipse([66, y1 - 18, 70, y1 - 14], fill=(170, 170, 130, 255), outline=SEPIA_INK)
    d.line([(60, y1 - 10), (68, y1 - 10)], fill=SEPIA_INK)
    d.rectangle([x0, y0, x1, y1], outline=SEPIA_DARK, width=1)
    d.line([(48, 90), (80, 90)], fill=(120, 100, 80, 255), width=1)                                            # the caption, in ink
    d.line([(9, 31), (24, 31)], fill=(255, 255, 255, 70), width=2)                                                        # a shine on the frame
    im.save(OUT + 'PitSchoolPhoto.png')


if __name__ == '__main__':
    names = sys.argv[1:] or ['schoolphoto']
    for n in names: globals()[n]()
