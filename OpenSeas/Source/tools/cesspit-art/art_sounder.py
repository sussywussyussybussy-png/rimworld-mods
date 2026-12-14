# The Sounder (PitSounder.cs), the unbottom's leviathan: a hadal snailfish as long as a ship, a great soft tadpole's head
# tapering into a long tail fringed all round with one continuous fin; no scales, soft pink and half see-through, so
# that its spine shows through it like a string of beads, and its slow red heart, and a swallowed lead or two; eyes
# like pinheads, a sucker disc under the chin. Its trophy, the last lead it swallowed (OS_PitSounderLead), a bell of
# lead on tarred line sucked shining clean; and its two dishes, sounder aspic (a moulded clear jelly with slivers of
# pale meat and pink skin set in it, turned out on a plate and sliced) and sounder sashimi (thick translucent slices on
# chilled slate with salt and oil).
#   python art_sounder.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_undertaker.py')).read()
exec(src[src.index("import sys"):src.index("def scars(")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

PK, PKD, PKL = (238, 176, 186, 205), (196, 120, 140, 230), (255, 222, 228, 215)
FIN = (240, 170, 186, 150)
BONE, BONED = (252, 244, 236, 255), (200, 170, 170, 255)
HEART = (196, 34, 58, 255)
LEAD, LEADD, LEADL = (128, 132, 142, 255), (78, 82, 92, 255), (214, 218, 226, 255)


def mask_of(*polys):
    m = Image.new('L', (W * S, W * S), 0); md = ImageDraw.Draw(m)
    for p in polys: md.polygon(sc(p), fill=255)
    return m


def inside(layer, m):
    layer.putalpha(ImageChops.multiply(layer.split()[3], m)); return layer


def sounder_side(rnd):
    # head to the right: the long tail on the left, the great soft head on the right
    spine = [(10 + t * 6.0, 118 + math.sin(t / 26 * math.pi * 1.4) * 5) for t in range(27)]
    ws = [3, 8, 14, 22, 32, 44, 58, 66]
    top, bot = tubei(spine, ws)
    hx, hy = spine[-1]
    head = blob(hx + 2, hy - 2, 30, 34, 48)
    body = poly(top, bot)
    im = new()
    # the fin fringing it all round the tail: one soft sheet above and below, rayed
    fin = new(); fd = ImageDraw.Draw(fin)
    nt, nb = int(len(top) * 0.72), int(len(bot) * 0.78)
    ftop = [(x - 2, y - 3 - 9 * math.sin(math.pi * min(1, (i + 2) / nt)) ** 0.6) for i, (x, y) in enumerate(top[:nt])]
    fbot = [(x - 2, y + 3 + 10 * math.sin(math.pi * min(1, (i + 2) / nb)) ** 0.6) for i, (x, y) in enumerate(bot[:nb])]
    tip = [(top[0][0] - 3, top[0][1] - 4), (0, 112), (-2, 119), (0, 126), (bot[0][0] - 3, bot[0][1] + 4)]
    fd.polygon(sc(spline(ftop, 4)[::-1] + tip + spline(fbot, 4) + bot[:nb][::-1] + top[:nt]), fill=FIN)
    for (a, b) in list(zip(top[:nt], ftop))[1::2] + list(zip(bot[:nb], fbot))[1::2]:
        fd.line(sc([a, b]), fill=(214, 130, 150, 170), width=max(1, int(0.6 * S)))
    im.alpha_composite(outlined(fin, 0.6))
    # the far pectoral, a broad soft fan
    pf = new(); ImageDraw.Draw(pf).polygon(sc([(150, 128)] + [(150 + 22 * math.cos(a), 128 + 22 * math.sin(a)) for a in [math.radians(v) for v in range(100, 171, 10)]]), fill=FIN)
    im.alpha_composite(outlined(pf, 0.6))
    m = mask_of(body, head)
    # what shows through it first, under the flesh: the spine like beads, the heart, a swallowed lead
    inn = new(); idd = ImageDraw.Draw(inn)
    for i, (x, y) in enumerate(spine[2:-3]):
        r = 1.0 + i * 0.09
        idd.ellipse(sc([(x - r * 1.3, y - r), (x + r * 1.3, y + r)]), fill=BONE, outline=BONED)
        if i % 2 == 0:
            idd.line(sc([(x, y - r), (x - 2, y - r - 5 - i * 0.3)]), fill=(250, 236, 230, 200), width=max(1, int(0.6 * S)))
            idd.line(sc([(x, y + r), (x - 2, y + r + 5 + i * 0.3)]), fill=(250, 236, 230, 200), width=max(1, int(0.6 * S)))
    idd.ellipse(sc([(150, 128), (162, 140)]), fill=HEART)                                                  # the heart, slow
    idd.ellipse(sc([(152, 130), (156, 133)]), fill=(240, 110, 120, 255))
    idd.polygon(sc([(110, 120), (126, 116), (128, 126), (112, 130)]), fill=(150, 150, 160, 255))            # a swallowed lead
    idd.line(sc(spline([(110, 125), (98, 132), (88, 128)], 6)), fill=(110, 90, 70, 220), width=max(1, int(0.8 * S)))
    im.alpha_composite(inside(inn, m))
    # the flesh over it, half see-through
    fl = new(); fdd = ImageDraw.Draw(fl); fdd.polygon(sc(body), fill=PK); fdd.polygon(sc(head), fill=PK)
    im.alpha_composite(outlined(fl, 1.0))
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.line(sc(top), fill=PKD, width=int(10 * S)); sd.line(sc(bot), fill=PKL, width=int(12 * S))
    sd.ellipse(sc([(hx - 18, hy - 32), (hx + 20, hy - 10)]), fill=PKL)
    im.alpha_composite(inside(sh.filter(ImageFilter.GaussianBlur(5 * S)), m))
    # the spine and heart again, faint, through the flesh
    inn2 = inn.copy(); inn2.putalpha(inn2.split()[3].point(lambda v: v * 55 // 100)); im.alpha_composite(inn2)
    d = ImageDraw.Draw(im)
    # the gelatinous sheen and soft folds
    for k in range(5):
        x = 150 + k * 6
        d.arc(sc([(x - 12, 96 + k), (x + 8, 140 - k)]), 200, 250, fill=(255, 236, 240, 160), width=max(1, int(0.8 * S)))
    d.line(sc(spline([(186, 132), (196, 136), (204, 130)], 6)), fill=OL, width=int(1.2 * S))               # the wide soft mouth
    d.ellipse(sc([(184, 108), (188.5, 112.5)]), fill=(20, 14, 20, 255), outline=OL)                         # the eye, a pinhead
    d.ellipse(sc([(185, 109), (186.2, 110.2)]), fill=(240, 240, 250, 255))
    d.chord(sc([(170, 138), (192, 150)]), 0, 180, fill=(250, 196, 206, 240), outline=OL)                    # the sucker disc under the chin
    d.arc(sc([(174, 140), (188, 147)]), 10, 170, fill=(200, 120, 140, 255), width=max(1, int(0.8 * S)))
    fan = [(156, 136)] + [(156 + 26 * math.cos(a), 136 + 26 * math.sin(a)) for a in [math.radians(v) for v in range(95, 156, 6)]]
    d.polygon(sc(fan), fill=FIN, outline=OL)                                                                # the near pectoral, a soft fan
    for a in range(98, 156, 9):
        r = math.radians(a)
        d.line(sc([(156, 136), (156 + 24 * math.cos(r), 136 + 24 * math.sin(r))]), fill=(214, 130, 150, 220), width=max(1, int(0.6 * S)))
    for _ in range(14):                                                    # the marine snow it lives in
        glowdot(im, rnd.uniform(6, 216), rnd.uniform(60, 170), 0.9, (240, 236, 230, 140), 0.6)
    return im


def sounder_top(rnd):
    L = 170
    fins = [[(112, 196), (98, 216), (112, 222), (126, 216)],                                                # the tail fringe's end
            [(90, 62)] + [(90 + 30 * math.cos(math.radians(a)), 62 + 30 * math.sin(math.radians(a))) for a in range(150, 221, 10)],
            [(134, 62)] + [(134 + 30 * math.cos(math.radians(a)), 62 + 30 * math.sin(math.radians(a))) for a in range(30, -41, -10)]]   # the pectorals, soft fans
    body = top_fish(L, [56, 58, 46, 30, 18, 10, 5], PK, PKD, fins, rnd)
    im = new()
    # the spine beads showing through from above
    inn = new(); idd = ImageDraw.Draw(inn)
    for k in range(22):
        y = 70 + k * 6.4; r = 2.6 - k * 0.08
        idd.ellipse(sc([(112 - r, y - r * 0.8), (112 + r, y + r * 0.8)]), fill=BONE, outline=BONED)
    idd.ellipse(sc([(106, 56), (118, 66)]), fill=HEART)
    im.alpha_composite(inn, (0, 0))
    im.alpha_composite(body, (0, 20 * S))
    inn.putalpha(inn.split()[3].point(lambda v: v * 50 // 100)); im.alpha_composite(inn)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        d.ellipse(sc([(112 + s * 18 - 1.8, 56), (112 + s * 18 + 1.8, 59.6)]), fill=(20, 14, 20, 255), outline=OL)
    # the fin fringe all down the tail, a soft frill either side
    for k in range(14):
        y = 120 + k * 6.6; w = 14 - k * 0.6
        d.line(sc([(112 - w, y), (112 - w - 5, y + 3)]), fill=(214, 130, 150, 170), width=max(1, int(0.8 * S)))
        d.line(sc([(112 + w, y), (112 + w + 5, y + 3)]), fill=(214, 130, 150, 170), width=max(1, int(0.8 * S)))
    return im


def lead_trophy():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse(sc([(30, 104), (98, 122)]), fill=(0, 0, 0, 120))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(28, 110), (58, 100), (100, 108), (70, 120)]), fill=(96, 70, 46, 255), outline=OL)          # the board it stands on
    # the tarred line coiled at its foot
    for k in range(4):
        d.ellipse(sc([(38 + k * 2, 102 - k * 2.2), (72 - k * 2, 114 - k * 2.2)]), outline=(52, 40, 28, 255), width=int(1.6 * S))
    # the lead: a tall bell, narrow at the top with an eye for the line, wide at the foot with the tallow cup
    bell = [(58, 20), (70, 20), (76, 96), (52, 96)]
    d.polygon(sc(bell), fill=LEAD, outline=OL)
    d.polygon(sc([(60, 22), (64, 22), (60, 94), (55, 94)]), fill=LEADL)
    d.polygon(sc([(70, 24), (72, 24), (75, 94), (72, 94)]), fill=LEADD)
    d.ellipse(sc([(52, 92), (76, 100)]), fill=LEADD, outline=OL)
    d.ellipse(sc([(56, 94), (72, 98)]), fill=(236, 220, 176, 255))                                              # the tallow
    d.ellipse(sc([(61, 94.6), (67, 97.4)]), outline=(214, 110, 130, 255), width=max(1, int(0.8 * S)))           # the sucker's print, pink
    d.ellipse(sc([(60, 10), (68, 22)]), outline=OL, width=int(1.6 * S))                                         # the eye
    d.line(sc(spline([(64, 10), (60, 4), (50, 8), (42, 30), (40, 70), (44, 100)], 10)), fill=(52, 40, 28, 255), width=int(1.4 * S))
    for k in range(5):                                                    # the shine, sucked clean
        glowdot(im, 61 + k * 0.6, 30 + k * 14, 1.2, (255, 255, 255, 160), 1)
    return im.resize((256, 256), Image.LANCZOS)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def aspic():
    rnd = random.Random(9322)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(8, 50), (122, 122)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(6, 46), (120, 118)]), fill=(232, 232, 238, 255), outline=OL)                                 # the plate
    d.ellipse(sc([(16, 54), (110, 110)]), outline=(200, 200, 212, 255), width=max(1, int(1 * S)))
    # the moulded jelly: a dome, a slice cut out of the front and laid down beside it
    jel = new(); jd = ImageDraw.Draw(jel)
    dome = [(20, 84)] + [(52 + 32 * math.cos(math.pi * (1 - t / 20)), 84 - 34 * math.sin(math.pi * t / 20)) for t in range(21)] + [(84, 84)]
    jd.polygon(sc(dome), fill=(246, 214, 200, 170))
    jd.ellipse(sc([(20, 78), (84, 92)]), fill=(240, 200, 190, 180))
    im.alpha_composite(jel)
    m = mask_of(dome)
    bits = new(); bd = ImageDraw.Draw(bits)                                                                    # what is set in it
    for _ in range(14):
        x, y = rnd.uniform(26, 78), rnd.uniform(56, 84)
        if rnd.random() < 0.5: bd.ellipse(sc([(x - 3, y - 1.4), (x + 3, y + 1.4)]), fill=(252, 240, 232, 230))
        else: bd.line(sc([(x, y), (x + 5, y - 1)]), fill=(230, 130, 150, 230), width=max(1, int(1.2 * S)))
    im.alpha_composite(inside(bits, m))
    d = ImageDraw.Draw(im)
    d.line(sc(dome[1:-1]), fill=(200, 140, 140, 255), width=max(1, int(1 * S)))
    d.arc(sc([(30, 56), (60, 96)]), 200, 260, fill=(255, 255, 255, 230), width=max(1, int(1.6 * S)))            # the sheen
    # two slices laid down in front, trembling
    for (sx, sy) in ((86, 88), (72, 100)):
        sl = new(); ImageDraw.Draw(sl).polygon(sc([(sx - 14, sy), (sx + 14, sy - 4), (sx + 16, sy + 4), (sx - 12, sy + 8)]), fill=(250, 214, 210, 225))
        im.alpha_composite(outlined(sl, 0.7))
        d = ImageDraw.Draw(im)
        for _ in range(4):
            x, y = sx + rnd.uniform(-9, 9), sy + rnd.uniform(0, 4)
            d.ellipse(sc([(x - 2, y - 0.8), (x + 2, y + 0.8)]), fill=(252, 240, 232, 240) if rnd.random() < 0.6 else (230, 130, 150, 240))
        d.line(sc([(sx - 10, sy + 1), (sx + 10, sy - 2)]), fill=(255, 255, 255, 220), width=max(1, int(0.8 * S)))
    for (x, y) in ((100, 66), (104, 72), (96, 74)):                                                             # cress
        d.ellipse(sc([(x - 3, y - 2), (x + 3, y + 2)]), fill=(110, 170, 80, 255), outline=OL)
    dsave(im, 'SignatureSounder')


