# Round 346 of the perfect cesspit: the drowned cinema's drive-in, on the waste ground south of the picture house.
#   DriveInScreen.png                    the open-air screen on its timber scaffold, a silver film on it (256x128, 9x2).
#   DriveInCar/DriveInCar{A,B,C}.png     a car parked facing the screen, windows down, a speaker hooked on the door (2x3).
#   SpeakerPost/SpeakerPost{A,B}.png     a post between two bays, a speaker either side on its coiled lead (1x1).
#   python art_drivein.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math
from PIL import Image, ImageDraw, ImageFilter

ROOT = sys.argv[1]
S = 4
OL = (30, 26, 28, 255)
CHROME, CHROMEH = (178, 184, 192, 255), (232, 236, 240, 255)
GLASS, GLASSH = (64, 84, 100, 255), (120, 150, 170, 255)
TIMBER, TIMBERD = (126, 92, 58, 255), (90, 64, 40, 255)
SPK, SPKD = (96, 100, 96, 255), (60, 62, 60, 255)
SH = (0, 0, 0, 50)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, folder, name, size=(128, 128)):
    d = os.path.join(ROOT, folder) if folder else ROOT
    os.makedirs(d, exist_ok=True)
    im.resize(size, Image.LANCZOS).save(os.path.join(d, name + '.png'))


def car(paint, light, dark, roof, name):
    # top-down, nose to the bottom (towards the screen); the body 2 cells by 3 in a 3.4-cell square: x 26..102, y 8..120
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    x0, x1, y0, y1 = 30, 98, 10, 118
    d.rounded_rectangle(sc([(x0 + 3, y0 + 4), (x1 + 3, y1 + 4)]), 14 * S, fill=SH)
    # bumpers
    for y in (y0 - 1, y1 - 5):
        d.rounded_rectangle(sc([(x0 + 2, y), (x1 - 2, y + 6)]), 3 * S, fill=CHROME, outline=OL, width=int(1.6 * S))
    # the body, wings bulging at front and back
    d.rounded_rectangle(sc([(x0, y0 + 3), (x1, y1 - 3)]), 16 * S, fill=paint, outline=OL, width=int(2.2 * S))
    d.line(sc([(x0 + 5, y0 + 18), (x0 + 5, y1 - 18)]), fill=light, width=int(2.4 * S))
    d.line(sc([(x1 - 5, y0 + 18), (x1 - 5, y1 - 18)]), fill=dark, width=int(2.4 * S))
    # bonnet (bottom) and boot (top) creases, the headlamps
    d.line(sc([(64, y1 - 10), (64, 84)]), fill=dark, width=int(1.4 * S))
    for x in (x0 + 9, x1 - 9):
        d.ellipse(sc([(x - 5, y1 - 13), (x + 5, y1 - 5)]), fill=(250, 244, 210, 255), outline=OL, width=int(1.2 * S))
        d.ellipse(sc([(x - 4, y0 + 6), (x + 4, y0 + 12)]), fill=(200, 40, 36, 255), outline=OL, width=int(1.2 * S))
    # the glasshouse: windscreen, roof, rear window, the side windows wound down
    d.polygon(sc([(x0 + 10, 82), (x1 - 10, 82), (x1 - 13, 70), (x0 + 13, 70)]), fill=GLASS, outline=OL)
    d.line(sc([(x0 + 15, 78), (x0 + 24, 72)]), fill=GLASSH, width=int(1.6 * S))
    d.polygon(sc([(x0 + 13, 70), (x1 - 13, 70), (x1 - 13, 40), (x0 + 13, 40)]), fill=roof, outline=OL)
    d.polygon(sc([(x0 + 13, 40), (x1 - 13, 40), (x1 - 10, 30), (x0 + 10, 30)]), fill=GLASS, outline=OL)
    for (a, b) in (((x0 + 10, 82), (x0 + 13, 70)), ((x1 - 10, 82), (x1 - 13, 70))):
        d.line(sc([a, b]), fill=OL, width=int(2 * S))
    d.line(sc([(x0 + 13, 70), (x0 + 13, 40)]), fill=OL, width=int(2 * S)); d.line(sc([(x1 - 13, 70), (x1 - 13, 40)]), fill=OL, width=int(2 * S))
    d.line(sc([(x0 + 16, 66), (x0 + 16, 46)]), fill=(255, 255, 255, 90), width=int(2 * S))
    # the speaker hooked over the driver's door, its lead running back to the post
    d.rounded_rectangle(sc([(x0 - 6, 60), (x0 + 6, 72)]), 2 * S, fill=SPK, outline=OL, width=int(1.4 * S))
    for k in range(3): d.line(sc([(x0 - 3, 63 + k * 3), (x0 + 3, 63 + k * 3)]), fill=SPKD, width=S)
    d.line(sc([(x0 - 6, 66), (x0 - 12, 62), (x0 - 14, 50)]), fill=OL, width=int(1.6 * S), joint='curve')
    save(im, 'DriveInCar', name)


