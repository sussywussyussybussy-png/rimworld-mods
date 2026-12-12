# The drowned barber's (round 7 of the perfect cesspit): the pole outside, the till, the towel steamer, the shaving stand,
# the waiting table, the cap pegs, a dustbin and a pillar box for the street; and the reflections: the chair in the
# mirror (the real chair flipped and gone green) and, at night, the chair in the mirror with somebody in it.
#   python art_barber.py "<...>/Source/staged/files/Textures/OpenSeas/Cesspit/Features"
import os
from PIL import Image, ImageOps, ImageEnhance
from furniture_base import *
RED = (190, 36, 40, 255); WHITE = (240, 240, 236, 255); BRASS = (214, 178, 84, 255); COPPER = (190, 110, 60, 255)
GLASS = (200, 226, 230, 170); GREENB = (60, 110, 120, 255); LEATHER = (120, 30, 30, 255)

c = C()   # the barber's pole: a red-and-white spiral in a glass case on a bracket, a brass ball on top
stripes = C(); stripes.r(46, 12, 82, 116, WHITE, ol=None, w=0)
for k in range(-4, 9): stripes.p([(46, 12 + k * 14), (82, 12 + k * 14 + 20), (82, 12 + k * 14 + 28), (46, 12 + k * 14 + 8)], RED, ol=None, w=0)
mask = Image.new('L', stripes.im.size, 0); __import__('PIL.ImageDraw', fromlist=['x']).Draw(mask).rectangle([46 * 4, 12 * 4, 82 * 4, 116 * 4], fill=255)
c.im.paste(stripes.im, (0, 0), mask)
c.r(46, 12, 82, 116, None, w=3); c.r(52, 14, 58, 114, (255, 255, 255, 90), ol=None, w=0)
c.r(40, 2, 88, 12, BRASS, rad=4); c.r(40, 116, 88, 126, BRASS, rad=4); c.e(54, 0, 74, 12, BRASS)
c.save('BarberPole')

c = C()   # the till: a little brass till on the end of the counter, the drawer out, a saucer of change
c.r(4, 40, 124, 100, WOOD, rad=3); c.r(10, 46, 118, 94, (150, 108, 70, 255), w=1)
c.r(30, 20, 82, 70, BRASS, rad=4); c.r(36, 26, 76, 40, (240, 230, 190, 255), w=1)
for x in range(38, 76, 8):
    for y in (46, 56): c.e(x, y, x + 6, y + 6, WHITE, w=1)
c.r(34, 70, 78, 84, (170, 140, 70, 255), w=2)
c.e(92, 52, 114, 74, WHITE, w=1.5); c.e(98, 58, 104, 64, BRASS, w=1); c.e(104, 60, 110, 66, (180, 180, 186, 255), w=1)
c.save('BarberTill')

c = C()   # the towel steamer: a copper urn on legs, a lid, hot towels rolled in its rack, still steaming
c.l([(36, 120), (44, 96)], WOODD, 4); c.l([(92, 120), (84, 96)], WOODD, 4)
c.e(28, 28, 100, 104, COPPER); c.e(36, 36, 92, 96, (214, 140, 80, 255), w=1)
for x in (40, 54, 68, 82) if False else (42, 56, 70):
    c.r(x, 50, x + 14, 82, WHITE, rad=6, w=1.5)
c.e(54, 16, 74, 30, BRASS); c.l([(48, 10), (52, 2)], (230, 236, 240, 140), 3); c.l([(78, 10), (74, 2)], (230, 236, 240, 140), 3)
c.save('TowelSteamer')

c = C()   # the shaving stand: a marble-topped washstand, a basin and jug, the mugs with their brushes, a strop hanging
c.r(6, 36, 122, 112, (230, 226, 220, 255), rad=3); c.r(6, 100, 122, 112, WOODD)
c.e(30, 44, 74, 84, WHITE); c.e(38, 52, 66, 76, (190, 214, 220, 255), w=1)
for x in (82, 98): c.r(x, 46, x + 14, 64, WHITE, rad=3, w=1.5); c.e(x + 2, 40, x + 12, 50, (230, 220, 200, 255), w=1)
c.r(84, 72, 116, 92, (40, 50, 60, 255), w=1); c.l([(88, 82), (112, 82)], (200, 200, 210, 255), 2)
c.r(14, 4, 24, 100, (130, 80, 46, 255), w=1.5); c.e(12, 0, 26, 10, BRASS, w=1.5)
c.save('ShavingStand')

c = C()   # the waiting table: a low table with the magazines fanned out on it, an ashtray, a comic for the boys
c.r(10, 28, 118, 100, WOOD, rad=6); c.r(16, 34, 112, 94, (150, 110, 70, 255), w=1)
for i, col in enumerate([(220, 190, 110, 255), (200, 80, 70, 255), (120, 160, 200, 255)]):
    c.p([(26 + i * 10, 44 + i * 4), (62 + i * 10, 40 + i * 4), (66 + i * 10, 80 + i * 4), (30 + i * 10, 84 + i * 4)], col, w=1.5)
c.e(84, 46, 106, 68, (170, 180, 186, 255), w=1.5); c.e(90, 52, 100, 62, (90, 90, 96, 255), w=1)
c.save('WaitingTable')

