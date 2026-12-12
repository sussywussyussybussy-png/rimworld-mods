# Art for the drowned roller rink and the drowned park (Source/PitRink.cs, Source/PitBandstand.cs), in the style of
# CesspitArt.py. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitArt_RinkPark.py deckchairticket
import sys, os; sys.path.insert(0, os.path.dirname(__file__)); from CesspitArt import *


def deckchairticket():
    # round 1494: a deckchair ticket from the drowned park: a little pale green paper ticket, torn along a perforated
    # left edge off the attendant's roll, a band of deckchair stripes (orange, cream, blue) across the top, a big dark
    # 2d, a punched hole, and a damp brown corner; tilted a little, as if just handed over
    S = 128
    tk = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(tk)
    paper, shade = (196, 226, 178, 255), (156, 192, 140, 255)
    x0, y0, x1, y1 = 18, 34, 110, 96
    # the perforated (torn) left edge: little bites
    pts = [(x1, y0), (x1, y1)]
    for k in range(9):
        y = y1 - k * (y1 - y0) / 8.0
        pts.append((x0 + (4 if k % 2 else 0), y))
    d.polygon(pts, fill=paper, outline=OUTLINE)
    d.line([(x1, y0), (x1, y1)], fill=OUTLINE, width=3)
    d.line([(x0 + 2, y1), (x1, y1)], fill=OUTLINE, width=3)
    d.line([(x0 + 2, y0), (x1, y0)], fill=OUTLINE, width=3)
    # deckchair stripes across the top
    cols = [(226, 110, 50, 255), (244, 232, 200, 255), (60, 104, 170, 255), (244, 232, 200, 255), (226, 110, 50, 255), (244, 232, 200, 255), (60, 104, 170, 255)]
    w = (x1 - x0 - 6) / float(len(cols))
    for i, c in enumerate(cols):
        d.rectangle([x0 + 4 + i * w, y0 + 3, x0 + 4 + (i + 1) * w, y0 + 17], fill=c)
    d.line([(x0 + 4, y0 + 18), (x1 - 2, y0 + 18)], fill=OUTLINE, width=2)
    # a big dark 2d
    ink = (40, 52, 44, 255)
    d.arc([34, 52, 54, 70], 200, 360, fill=ink, width=5)          # the 2
    d.line([(53, 63), (36, 86)], fill=ink, width=5)
    d.line([(35, 86), (56, 86)], fill=ink, width=5)
    d.ellipse([62, 68, 78, 86], outline=ink, width=4)               # the d
    d.line([(77, 52), (77, 87)], fill=ink, width=4)
    # a punched hole, and a little printed line of number
    d.ellipse([88, 58, 100, 70], fill=(0, 0, 0, 0), outline=OUTLINE, width=2)
    for k in range(4): d.rectangle([86 + k * 5, 80, 88 + k * 5, 86], fill=ink)
    # a damp brown corner, lower right, and light from the upper left
    d.polygon([(96, 96), (109, 96), (109, 84)], fill=(150, 130, 84, 255))
    d.line([(x0 + 8, y0 + 22), (x0 + 8, y1 - 6)], fill=(222, 240, 206, 255), width=2)
    d.line([(x0 + 2, y1 - 2), (x1 - 2, y1 - 2)], fill=shade, width=1)
    tk = tk.rotate(8, resample=Image.BICUBIC, center=(64, 64))
    tk.save(OUT + 'PitDeckchairTicket.png')


if __name__ == '__main__':
    for n in sys.argv[1:]: globals()[n]()
