# Drawing helpers for cesspit feature art (128x128 RGBA, drawn at 4x and downsampled).
# Use:  from furniture_base import *   then  c = C(); c.r(...); c.e(...); c.l(...); c.p(...); c.save('Name')
# Coordinates are in 0..128. OUT (where PNGs go) is the first command-line argument.
import sys, os, random
from PIL import Image, ImageDraw
OUT = sys.argv[1]; S = 4; OL = (28, 30, 36, 255)
class C:
    def __init__(s): s.im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0)); s.d = ImageDraw.Draw(s.im)
    def r(s, x0, y0, x1, y1, f, ol=OL, w=3, rad=0):
        b = [x0 * S, y0 * S, x1 * S, y1 * S]
        if rad: s.d.rounded_rectangle(b, rad * S, fill=f, outline=ol, width=int(w * S))
        else: s.d.rectangle(b, fill=f, outline=ol, width=int(w * S))
    def e(s, x0, y0, x1, y1, f, ol=OL, w=3): s.d.ellipse([x0 * S, y0 * S, x1 * S, y1 * S], fill=f, outline=ol, width=int(w * S))
    def l(s, pts, f=OL, w=3): s.d.line([(x * S, y * S) for x, y in pts], fill=f, width=int(w * S))
    def p(s, pts, f, ol=OL, w=3): s.d.polygon([(x * S, y * S) for x, y in pts], fill=f, outline=ol, width=int(w * S))
    def save(s, name):
        os.makedirs(OUT, exist_ok=True); s.im.resize((128, 128), Image.LANCZOS).save(os.path.join(OUT, name + '.png'))
WOOD = (132, 92, 58, 255); WOODD = (98, 66, 42, 255); STEEL = (150, 164, 176, 255); STEELD = (112, 124, 136, 255)
SLATE = (84, 92, 100, 255); CREAM = (238, 228, 200, 255); MILK = (246, 244, 236, 255); TIN = (192, 198, 204, 255)

