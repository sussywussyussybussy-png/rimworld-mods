# Art for the music stage (Source/BarStage.cs) and its instruments (Source/StageKit.cs). Pillow, drawn at 4x and
# shrunk, flat colour with a dark outline and light from the upper left, as SushiBarArt.py.
# Run from the mod's root:  python3 Source/AudioGen/cloud/StageArt.py [name ...]
import sys, math
from PIL import Image, ImageDraw

OUT = 'Textures/OpenSeas/Cooking/'
INK = (40, 30, 34, 255)

def note(d, x, y, s, col):
    # a quaver: a filled oval head, a stem and a flag
    d.ellipse([x - 9 * s, y - 6 * s, x + 9 * s, y + 6 * s], fill=col, outline=INK, width=int(3 * s))
    d.rectangle([x + 6 * s, y - 46 * s, x + 10 * s, y], fill=col, outline=INK, width=int(2 * s))
    d.polygon([(x + 10 * s, y - 46 * s), (x + 30 * s, y - 30 * s), (x + 24 * s, y - 22 * s), (x + 10 * s, y - 34 * s)], fill=col, outline=INK)

def musicstage():
    # the Zone tab's button: a low wooden stage seen from the front, a shamisen on a stand, and two notes rising
    S = 512
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    # the stage: top in light boards, a darker front, a lip of light
    d.polygon([(40, 330), (472, 330), (440, 270), (72, 270)], fill=(196, 150, 96, 255), outline=INK, width=8)
    for k in range(1, 6):
        x0 = 72 + (440 - 72) * k / 6.0; x1 = 40 + (472 - 40) * k / 6.0
        d.line([(x0, 274), (x1, 326)], fill=(160, 116, 70, 255), width=5)
    d.rectangle([40, 330, 472, 420], fill=(122, 80, 50, 255), outline=INK, width=8)
    d.line([(48, 338), (464, 338)], fill=(224, 182, 124, 255), width=6)
    for x in (110, 256, 402):
        d.rectangle([x - 6, 350, x + 6, 412], fill=(96, 60, 38, 255))
    # the curtain at the back: a purple swag either side
    d.polygon([(40, 60), (150, 60), (110, 200), (60, 270), (40, 270)], fill=(122, 70, 150, 255), outline=INK, width=8)
    d.polygon([(472, 60), (362, 60), (402, 200), (452, 270), (472, 270)], fill=(122, 70, 150, 255), outline=INK, width=8)
    d.line([(64, 72), (120, 72), (92, 180)], fill=(170, 116, 196, 255), width=8)
    d.rectangle([30, 44, 482, 70], fill=(204, 160, 70, 255), outline=INK, width=8)
    # a shamisen leaning on the stage: a square body, a long neck, three pegs
    cx, cy = 240, 236
    d.line([(cx + 10, cy - 20), (cx + 96, cy - 190)], fill=INK, width=22)
    d.line([(cx + 10, cy - 20), (cx + 96, cy - 190)], fill=(70, 44, 32, 255), width=12)
    for k in range(3):
        px = cx + 82 + k * 6; py = cy - 160 - k * 12
        d.line([(px - 18, py), (px + 18, py + 4)], fill=INK, width=10)
        d.line([(px - 16, py), (px + 16, py + 4)], fill=(236, 220, 186, 255), width=5)
    d.rounded_rectangle([cx - 46, cy - 30, cx + 46, cy + 50], radius=14, fill=(240, 232, 214, 255), outline=INK, width=8)
    d.rounded_rectangle([cx - 34, cy - 18, cx + 34, cy + 38], radius=8, fill=(250, 246, 236, 255))
    d.line([(cx - 2, cy + 40), (cx + 80, cy - 176)], fill=(150, 140, 120, 255), width=2)
    # notes rising, top right and left
    note(d, 340, 170, 1.6, (250, 220, 120, 255))
    note(d, 150, 200, 1.2, (250, 220, 120, 255))
    im.resize((128, 128), Image.LANCZOS).save(OUT + 'MusicStage.png')

ALL = { 'musicstage': musicstage }
if __name__ == '__main__':
    for n in (sys.argv[1:] or list(ALL)): ALL[n]()
