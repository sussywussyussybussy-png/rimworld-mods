# THE FISHMONGER'S SLAB (BarGrudgeJaw.cs, backlog 382): the fishmonger's pencil drawing of his slab with the grudge jaw
# drawn hanging over it and "next year?" written under it, on water-stained wrapping paper in a plain wooden frame.
#   python art_fishmongersketch.py <OpenSeas Textures>
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageFont

T = sys.argv[1]
S = 4
R = 128
OL = (40, 30, 22, 255)
PENCIL = (78, 74, 72, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


rnd = random.Random(5382)
im = Image.new('RGBA', (R * S, R * S), (0, 0, 0, 0))
sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).rectangle(sc([(16, 14), (116, 118)]), fill=(0, 0, 0, 110))
im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2.5 * S)))
d = ImageDraw.Draw(im)
d.rectangle(sc([(12, 10), (114, 114)]), fill=(132, 94, 58, 255), outline=OL, width=int(1.4 * S))            # the frame
d.rectangle(sc([(14, 12), (112, 16)]), fill=(162, 120, 78, 255))
d.rectangle(sc([(20, 18), (106, 106)]), fill=(232, 222, 196, 255), outline=(96, 70, 44, 255), width=int(1 * S))   # the paper
st = Image.new('RGBA', im.size, (0, 0, 0, 0)); sd = ImageDraw.Draw(st)
sd.ellipse(sc([(70, 70), (104, 100)]), fill=(196, 176, 140, 120)); sd.ellipse(sc([(22, 22), (40, 36)]), fill=(200, 184, 150, 90))
im.alpha_composite(st.filter(ImageFilter.GaussianBlur(3 * S)))
d = ImageDraw.Draw(im)
w = max(1, int(0.7 * S))
d.line(sc([(26, 76), (100, 76)]), fill=PENCIL, width=int(1 * S))                                            # the slab
d.line(sc([(30, 76), (30, 92)]), fill=PENCIL, width=w); d.line(sc([(96, 76), (96, 92)]), fill=PENCIL, width=w)
for row in range(2):                                                                                       # fish in rows on it
    for k in range(5):
        x, y = 32 + k * 13 + row * 4, 66 + row * 6
        d.ellipse(sc([(x - 5, y - 1.8), (x + 4, y + 1.8)]), outline=PENCIL, width=w)
        d.polygon(sc([(x + 4, y), (x + 7, y - 2), (x + 7, y + 2)]), outline=PENCIL)
        d.point(((x - 3) * S, y * S), fill=PENCIL)
d.line(sc([(84, 40), (84, 52)]), fill=PENCIL, width=w)                                                     # the scales, hung up
d.line(sc([(78, 52), (90, 52)]), fill=PENCIL, width=w)
d.arc(sc([(76, 52), (82, 58)]), 0, 180, fill=PENCIL, width=w); d.arc(sc([(86, 52), (92, 58)]), 0, 180, fill=PENCIL, width=w)
d.text((28 * S, 80 * S), "", fill=PENCIL)
# the grudge jaw, drawn in over it all, carefully, darker
jw = max(1, int(1.1 * S))
d.rounded_rectangle(sc([(36, 26), (70, 48)]), radius=3 * S, outline=(50, 44, 42, 255), width=jw)          # the plaque
d.arc(sc([(40, 28), (66, 46)]), 180, 360, fill=(50, 44, 42, 255), width=jw)                                # the jaw open
d.arc(sc([(40, 32), (66, 50)]), 0, 180, fill=(50, 44, 42, 255), width=jw)
for k in range(8):
    x = 42 + k * 3.2
    d.line(sc([(x, 37), (x + 0.6, 34.4)]), fill=(50, 44, 42, 255), width=w)
    d.line(sc([(x + 1.4, 41), (x + 1.8, 43.4)]), fill=(50, 44, 42, 255), width=w)
for k in range(4): d.line(sc([(30 + k * 2, 24 - k), (34 + k * 2, 22 - k)]), fill=PENCIL, width=w)        # little lines of glory round it
for k in range(4): d.line(sc([(72 + k * 2, 22 - k), (76 + k * 2, 24 - k)]), fill=PENCIL, width=w)
# "next year?" in pencil, a scrawl
try: font = ImageFont.truetype('/usr/share/fonts/truetype/freefont/FreeSansOblique.ttf', int(11 * S))
except Exception: font = ImageFont.load_default()
d.text((36 * S, 90 * S), "next year?", fill=(64, 60, 58, 255), font=font)
im.resize((R, R), Image.LANCZOS).save(os.path.join(T, 'Cooking', 'FishmongerSketch.png'))
print('ok')
