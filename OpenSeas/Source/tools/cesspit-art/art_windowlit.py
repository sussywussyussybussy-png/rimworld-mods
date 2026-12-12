# Round 122 of the perfect cesspit: WindowDisplayLit.png, the pawnshop's window display at night, a lamp lit behind the
# glass: the pane gone warm yellow, the velvet lifted out of the dark, a glint on every ring and watch-glass. Drawn over
# the day window (staged WindowDisplay.png).
#   python art_windowlit.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
day = Image.open(os.path.join(D, 'WindowDisplay.png')).convert('RGBA')
out = day.copy()
px = out.load()
W, H = out.size
for y in range(H):
    for x in range(W):
        r, g, b, a = px[x, y]
        if a == 0: continue
        if 8 <= y <= 38 and r > 150 and g > 170:                              # the pane, half clear by day: lamplight behind it
            px[x, y] = (255, 226, 150, 235) if a < 200 else (255, 240, 200, a)
        elif 44 <= y <= 118 and b > r + 20 and r < 70:                         # the velvet, lifted a little
            px[x, y] = (min(255, r + 30), min(255, g + 14), min(255, b + 34), a)
glow = Image.new('RGBA', out.size, (0, 0, 0, 0))
ImageDraw.Draw(glow).ellipse((14, 30, 114, 120), fill=(255, 220, 140, 70))
out = Image.alpha_composite(out, glow.filter(ImageFilter.GaussianBlur(10)))
d = ImageDraw.Draw(out)
for (cx, cy) in ((31, 63), (63, 63), (96, 63), (31, 81), (63, 81), (96, 81), (31, 104), (63, 104), (96, 104)):   # a glint on each
    d.rectangle((cx + 4, cy - 8, cx + 5, cy - 7), fill=(255, 255, 240, 255))
out.save(os.path.join(D, 'WindowDisplayLit.png'))
print('ok')
