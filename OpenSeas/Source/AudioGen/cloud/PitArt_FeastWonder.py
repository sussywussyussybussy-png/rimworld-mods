# Art for the FeastWonder layer's rounds (PitFeast.cs, PitWonder.cs, PitWishes.cs), in the style of CesspitArt.py.
# Run from the mod's root:  python3 Source/AudioGen/cloud/PitArt_FeastWonder.py wishbook
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *


def _onto(im, src, origin, e1, e2):
    # paste src (w x h) onto im so that its x axis runs along e1 (per pixel) and its y axis along e2, from origin
    a, b, c, dd = e1[0], e2[0], e1[1], e2[1]
    det = a * dd - b * c
    ia, ib, ic, idd = dd / det, -b / det, -c / det, a / det
    ox, oy = origin
    t = src.transform(im.size, Image.AFFINE, (ia, ib, -(ia * ox + ib * oy), ic, idd, -(ic * ox + idd * oy)), resample=Image.BICUBIC)
    im.alpha_composite(t)


def wishbook():
    # round 1631: the wish book, let down a well: a fat book lying flat, three-quarter on, bound in black oilcloth with
    # a sheen, cream page edges, tied round with string, WISHES in white paint on the cover, a bronze wishing coin
    # tucked under the string, and a frayed red ribbon marker hanging out at the foot
    from PIL import ImageFont
    S = 256
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([20, 196, 240, 236], fill=(0, 0, 0, 60))                                                     # shadow
    cover, side, pages = (46, 52, 62, 255), (28, 32, 38, 255), (238, 228, 198, 255)
    A, B, C, D = (16, 118), (140, 58), (240, 108), (116, 168)                                              # the cover's corners
    T = 40                                                                                                 # the book's thickness
    d.polygon([A, D, (D[0], D[1] + T), (A[0], A[1] + T)], fill=side, outline=OUTLINE, width=6)            # the spine
    d.polygon([D, C, (C[0], C[1] + T), (D[0], D[1] + T)], fill=pages, outline=OUTLINE, width=6)            # the page edges
    for k in range(1, 6):
        d.line([(D[0] + 6, D[1] + k * 7), (C[0] - 4, C[1] + k * 7)], fill=(196, 184, 156, 255), width=2)
    d.polygon([(D[0], D[1] + T - 6), (C[0], C[1] + T - 6), (C[0], C[1] + T), (D[0], D[1] + T)], fill=side, outline=OUTLINE, width=3)
    d.polygon([A, B, C, D], fill=cover, outline=OUTLINE, width=6)                                          # the cover
    d.line([(A[0] + 14, A[1] - 2), (B[0] - 4, B[1] + 10)], fill=(120, 132, 146, 255), width=6)            # sheen, upper left
    # WISHES, in white paint, along the cover
    font = ImageFont.load_default(size=34)
    txt = Image.new('RGBA', (150, 44), (0, 0, 0, 0)); td = ImageDraw.Draw(txt)
    td.text((75, 22), "WISHES", font=font, fill=(240, 238, 228, 255), anchor='mm', stroke_width=1, stroke_fill=(240, 238, 228, 255))
    ux, uy = (C[0] - D[0]) / 150.0 * 0.8, (C[1] - D[1]) / 150.0 * 0.8
    vx, vy = (A[0] - D[0]) / 44.0 * -0.36, (A[1] - D[1]) / 44.0 * -0.36
    ox = D[0] + (C[0] - D[0]) * 0.06 + (A[0] - D[0]) * 0.22 - 22 * vx
    oy = D[1] + (C[1] - D[1]) * 0.06 + (A[1] - D[1]) * 0.22 - 22 * vy
    _onto(im, txt, (ox, oy), (ux * 0.85, uy * 0.85), (vx, vy))
    d = ImageDraw.Draw(im)
    string = (200, 172, 118, 255)
    s0 = (D[0] + (C[0] - D[0]) * 0.78, D[1] + (C[1] - D[1]) * 0.78)                                        # one strap of string,
    s1 = (A[0] + (B[0] - A[0]) * 0.78, A[1] + (B[1] - A[1]) * 0.78)                                        # across the cover and
    for (p0, p1) in ((s0, s1), (s0, (s0[0], s0[1] + T))):                                                  # down the pages
        d.line([p0, p1], fill=OUTLINE, width=10); d.line([p0, p1], fill=string, width=4)
    cx, cy = s0[0] + (s1[0] - s0[0]) * 0.45, s0[1] + (s1[1] - s0[1]) * 0.45                               # a coin under the string
    d.ellipse([cx - 20, cy - 15, cx + 20, cy + 15], fill=(176, 124, 62, 255), outline=OUTLINE, width=4)
    d.ellipse([cx - 12, cy - 9, cx + 12, cy + 9], outline=(218, 174, 104, 255), width=3)
    d.arc([cx - 16, cy - 12, cx + 10, cy + 11], 160, 240, fill=(252, 224, 166, 255), width=3)
    q0 = (cx - (s1[0] - s0[0]) * 0.2, cy - (s1[1] - s0[1]) * 0.2); q1 = (cx + (s1[0] - s0[0]) * 0.2, cy + (s1[1] - s0[1]) * 0.2)
    d.line([q0, q1], fill=OUTLINE, width=10); d.line([q0, q1], fill=string, width=4)                       # the string over it
    d.polygon([(196, 150), (210, 144), (214, 214), (204, 204), (196, 216)], fill=(192, 46, 46, 255), outline=OUTLINE, width=3)   # the ribbon
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'PitWishBook.png')


if __name__ == '__main__':
    for n in sys.argv[1:]: globals()[n]()