def sashimi():
    rnd = random.Random(9323)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).rectangle(sc([(12, 40), (122, 116)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(10, 44), (116, 36), (120, 106), (14, 114)]), fill=(56, 62, 72, 255), outline=OL)            # the chilled slate
    for _ in range(26):
        x, y = rnd.uniform(16, 112), rnd.uniform(44, 106)
        d.line(sc([(x, y), (x + rnd.uniform(3, 8), y + rnd.uniform(-1, 1))]), fill=(70, 78, 90, 255), width=max(1, int(0.7 * S)))
    for _ in range(18):                                                    # frost on it
        x, y = rnd.uniform(16, 112), rnd.uniform(44, 106)
        d.ellipse(sc([(x - 0.7, y - 0.7), (x + 0.7, y + 0.7)]), fill=(220, 232, 240, 255))
    for k in range(5):                                                     # thick clear slices, the slate showing through
        cx, cy = 28 + k * 15, 76 - k * 1.4
        pts = blob(cx, cy, 9, 18, 30)
        sl = new(); ImageDraw.Draw(sl).polygon(sc(pts), fill=(252, 222, 230, 215))
        im.alpha_composite(outlined(sl, 0.7))
        d = ImageDraw.Draw(im)
        d.polygon(sc([(cx + (x - cx) * 0.9, cy + (y - cy) * 0.9) for (x, y) in pts][:8]), outline=(236, 150, 170, 255))  # the pink skin edge
        d.line(sc([(cx - 4, cy - 10), (cx - 2, cy + 6)]), fill=(255, 255, 255, 210), width=max(1, int(1 * S)))
    for _ in range(16):                                                    # salt
        x, y = rnd.uniform(20, 100), rnd.uniform(58, 94)
        d.rectangle(sc([(x, y), (x + 0.9, y + 0.9)]), fill=(255, 255, 255, 255))
    for (x, y, r) in ((104, 92, 4), (98, 98, 2.5), (108, 100, 2)):        # the oil
        d.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=(214, 176, 60, 220))
    dsave(im, 'SignatureSounderSashimi')


save_all('Fish_Pit_Sounder', sounder_side(random.Random(9320)), sounder_top(random.Random(9320)))
lead_trophy().save(os.path.join(T, 'Cesspit', 'PitSounderLead.png'))
aspic()
sashimi()
print('ok')