c = C()   # the cap pegs: a board of brass pegs by the door, a flat cap, a trilby, a schoolboy's cap, a muffler
c.r(4, 24, 124, 40, WOOD, rad=2)
for x in (20, 52, 84, 112): c.e(x - 4, 28, x + 4, 36, BRASS, w=1)
c.e(6, 34, 36, 58, (110, 104, 90, 255)); c.r(8, 44, 34, 50, (90, 84, 72, 255), w=0)
c.e(36, 30, 70, 62, (70, 60, 50, 255)); c.r(40, 44, 66, 50, (40, 34, 30, 255), w=0)
c.e(70, 34, 98, 56, (40, 60, 120, 255)); c.l([(76, 44), (92, 44)], (220, 190, 60, 255), 2)
c.r(106, 36, 118, 120, (150, 40, 50, 255), w=1.5)
for y in range(46, 116, 12): c.l([(106, y), (118, y)], (230, 200, 90, 255), 2)
c.save('CapPegs')

c = C()   # a dustbin: a galvanised bin with its lid on crooked
c.e(24, 24, 104, 104, TIN); c.e(30, 30, 98, 98, (170, 176, 182, 255), w=1)
c.e(20, 16, 100, 96, (206, 210, 214, 255)); c.r(52, 48, 68, 64, (150, 156, 162, 255), rad=3, w=2)
c.save('Dustbin')

c = C()   # a pillar box: red, round, the slot, the plate with the times of collection
c.e(26, 26, 102, 102, RED); c.e(32, 32, 96, 96, (210, 50, 50, 255), w=1)
c.r(46, 54, 82, 62, (30, 20, 20, 255), w=0); c.r(52, 68, 76, 84, WHITE, w=1)
c.save('PillarBox')

# the reflections: the chair in the mirror is the real chair, the wrong way round, gone green and cold
src = Image.open(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', '..', 'Textures', 'OpenSeas', 'Cesspit', 'Features', 'BarberChair', 'BarberChairA.png')).convert('RGBA')
flip = ImageOps.mirror(src)
r, g, b, a = flip.split()
mono = ImageOps.grayscale(flip.convert('RGB'))
tint = Image.merge('RGB', [mono.point(lambda v: int(v * 0.55)), mono.point(lambda v: int(v * 0.92 + 10)), mono.point(lambda v: int(v * 0.88 + 14))])
tint = Image.blend(tint, flip.convert('RGB'), 0.25)
refl = Image.merge('RGBA', list(tint.split()) + [a.point(lambda v: int(v * 0.85))])
refl.save(os.path.join(OUT, 'ReflectedChair.png'))
# at night there is somebody in it: a figure under a white cape, sitting very still, its face to the glass
c = C(); c.im = refl.resize((512, 512), Image.NEAREST).copy(); c.d = __import__('PIL.ImageDraw', fromlist=['x']).Draw(c.im)
c.p([(50, 40), (96, 36), (104, 96), (40, 100)], (214, 230, 228, 235), ol=(120, 150, 150, 255), w=2)
c.e(58, 14, 88, 44, (170, 196, 192, 235), ol=(110, 140, 140, 255), w=2)
c.save('ReflectedSitter')
print('ok')

# the hotel's cabs (fixing round 5, which borrowed the garage's uncollected car): a black taxicab on the rank, its flag up
for lit in (False, True):
    c = C()
    BLACK = (40, 42, 46, 255); BLK2 = (60, 62, 68, 255)
    c.r(22, 2, 106, 126, BLACK, rad=12); c.r(28, 10, 100, 40, BLK2, rad=6, w=1.5)
    c.r(32, 14, 96, 36, (150, 170, 180, 255), w=1); c.r(30, 48, 98, 98, BLK2, rad=4, w=1.5)
    c.r(32, 104, 96, 118, (150, 170, 180, 255), w=1)
    for x, y in [(18, 22), (110, 22), (18, 104), (110, 104)]: c.r(x - 6, y - 12, x + 6, y + 12, (20, 20, 22, 255), rad=3)
    for x in (30, 98): c.e(x - 6, 0, x + 6, 10, (255, 240, 190, 255) if lit else (200, 200, 190, 255), w=1.5)
    c.r(50, 60, 78, 74, (250, 200, 80, 255) if lit else (150, 130, 80, 255), rad=3, w=1.5)   # the FOR HIRE sign
    c.l([(54, 67), (74, 67)], (60, 40, 20, 255), 2)
    if lit:
        c.e(40, 50, 88, 84, None, ol=(255, 220, 120, 120), w=2)
    c.save('TaxicabLit' if lit else 'Taxicab')
print('cabs ok')

c = C()   # a shop window across the street with its blind pulled down: early closing, a CLOSED card on a string
c.r(2, 6, 126, 122, (70, 60, 52, 255)); c.r(10, 14, 118, 114, (60, 90, 100, 255), w=2)
c.r(10, 14, 118, 84, (214, 190, 140, 255), w=2)
for y in range(18, 84, 10): c.l([(12, y), (116, y)], (190, 160, 110, 255), 2)
c.e(58, 78, 70, 90, (200, 170, 90, 255), w=1.5)
c.l([(50, 92), (64, 86), (78, 92)], (60, 50, 40, 255), 1); c.r(42, 92, 86, 108, (240, 236, 220, 255), w=1.5)
c.l([(48, 100), (80, 100)], (150, 30, 30, 255), 2)
c.save('ShopBlind')
print('blind ok')
