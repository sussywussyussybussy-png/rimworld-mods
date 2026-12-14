# Round 591 (14 Dec): the drowned kitchen's stations. A chopping block (a great round end-grain butcher's block on three
# stout legs, scored and hollowed in the middle from years of chopping, a cleaver sunk in it), a bread oven (a domed
# brick oven, its iron door open on a black mouth with an ember glow, a long wooden peel leaning on it), an ice chest (an
# oak chest lined in zinc, its lid up, a block of ice still in it and the drip tray under) and a ticket rail (the long
# steel rail over the pass, a row of order tickets clipped along it and the bell at the end). Seen from above. 128.
#   python art_kitchen591.py <OpenSeas Textures>/Cesspit/Features
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

ROOT = sys.argv[1]
S = 4
W = 128 * S
OL = (24, 20, 18, 255)
WOOD, WOODD, WOODL = (176, 128, 80, 255), (110, 74, 44, 255), (214, 172, 120, 255)
OAK, OAKD = (150, 104, 60, 255), (92, 62, 34, 255)
STEEL, STEELD, STEELL = (176, 182, 190, 255), (100, 106, 116, 255), (230, 234, 238, 255)
BRICK, BRICKD, BRICKL = (168, 76, 52, 255), (104, 42, 30, 255), (206, 120, 90, 255)
ZINC = (190, 198, 200, 255)
ICE, ICED = (214, 240, 250, 230), (150, 200, 225, 255)
PAPER = (246, 240, 222, 255)


def save(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(ROOT, name + '.png'))


def sc(pts): return [(x * S, y * S) for x, y in pts]
def new(): return Image.new('RGBA', (W, W), (0, 0, 0, 0))
def lw(w): return max(1, int(w * S))


def shadow(im, box, blur=3, a=90):
    s = new(); ImageDraw.Draw(s).ellipse(sc([box[:2], box[2:]]), fill=(0, 0, 0, a))
    im.alpha_composite(s.filter(ImageFilter.GaussianBlur(blur * S)))


def chopping_block():
    rnd = random.Random(5911)
    im = new()
    shadow(im, (18, 26, 116, 120))
    d = ImageDraw.Draw(im)
    for a in (100, 220, 340):   # three stout legs showing past the rim
        x, y = 64 + math.cos(math.radians(a)) * 46, 68 + math.sin(math.radians(a)) * 46
        d.ellipse(sc([(x - 8, y - 8), (x + 8, y + 8)]), fill=WOODD, outline=OL)
    d.ellipse(sc([(14, 18), (114, 118)]), fill=WOOD, outline=OL, width=lw(1.6))
    for r in range(8, 48, 6):   # the end grain's rings
        d.ellipse(sc([(64 - r, 68 - r), (64 + r, 68 + r)]), outline=WOODD[:3] + (110,), width=lw(0.8))
    for k in range(6):   # the cracks running in from the rim
        a = math.radians(rnd.uniform(0, 360))
        d.line(sc([(64 + math.cos(a) * 49, 68 + math.sin(a) * 49), (64 + math.cos(a) * rnd.uniform(28, 40), 68 + math.sin(a) * rnd.uniform(28, 40))]), fill=WOODD, width=lw(1))
    hol = new(); ImageDraw.Draw(hol).ellipse(sc([(36, 42), (92, 94)]), fill=(80, 50, 26, 110))   # hollowed in the middle
    im.alpha_composite(hol.filter(ImageFilter.GaussianBlur(5 * S)))
    d = ImageDraw.Draw(im)
    for _ in range(40):   # the score marks
        x, y = rnd.uniform(34, 94), rnd.uniform(40, 96)
        a = math.radians(rnd.uniform(0, 180)); L = rnd.uniform(4, 10)
        d.line(sc([(x - math.cos(a) * L, y - math.sin(a) * L), (x + math.cos(a) * L, y + math.sin(a) * L)]), fill=WOODD[:3] + (150,), width=lw(0.6))
    # the cleaver, sunk in it
    d.polygon(sc([(44, 54), (82, 48), (86, 70), (48, 76)]), fill=STEEL, outline=OL)
    d.line(sc([(44, 54), (48, 76)]), fill=STEELL, width=lw(1.6))
    d.ellipse(sc([(76, 54), (82, 60)]), fill=(40, 40, 44, 255))
    d.rounded_rectangle(sc([(84, 54), (114, 64)]), radius=2 * S, fill=(60, 40, 26, 255), outline=OL)   # the handle
    for x in (92, 104): d.ellipse(sc([(x - 1.4, 57.6), (x + 1.4, 60.4)]), fill=STEELL)
    save(im, 'ChoppingBlock')


