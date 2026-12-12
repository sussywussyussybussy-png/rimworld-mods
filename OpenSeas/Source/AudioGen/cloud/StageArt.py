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

OUTL = (44, 30, 26, 255)
def canvas():
    im = Image.new('RGBA', (512, 512), (0, 0, 0, 0)); return im, ImageDraw.Draw(im)
def save(im, name): im.resize((128, 128), Image.LANCZOS).save(OUT + name + '.png')

def taiko():
    # a barrel drum on a low wooden cradle, its skin up and to the left, two sticks across it
    im, d = canvas()
    d.polygon([(110, 430), (402, 430), (370, 360), (142, 360)], fill=(112, 70, 40, 255), outline=OUTL, width=10)      # the cradle
    d.line([(150, 372), (362, 372)], fill=(150, 100, 60, 255), width=6)
    d.rounded_rectangle([96, 150, 416, 390], radius=90, fill=(150, 64, 40, 255), outline=OUTL, width=12)            # the barrel
    d.rounded_rectangle([118, 170, 230, 370], radius=60, fill=(178, 86, 56, 255))
    for y in (190, 350):
        d.line([(104, y), (408, y)], fill=OUTL, width=8)
        for x in range(124, 400, 34): d.ellipse([x - 7, y - 7, x + 7, y + 7], fill=(210, 180, 90, 255), outline=OUTL, width=3)   # the tacks
    d.ellipse([136, 76, 376, 196], fill=(236, 222, 190, 255), outline=OUTL, width=12)                               # the skin
    d.ellipse([170, 96, 300, 160], fill=(248, 240, 220, 255))
    d.ellipse([230, 118, 282, 146], fill=(150, 64, 40, 255))                                                        # the mon
    for a, b in (((300, 40), (440, 230)), ((340, 30), (470, 200))):
        d.line([a, b], fill=OUTL, width=22); d.line([a, b], fill=(214, 176, 120, 255), width=12)
    save(im, 'StageTaiko')

def koto():
    # a long zither lying corner to corner, bridges standing up under the strings
    im, d = canvas()
    body = [(40, 360), (360, 40), (470, 150), (150, 470)]
    d.polygon(body, fill=(170, 112, 62, 255), outline=OUTL, width=12)
    d.polygon([(60, 362), (360, 62), (398, 100), (98, 400)], fill=(196, 140, 84, 255))
    for k in range(9):                                                                                              # strings and bridges
        t = (k + 1) / 10.0
        x0, y0 = 70 + 70 * t, 380 + 70 * t; x1, y1 = 370 + 70 * t, 80 + 70 * t
        d.line([(x0, y0), (x1, y1)], fill=(244, 238, 220, 255), width=3)
        m = 0.3 + 0.45 * ((k * 37) % 10) / 10.0
        bx, by = x0 + (x1 - x0) * m, y0 + (y1 - y0) * m
        d.polygon([(bx - 12, by + 4), (bx + 4, by - 12), (bx + 10, by - 6), (bx - 6, by + 10)], fill=(240, 232, 210, 255), outline=OUTL)
    d.polygon([(40, 360), (150, 470), (178, 442), (68, 332)], fill=(110, 30, 34, 255), outline=OUTL, width=8)        # the end caps
    d.polygon([(360, 40), (470, 150), (442, 178), (332, 68)], fill=(110, 30, 34, 255), outline=OUTL, width=8)
    save(im, 'StageKoto')

def shakuhachi():
    # a bamboo flute standing in a small wooden stand, its notch at the top, nodes along it
    im, d = canvas()
    d.polygon([(160, 450), (352, 450), (326, 400), (186, 400)], fill=(112, 70, 40, 255), outline=OUTL, width=10)
    d.rounded_rectangle([206, 40, 300, 430], radius=40, fill=(196, 170, 90, 255), outline=OUTL, width=12)
    d.rounded_rectangle([222, 60, 250, 410], radius=14, fill=(226, 204, 124, 255))
    for y in (150, 260, 360):
        d.line([(212, y), (294, y)], fill=(130, 104, 50, 255), width=10)
    for y in (190, 230, 300, 330):
        d.ellipse([240, y - 11, 266, y + 11], fill=OUTL)                                                            # finger holes
    d.polygon([(206, 70), (300, 40), (300, 80)], fill=(120, 96, 46, 255), outline=OUTL)                            # the notched mouth
    d.rectangle([200, 400, 306, 430], fill=(90, 54, 32, 255), outline=OUTL, width=8)
    save(im, 'StageShakuhachi')

def biwa():
    # a pear-shaped lute, its neck bent back, four strings, a crescent sound hole
    im, d = canvas()
    d.line([(300, 200), (420, 60)], fill=OUTL, width=40); d.line([(300, 200), (420, 60)], fill=(96, 56, 34, 255), width=24)
    d.polygon([(410, 70), (470, 80), (486, 40), (440, 30)], fill=(96, 56, 34, 255), outline=OUTL, width=8)        # the bent pegbox
    for k in range(4):
        d.line([(430 + k * 12, 32 + k * 4), (452 + k * 12, 20 + k * 4)], fill=(236, 220, 186, 255), width=7)
    d.ellipse([70, 160, 370, 470], fill=(150, 86, 44, 255), outline=OUTL, width=12)
    d.ellipse([110, 200, 230, 340], fill=(182, 112, 62, 255))
    d.polygon([(250, 170), (330, 200), (360, 260), (300, 230)], fill=(150, 86, 44, 255))
    for cx in (150, 290):                                                                                           # the two crescent holes
        d.ellipse([cx - 22, 280, cx + 22, 316], fill=OUTL)
        d.ellipse([cx - 22, 270, cx + 22, 304], fill=(150, 86, 44, 255))
    d.rectangle([180, 380, 270, 400], fill=(80, 40, 24, 255), outline=OUTL, width=5)                               # the bridge
    for k in range(4):
        d.line([(196 + k * 20, 390), (400 + k * 6, 90 + k * 6)], fill=(240, 232, 214, 255), width=3)
    save(im, 'StageBiwa')