def speakerpost(name, flip):
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    big = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(52, 104), (78, 114)]), fill=SH)
    d.rectangle(sc([(60, 40), (68, 110)]), fill=(150, 154, 150, 255), outline=OL, width=int(1.8 * S))
    d.line(sc([(62, 44), (62, 106)]), fill=(196, 200, 196, 255), width=int(1.4 * S))
    d.rectangle(sc([(54, 36), (74, 42)]), fill=(150, 154, 150, 255), outline=OL, width=int(1.6 * S))
    for s in ((-1, 1) if not flip else (1,)):
        bx = 64 + s * 20
        d.rounded_rectangle(sc([(bx - 11, 44), (bx + 11, 64)]), 3 * S, fill=SPK, outline=OL, width=int(1.8 * S))
        for k in range(4): d.line(sc([(bx - 7, 48 + k * 4), (bx + 7, 48 + k * 4)]), fill=SPKD, width=int(1.2 * S))
        d.line(sc([(bx - 9, 46), (bx - 3, 46)]), fill=(150, 154, 150, 255), width=S)
        # the coiled lead down to the post's foot
        d.line(sc([(bx, 64), (bx + s * 4, 76), (bx - s * 2, 86), (bx + s * 3, 96), (64 + s * 3, 104)]), fill=OL, width=int(1.8 * S), joint='curve')
    if flip:
        # one speaker gone: the lead hangs cut
        d.line(sc([(54, 50), (48, 66), (50, 80)]), fill=OL, width=int(1.8 * S), joint='curve')
    im = im.crop((24 * S, 28 * S, 104 * S, 116 * S)).resize((int(80 * S * 1.36), int(88 * S * 1.36)), Image.LANCZOS)
    big.alpha_composite(im, (int(64 * S - 40 * S * 1.36), int(122 * S - 88 * S * 1.36)))
    save(big, 'SpeakerPost', name)


def screen():
    W, H = 256, 128
    im = Image.new('RGBA', (W * S, H * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    # the scaffold legs and braces
    for x in range(22, 240, 26):
        d.rectangle(sc([(x, 70), (x + 6, 124)]), fill=TIMBER, outline=OL, width=int(1.6 * S))
    for x in range(22, 214, 26):
        d.line(sc([(x + 6, 120), (x + 26, 80)]), fill=TIMBERD, width=int(3 * S))
        d.line(sc([(x + 6, 80), (x + 26, 120)]), fill=TIMBERD, width=int(3 * S))
    d.rectangle(sc([(14, 108), (244, 114)]), fill=TIMBER, outline=OL, width=int(1.4 * S))
    # the screen, silver-white, a film on it nobody made: a ship under sail, very faint
    d.rectangle(sc([(8, 6), (248, 82)]), fill=(70, 66, 64, 255), outline=OL, width=int(2.4 * S))
    face = Image.new('RGBA', (W * S, H * S), (0, 0, 0, 0))
    f = ImageDraw.Draw(face)
    f.rectangle(sc([(14, 12), (242, 76)]), fill=(226, 230, 234, 255))
    film = Image.new('RGBA', (W * S, H * S), (0, 0, 0, 0))
    g = ImageDraw.Draw(film)
    g.polygon(sc([(96, 62), (170, 62), (160, 70), (104, 70)]), fill=(96, 102, 112, 200))
    g.line(sc([(132, 62), (132, 22)]), fill=(96, 102, 112, 200), width=int(1.6 * S))
    g.polygon(sc([(134, 24), (158, 36), (134, 56)]), fill=(132, 138, 148, 170))
    g.polygon(sc([(130, 26), (108, 40), (130, 56)]), fill=(132, 138, 148, 170))
    g.line(sc([(20, 70), (236, 70)]), fill=(170, 176, 184, 120), width=int(1.4 * S))
    face.alpha_composite(film.filter(ImageFilter.GaussianBlur(1.2 * S)))
    for y in range(18, 76, 14):
        ImageDraw.Draw(face).line(sc([(14, y), (242, y)]), fill=(200, 206, 212, 60), width=S)
    im.alpha_composite(face)
    d = ImageDraw.Draw(im)
    d.rectangle(sc([(14, 12), (242, 76)]), outline=(46, 42, 40, 255), width=int(1.2 * S))
    save(im, None, 'DriveInScreen', (W, H))


car((132, 176, 206, 255), (180, 212, 232, 255), (92, 128, 156, 255), (236, 236, 228, 255), 'DriveInCarA')
car((226, 214, 186, 255), (246, 238, 216, 255), (176, 160, 128, 255), (190, 52, 46, 255), 'DriveInCarB')
car((150, 202, 170, 255), (196, 230, 206, 255), (100, 150, 118, 255), (150, 202, 170, 255), 'DriveInCarC')
speakerpost('SpeakerPostA', False)
speakerpost('SpeakerPostB', True)
screen()
print('ok')
