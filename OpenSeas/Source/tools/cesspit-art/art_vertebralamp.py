# Round 209 of the perfect cesspit: a lamp for the whale fall, and its night twin. 128x128 each, 1x1.
#   VertebraLamp.png     one of the whale's own vertebrae, its middle hollowed out into a bowl of rendered oil, a rope
#                        wick laid over the rim, and the diggers' tin oil can beside it. Unlit.
#   VertebraLampLit.png  the same, lit: a flame on the wick, the oil shining, a warm glow round it.
#   python art_vertebralamp.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OL = (30, 28, 28, 255)
BONE, BONE2, BONE3 = (238, 228, 200, 255), (206, 192, 158, 255), (176, 160, 124, 255)
OIL, OIL2 = (58, 44, 30, 255), (96, 74, 44, 255)
WICK, WICK2 = (196, 176, 130, 255), (150, 128, 90, 255)
TIN, TIN2 = (150, 152, 156, 255), (104, 106, 112, 255)
FLAME, FLAME2 = (255, 200, 90, 255), (255, 246, 210, 255)
CX, CY, R = 56, 62, 29


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def spike(d, ang, length, half):
    a = math.radians(ang)
    ux, uy = math.cos(a), math.sin(a)
    px, py = -uy, ux
    bx, by = CX + ux * (R - 4), CY + uy * (R - 4)
    d.polygon(sc([(bx + px * half, by + py * half), (CX + ux * (R + length), CY + uy * (R + length)), (bx - px * half, by - py * half)]),
              fill=BONE2, outline=OL, width=int(2 * S))


def lamp(lit):
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    if lit:
        glow = Image.new('RGBA', im.size, (0, 0, 0, 0))
        ImageDraw.Draw(glow).ellipse(sc([(78 - 34, 40 - 30), (78 + 26, 40 + 34)]), fill=(255, 196, 110, 190))
        im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(9 * S)))
    d = ImageDraw.Draw(im)
    # shadow
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ImageDraw.Draw(sh).ellipse(sc([(CX - R - 4, CY - R + 10), (CX + R + 8, CY + R + 8)]), fill=(0, 0, 0, 70))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    # the spines of the bone: up, and the two wings
    spike(d, -90, 22, 7)
    spike(d, 200, 16, 5)
    spike(d, -20, 16, 5)
    # the body of the vertebra
    d.ellipse(sc([(CX - R, CY - R), (CX + R, CY + R)]), fill=BONE, outline=OL, width=int(2.4 * S))
    d.arc(sc([(CX - R + 3, CY - R + 3), (CX + R - 3, CY + R - 3)]), 20, 160, fill=BONE3, width=int(3 * S))
    d.ellipse(sc([(CX - R + 7, CY - R + 7), (CX + R - 7, CY + R - 7)]), outline=BONE2, width=int(1.6 * S))
    # the bowl cut into it, full of oil
    br = 15
    d.ellipse(sc([(CX - br - 2, CY - br - 2), (CX + br + 2, CY + br + 2)]), fill=BONE3, outline=OL, width=int(2 * S))
    d.ellipse(sc([(CX - br, CY - br + 2), (CX + br, CY + br)]), fill=OIL)
    shine = (255, 214, 140, 255) if lit else OIL2
    d.arc(sc([(CX - br + 4, CY - br + 5), (CX + br - 4, CY + br - 3)]), 200, 280, fill=shine, width=int((2.2 if lit else 1.6) * S))
    # the wick: a twist of rope from the oil, over the rim, its tip up
    pts = [(CX + 4, CY - 2), (CX + 10, CY - 8), (CX + 15, CY - 14), (CX + 19, CY - 19)]
    d.line(sc(pts), fill=OL, width=int(4.6 * S), joint='curve')
    d.line(sc(pts), fill=WICK, width=int(2.6 * S), joint='curve')
    for (x, y) in pts[1:]:
        d.line(sc([(x - 1.2, y + 1.4), (x + 1.2, y - 0.2)]), fill=WICK2, width=int(1 * S))
    tip = pts[-1]
    if lit:
        x, y = tip
        d.polygon(sc([(x + 1, y - 13), (x + 4.6, y - 3), (x + 0.6, y + 1.4), (x - 3.4, y - 3.4)]), fill=FLAME, outline=OL, width=S)
        d.polygon(sc([(x + 0.8, y - 8), (x + 2.2, y - 3), (x + 0.6, y - 0.6), (x - 1.2, y - 3)]), fill=FLAME2)
    else:
        d.ellipse(sc([(tip[0] - 1.8, tip[1] - 1.8), (tip[0] + 1.8, tip[1] + 1.8)]), fill=(40, 34, 30, 255))
    # the diggers' tin oil can, bottom right
    x0, y0 = 92, 84
    d.polygon(sc([(x0 + 14, y0 + 4), (x0 + 24, y0 - 6), (x0 + 26, y0 - 4), (x0 + 16, y0 + 7)]), fill=TIN2, outline=OL, width=int(1.6 * S))
    d.rectangle(sc([(x0, y0), (x0 + 16, y0 + 20)]), fill=TIN, outline=OL, width=int(2 * S))
    d.ellipse(sc([(x0, y0 - 3), (x0 + 16, y0 + 3)]), fill=TIN2, outline=OL, width=int(1.6 * S))
    d.line(sc([(x0 + 3, y0 + 4), (x0 + 3, y0 + 18)]), fill=(196, 198, 202, 255), width=int(1.6 * S))
    d.arc(sc([(x0 + 2, y0 - 10), (x0 + 14, y0 + 2)]), 180, 360, fill=OL, width=int(1.6 * S))
    return im


save(lamp(False), 'VertebraLamp')
save(lamp(True), 'VertebraLampLit')
print('ok')