def conchhorn():
    # a great conch on a little driftwood stand: the spire to the left, knobs along the shoulder, the pink lip flaring right
    im, d = canvas()
    d.polygon([(130, 450), (390, 450), (360, 400), (160, 400)], fill=(150, 130, 104, 255), outline=OUTL, width=10)
    d.line([(170, 420), (350, 420)], fill=(180, 160, 130, 255), width=6)
    for x in (200, 300): d.rectangle([x, 340, x + 22, 404], fill=(120, 100, 78, 255), outline=OUTL, width=6)       # the posts
    shell = [(40, 236), (120, 200), (220, 150), (330, 120), (420, 150), (470, 230), (440, 330), (340, 390), (210, 370), (110, 300)]
    d.polygon(shell, fill=(232, 208, 172, 255), outline=OUTL, width=12)
    d.polygon([(70, 240), (150, 210), (240, 170), (300, 160), (230, 240), (130, 270)], fill=(246, 230, 204, 255))      # light on the top
    for (x0, y0), (x1, y1) in (((70, 232), (96, 262)), ((110, 214), (140, 282)), ((160, 192), (196, 310)), ((220, 166), (262, 340))):
        d.line([(x0, y0), (x1, y1)], fill=(176, 140, 104, 255), width=8)                                          # the whorls
    for x, y in ((190, 168), (250, 142), (310, 126), (370, 128)):
        d.polygon([(x - 16, y + 12), (x - 2, y - 30), (x + 14, y + 10)], fill=(232, 208, 172, 255), outline=OUTL)   # knobs
    d.polygon([(330, 170), (420, 170), (452, 240), (424, 330), (330, 364), (362, 290), (350, 220)], fill=(236, 150, 150, 255), outline=OUTL, width=10)
    d.polygon([(356, 196), (410, 196), (430, 244), (410, 310), (370, 330), (384, 270)], fill=(250, 200, 190, 255))   # the lip
    d.rectangle([20, 222, 58, 252], fill=(200, 170, 90, 255), outline=OUTL, width=6)                               # the mouthpiece
    save(im, 'StageConch')

def bone(d, x0, y0, x1, y1, w, col=(236, 228, 204, 255)):
    # a bone between two points: a shaft with a knuckle at each end
    d.line([(x0, y0), (x1, y1)], fill=OUTL, width=w + 10)
    for x, y in ((x0, y0), (x1, y1)):
        for dx, dy in ((-0.45, -0.45), (0.45, 0.45)):
            r = w * 0.75
            d.ellipse([x + dx * w - r - 5, y + dy * w - r - 5, x + dx * w + r + 5, y + dy * w + r + 5], fill=OUTL)
    d.line([(x0, y0), (x1, y1)], fill=col, width=w)
    for x, y in ((x0, y0), (x1, y1)):
        for dx, dy in ((-0.45, -0.45), (0.45, 0.45)):
            r = w * 0.75
            d.ellipse([x + dx * w - r, y + dy * w - r, x + dx * w + r, y + dy * w + r], fill=col)

def singingbone():
    # the item: a long hollow ivory bone with three holes along it, the light along its upper edge
    im, d = canvas()
    bone(d, 110, 400, 400, 110, 70)
    d.line([(150, 330), (330, 150)], fill=(250, 246, 230, 255), width=14)
    for k in range(3):
        x = 200 + k * 50; y = 310 - k * 50
        d.ellipse([x - 12, y - 12, x + 12, y + 12], fill=(90, 70, 60, 255), outline=OUTL, width=4)
    im.resize((128, 128), Image.LANCZOS).save('Textures/OpenSeas/Cesspit/PitSingingBone.png')

def bonexylophone():
    # the instrument: graded bones laid across a low frame of dark wood, two mallets on top
    im, d = canvas()
    d.polygon([(60, 150), (452, 190), (452, 330), (60, 430)], fill=(80, 52, 36, 255), outline=OUTL, width=12)
    d.polygon([(84, 176), (428, 208), (428, 316), (84, 402)], fill=(56, 36, 26, 255))
    for k in range(7):
        x = 104 + k * 53
        top = 168 + k * 5; bot = 410 - k * 15
        bone(d, x, top + 6, x, bot - 6, 18)
        d.line([(x - 6, top + 20), (x - 6, bot - 20)], fill=(252, 248, 236, 255), width=4)
    for a, b in (((300, 120), (470, 60)), ((320, 160), (490, 110))):
        d.line([a, b], fill=OUTL, width=16); d.line([a, b], fill=(150, 110, 70, 255), width=8)
        d.ellipse([b[0] - 20, b[1] - 20, b[0] + 20, b[1] + 20], fill=(200, 60, 60, 255), outline=OUTL, width=6)
    save(im, 'StageBoneXylophone')

ALL = { 'musicstage': musicstage, 'taiko': taiko, 'koto': koto, 'shakuhachi': shakuhachi, 'biwa': biwa, 'conchhorn': conchhorn, 'singingbone': singingbone, 'bonexylophone': bonexylophone }
if __name__ == '__main__':
    for n in (sys.argv[1:] or list(ALL)): ALL[n]()
