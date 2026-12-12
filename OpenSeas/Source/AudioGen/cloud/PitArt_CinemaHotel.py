# Art for the drowned cinema's and the drowned hotel's newer pieces (Source/PitCinema.cs, Source/PitHotel.cs), in the
# style of CesspitArt.py. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitArt_CinemaHotel.py cinematicket      (one piece, by its function's name; none: all)
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *

PINK = (230, 150, 170, 255)
PINK_DARK = (196, 110, 134, 255)
CREAM = (246, 234, 206, 255)
MAROON = (130, 30, 44, 255)


def cinematicket():
    # round 1565: the torn half of a pink cinema ticket, tilted, a cream panel with ADMIT / ONE in maroon marks and a
    # little gold star between, a printed border, a ragged torn edge down the right where the usherette tore it, and
    # a pencilled title scribbled along the bottom; light from the upper left
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    t = Image.new('RGBA', (S, S), (0, 0, 0, 0)); e = ImageDraw.Draw(t)
    x0, y0, x1, y1 = 22, 38, 92, 90
    pts = [(x0, y0), (x1, y0)]
    import random
    r = random.Random(1565)
    y = y0
    while y < y1:                                                                                          # the torn edge
        y = min(y1, y + r.randint(4, 7))
        pts.append((x1 + r.randint(-3, 5), y))
    pts += [(x0, y1)]
    e.polygon(pts, fill=PINK)
    e.polygon([(x0, y1 - 8), (x1, y1 - 8)] + [p for p in pts if p[1] >= y1 - 8 and p[0] > x0][::-1] + [(x0, y1)], fill=PINK_DARK)   # shaded lower band
    e.line(pts + [pts[0]], fill=OUTLINE, width=3, joint='curve')
    e.rectangle([x0 + 5, y0 + 5, x1 - 6, y1 - 12], outline=MAROON, width=2)                                # printed border
    e.rectangle([x0 + 10, y0 + 10, x1 - 11, y1 - 17], fill=CREAM)                                          # the panel
    for k in range(5): e.rectangle([x0 + 14 + k * 9, y0 + 14, x0 + 20 + k * 9, y0 + 20], fill=MAROON)       # ADMIT
    for k in range(3): e.rectangle([x0 + 23 + k * 9, y0 + 27, x0 + 29 + k * 9, y0 + 33], fill=MAROON)       # ONE
    e.polygon([(x0 + 54, y0 + 24), (x0 + 56, y0 + 28), (x0 + 60, y0 + 29), (x0 + 56, y0 + 31), (x0 + 54, y0 + 35),
               (x0 + 52, y0 + 31), (x0 + 48, y0 + 29), (x0 + 52, y0 + 28)], fill=(222, 184, 80, 255))      # a gold star
    e.line([(x0 + 8, y1 - 5), (x0 + 22, y1 - 6), (x0 + 30, y1 - 4), (x0 + 44, y1 - 6), (x0 + 56, y1 - 4)], fill=(70, 60, 64, 255), width=2)  # pencil
    e.line([(x0 + 3, y0 + 3), (x1 - 4, y0 + 3)], fill=(250, 196, 210, 255), width=2)                       # light, upper edge
    t = t.rotate(14, resample=Image.BICUBIC, center=(57, 64))
    im.alpha_composite(t)
    im.save(OUT + 'PitCinemaTicket.png')


if __name__ == '__main__':
    names = sys.argv[1:] or ['cinematicket']
    for n in names: globals()[n]()
