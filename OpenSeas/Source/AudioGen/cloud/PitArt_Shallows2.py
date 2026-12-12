# Art for the cesspit's own sea, the crystal shallows (Source/PitStranded.cs), in the style of CesspitArt.py.
# Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitArt_Shallows2.py putback      (one piece, by its function's name; none: all)
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *


def putback():
    # round 1638: the "Put it back" button: a small pale fish going head first off a bank of sand at the left
    # and down into green crystal water at the lower right, a white arrow sweeping over from one to the other, and a
    # ring and a splash where it goes in
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    # the water, a rounded pool of crystal green across the bottom right
    d.ellipse([34, 78, 124, 124], fill=(96, 206, 190, 255), outline=OUTLINE, width=4)
    d.ellipse([46, 86, 112, 116], fill=(130, 228, 210, 255))
    d.arc([46, 86, 112, 116], 190, 260, fill=(214, 252, 244, 255), width=3)                  # light, upper left
    d.ellipse([70, 92, 104, 108], outline=(236, 255, 250, 255), width=3)                     # the ring where it goes in
    for (x0, y0, x1, y1) in ((72, 86, 66, 74), (86, 84, 86, 70), (100, 86, 106, 74)):        # the splash
        d.line([(x0, y0), (x1, y1)], fill=OUTLINE, width=6)
        d.line([(x0, y0), (x1, y1)], fill=(236, 255, 250, 255), width=3)
    # the sand it was left on, a low pale bank at the left, and a curved arrow from it over to the water
    d.chord([-30, 40, 58, 112], 180, 360, fill=(226, 204, 150, 255), outline=OUTLINE, width=4)       # the bank
    d.rectangle([0, 74, 58, 80], fill=(0, 0, 0, 0))                                                   # a flat foot to it
    d.line([(-2, 76), (56, 76)], fill=OUTLINE, width=4)
    d.arc([-20, 46, 40, 90], 200, 270, fill=(246, 232, 190, 255), width=3)                            # light on the bank
    for (x, y) in ((14, 66), (28, 60), (40, 68), (22, 72)):                                           # grains
        d.point((x, y), fill=(170, 146, 96, 255))
    d.arc([26, 4, 122, 92], 200, 330, fill=OUTLINE, width=9)                                          # the arrow's sweep
    d.arc([26, 4, 122, 92], 200, 330, fill=(250, 250, 240, 255), width=4)
    ax0, ay0 = 74 + 48 * math.cos(math.radians(330)), 48 + 44 * math.sin(math.radians(330))
    d.polygon([(ax0 + 10, ay0 - 6), (ax0 - 6, ay0 - 8), (ax0 + 4, ay0 + 10)], fill=(250, 250, 240, 255), outline=OUTLINE)  # its head
    # the fish, head first and down into the water: a small pale fish, a pink blush, a forked tail
    tx, ty, hx, hy = 40, 40, 86, 78
    ax, ay = hx - tx, hy - ty
    L = math.hypot(ax, ay); ux, uy = ax / L, ay / L; nx, ny = -uy, ux
    top, bot = [], []
    for i in range(13):
        t = i / 12.0
        w = 11 * math.sin(math.pi * (0.12 + 0.88 * t)) ** 0.8
        cx, cy = tx + ax * t, ty + ay * t
        top.append((cx + nx * w, cy + ny * w)); bot.append((cx - nx * w, cy - ny * w))
    d.polygon([(tx + 4 * ux, ty + 4 * uy), (tx - 12 * ux + 10 * nx, ty - 12 * uy + 10 * ny), (tx - 7 * ux, ty - 7 * uy),
               (tx - 12 * ux - 10 * nx, ty - 12 * uy - 10 * ny)], fill=(232, 176, 196, 255), outline=OUTLINE)       # the tail
    d.polygon(top + bot[::-1], fill=(214, 232, 238, 255), outline=OUTLINE)                                         # the body
    d.line([(tx + ax * 0.15, ty + ay * 0.15), (tx + ax * 0.85, ty + ay * 0.85)], fill=(150, 200, 214, 255), width=2)  # its line
    bx, by = tx + ax * 0.55 - nx * 5, ty + ay * 0.55 - ny * 5
    d.ellipse([bx - 5, by - 3, bx + 5, by + 3], fill=(240, 190, 206, 255))                                         # a pink blush
    d.line([(tx + ax * 0.2 + nx * 7, ty + ay * 0.2 + ny * 7), (tx + ax * 0.7 + nx * 7, ty + ay * 0.7 + ny * 7)], fill=(250, 255, 255, 255), width=2)  # light on its back
    ex, ey = tx + ax * 0.86 + nx * 3, ty + ay * 0.86 + ny * 3
    d.ellipse([ex - 3, ey - 3, ex + 3, ey + 3], fill=OUTLINE)                                                      # the eye
    d.point((ex - 1, ey - 1), fill=(255, 255, 255, 255))
    for (x, y, r) in ((100, 60, 3), (106, 50, 2), (94, 48, 2)):                                                    # drips flying off it
        d.ellipse([x - r, y - r, x + r, y + r], fill=(214, 252, 244, 255), outline=OUTLINE)
    im.save(OUT + 'PitPutBack.png')


if __name__ == '__main__':
    names = sys.argv[1:] or ['putback']
    for n in names: globals()[n]()