def bread_oven():
    rnd = random.Random(5912)
    im = new()
    shadow(im, (10, 20, 120, 124))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(10, 12), (118, 116)]), fill=BRICK, outline=OL, width=lw(1.6))   # the dome from above
    for ring in range(4):   # brick courses round the dome
        r = 52 - ring * 12
        d.ellipse(sc([(64 - r, 64 - r), (64 + r, 64 + r)]), outline=BRICKD, width=lw(0.9))
        n = 18 - ring * 3
        for k in range(n):
            a = math.radians(k * 360 / n + ring * 9)
            d.line(sc([(64 + math.cos(a) * r, 64 + math.sin(a) * r), (64 + math.cos(a) * (r - 12), 64 + math.sin(a) * (r - 12))]), fill=BRICKD, width=lw(0.8))
    lt = new(); ImageDraw.Draw(lt).ellipse(sc([(24, 20), (80, 66)]), fill=BRICKL[:3] + (120,))
    im.alpha_composite(lt.filter(ImageFilter.GaussianBlur(8 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(54, 54), (74, 74)]), fill=(70, 64, 60, 255), outline=OL)   # the flue
    d.ellipse(sc([(58, 58), (70, 70)]), fill=(20, 18, 18, 255))
    # the mouth at the front (bottom), the door open
    d.chord(sc([(38, 96), (90, 132)]), 180, 360, fill=(26, 18, 14, 255), outline=OL)
    glow = new(); ImageDraw.Draw(glow).ellipse(sc([(48, 102), (80, 118)]), fill=(255, 130, 40, 170))
    im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(90, 112), (108, 104), (110, 118), (92, 122)]), fill=(56, 56, 60, 255), outline=OL)   # the iron door, swung open
    # the long wooden peel, leaning across it
    d.line(sc([(16, 120), (70, 30)]), fill=OL, width=lw(4.4))
    d.line(sc([(16, 120), (70, 30)]), fill=WOODL, width=lw(2.8))
    d.polygon(sc([(66, 36), (80, 14), (94, 22), (82, 44)]), fill=WOODL, outline=OL)
    save(im, 'BreadOven')


def ice_chest():
    rnd = random.Random(5913)
    im = new()
    shadow(im, (12, 30, 120, 120))
    d = ImageDraw.Draw(im)
    d.rectangle(sc([(14, 40), (114, 112)]), fill=OAK, outline=OL, width=lw(1.6))   # the oak chest
    for y in range(48, 112, 10): d.line(sc([(16, y), (112, y)]), fill=OAKD, width=lw(0.8))
    for x in (14, 110): d.rectangle(sc([(x, 40), (x + 4, 112)]), fill=STEELD, outline=OL)   # iron corner straps
    d.rectangle(sc([(22, 48), (106, 104)]), fill=ZINC, outline=OL)   # the zinc lining, lid up
    d.rectangle(sc([(26, 52), (102, 100)]), fill=(150, 170, 176, 255))
    # the block of ice still in it
    ice = new(); idr = ImageDraw.Draw(ice)
    idr.polygon(sc([(34, 60), (84, 56), (90, 90), (40, 96)]), fill=ICE, outline=ICED)
    idr.line(sc([(40, 64), (78, 60)]), fill=(255, 255, 255, 230), width=lw(2))
    for _ in range(8):
        x, y = rnd.uniform(44, 82), rnd.uniform(64, 90)
        idr.line(sc([(x, y), (x + rnd.uniform(-6, 6), y + rnd.uniform(3, 8))]), fill=ICED, width=lw(0.7))
    im.alpha_composite(ice)
    d = ImageDraw.Draw(im)
    # the lid, standing up behind (top)
    d.polygon(sc([(14, 40), (114, 40), (108, 14), (20, 14)]), fill=OAK, outline=OL)
    for y in (20, 28, 34): d.line(sc([(20, y), (108, y)]), fill=OAKD, width=lw(0.8))
    d.rectangle(sc([(58, 20), (70, 26)]), fill=STEEL, outline=OL)   # the hasp
    for x, y in ((96, 108), (104, 116), (28, 114)):   # drips
        d.ellipse(sc([(x - 2, y - 2), (x + 2, y + 2)]), fill=ICED)
    save(im, 'IceChest')


def ticket_rail():
    rnd = random.Random(5914)
    im = new()
    shadow(im, (6, 52, 122, 92), blur=3, a=80)
    d = ImageDraw.Draw(im)
    d.rounded_rectangle(sc([(6, 54), (122, 64)]), radius=3 * S, fill=STEEL, outline=OL)   # the rail
    d.line(sc([(10, 57), (118, 57)]), fill=STEELL, width=lw(1.4))
    for k in range(6):   # the order tickets hanging off it
        x = 12 + k * 16 + rnd.uniform(-1, 1)
        h = rnd.uniform(26, 36); tilt = rnd.uniform(-3, 3)
        d.polygon(sc([(x, 62), (x + 12, 62), (x + 12 + tilt, 62 + h), (x + tilt, 62 + h)]), fill=PAPER, outline=OL)
        for j in range(4):
            yy = 68 + j * 6
            if yy < 60 + h - 2: d.line(sc([(x + 2 + tilt * (yy - 62) / h, yy), (x + rnd.uniform(6, 10) + tilt * (yy - 62) / h, yy)]), fill=(80, 70, 70, 255), width=lw(0.8))
        if k % 3 == 1: d.line(sc([(x + 1, 64), (x + 11 + tilt, 60 + h)]), fill=(200, 40, 40, 255), width=lw(1))   # one crossed off
        d.rectangle(sc([(x + 3, 58), (x + 9, 63)]), fill=STEELD, outline=OL)   # the clip
    # the bell at the end
    d.ellipse(sc([(98, 26), (122, 50)]), fill=(224, 190, 90, 255), outline=OL)
    d.ellipse(sc([(104, 32), (116, 44)]), fill=(250, 226, 140, 255))
    d.ellipse(sc([(108, 36), (112, 40)]), fill=(120, 90, 30, 255))
    save(im, 'TicketRail')


chopping_block(); bread_oven(); ice_chest(); ticket_rail()
print('ok')
