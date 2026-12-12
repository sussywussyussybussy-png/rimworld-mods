# Round 97 of the perfect cesspit: the school's milk. A wire crate of little third-pint bottles of school milk with
# silver foil tops, left by the door for morning break; a blue tit has had the tops off two of them, as they did.
#   python art_schoolmilk.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw

D = sys.argv[1]
S = 128
im = Image.new('RGBA', (S, S), (0, 0, 0, 0))
d = ImageDraw.Draw(im)
K = (30, 30, 34, 255)
x0, y0, x1, y1 = 18, 30, 110, 104
d.rectangle((x0 - 3, y0 - 3, x1 + 3, y1 + 3), fill=K)
d.rectangle((x0, y0, x1, y1), fill=(150, 156, 162, 255))                  # the crate's floor, seen through
rows, cols = 4, 5
cw, ch = (x1 - x0) / float(cols), (y1 - y0) / float(rows)
for r in range(rows):
    for c in range(cols):
        cx = int(x0 + cw * (c + 0.5)); cy = int(y0 + ch * (r + 0.5))
        d.ellipse((cx - 8, cy - 8, cx + 8, cy + 8), fill=K)
        d.ellipse((cx - 7, cy - 7, cx + 7, cy + 7), fill=(244, 244, 236, 255))       # the milk in the glass, from above
        pecked = (r, c) in ((1, 3), (2, 1))
        if pecked:
            d.ellipse((cx - 5, cy - 5, cx + 5, cy + 5), fill=(250, 248, 232, 255))     # the top off, the cream showing
            d.polygon([(cx + 5, cy - 1), (cx + 11, cy - 6), (cx + 9, cy + 1)], fill=(206, 210, 216, 255))   # the foil, torn back
        else:
            d.ellipse((cx - 5, cy - 5, cx + 5, cy + 5), fill=(200, 204, 212, 255))     # the silver foil top
            d.arc((cx - 4, cy - 4, cx + 3, cy + 3), 200, 300, fill=(245, 246, 250, 255), width=2)
for k in range(1, cols): x = int(x0 + cw * k); d.line((x, y0, x, y1), fill=(96, 100, 106, 255), width=2)     # the wire dividers
for k in range(1, rows): y = int(y0 + ch * k); d.line((x0, y, x1, y), fill=(96, 100, 106, 255), width=2)
d.rectangle((x0 - 3, y0 - 3, x1 + 3, y0), fill=(110, 114, 120, 255))     # the rim
# a straw left across it
d.line((40, 22, 70, 36), fill=K, width=5); d.line((41, 22, 69, 35), fill=(236, 90, 80, 255), width=3)
im.save(os.path.join(D, 'SchoolMilkCrate.png'))
print('ok')
