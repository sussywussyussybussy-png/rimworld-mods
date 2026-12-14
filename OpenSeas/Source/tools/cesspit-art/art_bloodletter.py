# The Bloodletter (PitBloodletter.cs), the beating heart's leviathan: a leech the length of a barge, drawn mid-loop with
# its body arched up off the red floor between its two suckers, soft and ringed, olive-black with orange stripes down its
# back, a ruffled swimming frill along both flanks, its tail sucker as wide as a cart wheel and its head a smaller sucker
# opening on three white jaws in a Y. Its trophy, the three jaws on a brass stand (OS_PitBloodletterJaws); and its two
# dishes, bloodletter black pudding (thick fried slices of black pudding studded with oats and fat, a fried egg and apple
# sauce) and bloodletter carpaccio (overlapping paper-thin pale slices with lemon, oil, salt flakes and dark leaves).
#   python art_bloodletter.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_undertaker.py')).read()
exec(src[src.index("import sys"):src.index("def scars(")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

LB, LBD, LBL = (64, 70, 44, 255), (30, 32, 22, 255), (112, 116, 76, 255)
OR, ORD = (232, 130, 50, 255), (170, 80, 30, 255)
BELLY = (150, 120, 70, 255)
JAW = (244, 240, 230, 255)
REDM = (120, 20, 26, 255)


def lw(w): return max(1, int(w * S))


def leech_body(spine, ws, rnd):
    top, bot = tubei(spine, ws)
    body = poly(top, bot)
    im = new()
    # the swimming frill along both flanks, ruffled
    fr = new(); fd = ImageDraw.Draw(fr)
    for line, sg in ((top, -1), (bot, 1)):
        for i in range(2, len(line) - 3):
            x, y = line[i]; nx, ny = line[i + 1]
            h = 4 + 3 * math.sin(i * 1.7) ** 2
            fd.polygon(sc([(x, y), (x + (nx - x) * 0.5, y + sg * h), (nx, ny)]), fill=(90, 70, 50, 255))
    im.alpha_composite(outlined(fr, 0.7))
    b = new(); ImageDraw.Draw(b).polygon(sc(body), fill=LB); im.alpha_composite(outlined(b, 1.2))
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.line(sc(bot), fill=BELLY, width=int(9 * S)); sd.line(sc(top), fill=LBD, width=int(6 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(3 * S)), body))
    l = new(); ld = ImageDraw.Draw(l)
    mid = [((a[0] + c[0]) / 2, (a[1] + c[1]) / 2) for a, c in zip(top, bot)]
    for off in (-0.28, 0.28):                                                # the two orange stripes, broken into dashes
        line = [(m[0] + (a[0] - m[0]) * off * 2, m[1] + (a[1] - m[1]) * off * 2) for m, a in zip(mid, top)]
        for i in range(1, len(line) - 2, 2): ld.line(sc([line[i], line[i + 1]]), fill=OR, width=lw(3))
    for i in range(1, len(mid) - 1, 3): ld.ellipse(sc([(mid[i][0] - 1.8, mid[i][1] - 1.8), (mid[i][0] + 1.8, mid[i][1] + 1.8)]), fill=LBD)
    for i in range(1, len(top) - 1):                                         # the rings
        ld.line(sc([top[i], bot[i]]), fill=LBD, width=lw(0.9))
    for _ in range(60):
        i = rnd.randrange(1, len(mid) - 1)
        x, y = mid[i][0] + rnd.uniform(-6, 6), mid[i][1] + rnd.uniform(-6, 6)
        ld.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=LBL)
    im.alpha_composite(clip_to(l, body))
    return im, top, bot


def leech_side(rnd):
    # mid-loop: tail sucker on the floor at the left, the body arched high, the head sucker reaching down at the right
    spine = []
    for t in range(31):
        u = t / 30
        spine.append((24 + u * 176, 176 - math.sin(u * math.pi) ** 0.8 * 120))
    ws = [44, 34, 32, 32, 30, 28, 24, 20, 22]
    im, top, bot = leech_body(spine, ws, rnd)
    d = ImageDraw.Draw(im)
    tx, ty = spine[0]
    d.ellipse(sc([(tx - 26, ty - 4), (tx + 24, ty + 14)]), fill=(84, 66, 46, 255), outline=OL)              # the tail sucker, flat on the floor
    d.ellipse(sc([(tx - 18, ty - 1), (tx + 16, ty + 9)]), fill=REDM, outline=OL, width=lw(0.8))
    for k in range(10):
        a = k * 36
        d.line(sc([(tx - 1, ty + 4), (tx - 1 + 16 * math.cos(math.radians(a)), ty + 4 + 4.5 * math.sin(math.radians(a)))]), fill=(150, 40, 44, 255), width=lw(0.7))
    hx, hy = spine[-1]
    d.ellipse(sc([(hx - 16, hy - 6), (hx + 18, hy + 14)]), fill=(84, 66, 46, 255), outline=OL)              # the head sucker, open
    d.ellipse(sc([(hx - 11, hy - 2), (hx + 13, hy + 10)]), fill=REDM, outline=OL, width=lw(0.8))
    cx, cy = hx + 1, hy + 4
    for a in (90, 210, 330):                                                 # three white jaws in a Y
        ex, ey = cx + 8 * math.cos(math.radians(a)), cy + 4 * math.sin(math.radians(a))
        d.line(sc([(cx, cy), (ex, ey)]), fill=OL, width=lw(3.2))
        d.line(sc([(cx, cy), (ex, ey)]), fill=JAW, width=lw(2))
    for k in range(5):                                                       # little eyespots round the head
        x = hx - 18 + k * 4
        d.ellipse(sc([(x - 1, hy - 10 - k * 1.2), (x + 1, hy - 8 - k * 1.2)]), fill=(20, 14, 10, 255))
    # drips off the jaws
    for k in range(3):
        x = hx - 4 + k * 6
        d.ellipse(sc([(x - 1.6, hy + 16 + k * 3), (x + 1.6, hy + 20 + k * 3)]), fill=(170, 20, 30, 255))
    return im


def leech_top(rnd):
    cx = 112
    spine = [(cx + 16 * math.sin(t / 30 * math.pi * 2.0 + 0.4), 20 + t * 6.2) for t in range(31)]
    ws = [22, 26, 32, 36, 38, 38, 40, 46]
    im, top, bot = leech_body(spine, ws, rnd)
    d = ImageDraw.Draw(im)
    tx, ty = spine[-1]
    d.ellipse(sc([(tx - 26, ty - 14), (tx + 26, ty + 20)]), fill=(84, 66, 46, 255), outline=OL)
    d.ellipse(sc([(tx - 18, ty - 8), (tx + 18, ty + 14)]), fill=(60, 50, 36, 255))
    hx, hy = spine[0]
    d.ellipse(sc([(hx - 14, hy - 16), (hx + 14, hy + 8)]), fill=(84, 66, 46, 255), outline=OL)
    d.ellipse(sc([(hx - 9, hy - 11), (hx + 9, hy + 3)]), fill=REDM, outline=OL, width=lw(0.8))
    for a in (270, 30, 150):
        ex, ey = hx + 7 * math.cos(math.radians(a)), hy - 4 + 6 * math.sin(math.radians(a))
        d.line(sc([(hx, hy - 4), (ex, ey)]), fill=OL, width=lw(3)); d.line(sc([(hx, hy - 4), (ex, ey)]), fill=JAW, width=lw(1.8))
    for k in range(5):
        a = math.radians(200 + k * 35)
        d.ellipse(sc([(hx + 16 * math.cos(a) - 1, hy - 4 + 14 * math.sin(a) - 1), (hx + 16 * math.cos(a) + 1, hy - 4 + 14 * math.sin(a) + 1)]), fill=(20, 14, 10, 255))
    return im


def jaws_trophy():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse(sc([(24, 104), (104, 122)]), fill=(0, 0, 0, 120))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(30, 118), (98, 118), (92, 106), (36, 106)]), fill=(176, 136, 60, 255), outline=OL)       # the brass stand
    d.rectangle(sc([(56, 108), (72, 114)]), fill=(220, 190, 110, 255), outline=OL)                          # its plate
    d.rectangle(sc([(61, 64), (67, 106)]), fill=(176, 136, 60, 255), outline=OL)
    cx, cy = 64, 54
    for a in (270, 30, 150):                                                 # the three jaws, each a curved saw
        ca, sa = math.cos(math.radians(a)), math.sin(math.radians(a))
        nx, ny = -sa, ca
        L = 40
        pts = [(cx + nx * 6, cy + ny * 6), (cx + ca * L + nx * 3, cy + sa * L + ny * 3), (cx + ca * (L + 6), cy + sa * (L + 6)), (cx + ca * L - nx * 4, cy + sa * L - ny * 4), (cx - nx * 6, cy - ny * 6)]
        d.polygon(sc(pts), fill=JAW, outline=OL)
        for k in range(9):                                                   # the saw's teeth, on one edge
            t = 0.2 + k * 0.085
            bx, by = cx + ca * L * t + nx * (6 - 3 * t), cy + sa * L * t + ny * (6 - 3 * t)
            d.polygon(sc([(bx, by), (bx + nx * 3 + ca * 1.5, by + ny * 3 + sa * 1.5), (bx + ca * 3, by + sa * 3)]), fill=JAW, outline=OL)
        d.line(sc([(cx, cy), (cx + ca * L, cy + sa * L)]), fill=(200, 194, 180, 255), width=lw(1))
    d.ellipse(sc([(cx - 7, cy - 7), (cx + 7, cy + 7)]), fill=(176, 136, 60, 255), outline=OL)
    d.ellipse(sc([(cx - 3, cy - 3), (cx + 3, cy + 3)]), fill=(240, 210, 130, 255))
    return im.resize((256, 256), Image.LANCZOS)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def plate(im, box):
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(box[0] + 2, box[1] + 6), (box[2] + 2, box[3] + 6)]), fill=(20, 16, 14, 90))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([box[:2], box[2:]]), fill=(240, 238, 232, 255), outline=OL)
    d.ellipse(sc([(box[0] + 8, box[1] + 7), (box[2] - 8, box[3] - 7)]), outline=(210, 206, 196, 255), width=lw(1))
    return d


def pudding():
    rnd = random.Random(9342)
    im = dnew()
    d = plate(im, (6, 26, 122, 118))
    for k in range(3):                                                       # thick slices, fried crisp at the edge
        x, y = 34 + k * 20, 64 + (k % 2) * 6
        d.ellipse(sc([(x - 17, y - 15), (x + 17, y + 15)]), fill=(40, 16, 20, 255), outline=OL)
        d.ellipse(sc([(x - 15, y - 13), (x + 15, y + 13)]), outline=(90, 40, 30, 255), width=lw(1.6))
        for _ in range(26):
            px, py = x + rnd.uniform(-12, 12), y + rnd.uniform(-10, 10)
            if ((px - x) / 13) ** 2 + ((py - y) / 11) ** 2 > 1: continue
            d.ellipse(sc([(px - 1.2, py - 0.9), (px + 1.2, py + 0.9)]), fill=rnd.choice([(236, 224, 200, 255), (200, 180, 150, 255), (70, 30, 30, 255)]))
    # the fried egg
    egg = [(86, 74), (104, 70), (114, 84), (108, 100), (90, 104), (78, 94)]
    d.polygon(sc(spline(egg + [egg[0]], 6)), fill=(252, 250, 244, 255), outline=OL)
    d.ellipse(sc([(88, 80), (102, 94)]), fill=(250, 170, 30, 255), outline=OL)
    d.ellipse(sc([(91, 83), (95, 87)]), fill=(255, 220, 130, 255))
    # the apple sauce
    d.ellipse(sc([(40, 88), (64, 104)]), fill=(230, 200, 120, 255), outline=OL)
    d.ellipse(sc([(46, 91), (54, 96)]), fill=(246, 226, 160, 255))
    dsave(im, 'SignatureBloodletter')


def carpaccio():
    rnd = random.Random(9343)
    im = dnew()
    d = plate(im, (6, 22, 122, 118))
    cx, cy = 64, 70
    for ring, n in ((30, 11), (17, 7)):                                      # paper-thin slices, overlapping in rounds
        for k in range(n):
            a = k * 360 / n + ring
            x, y = cx + ring * math.cos(math.radians(a)), cy + ring * 0.82 * math.sin(math.radians(a))
            l = dnew(); ImageDraw.Draw(l).ellipse(sc([(x - 13, y - 10), (x + 13, y + 10)]), fill=(232, 176, 168, 200), outline=(150, 90, 90, 220))
            im.alpha_composite(l)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - 9, cy - 8), (cx + 9, cy + 8)]), fill=(228, 170, 162, 230), outline=(150, 90, 90, 220))
    for _ in range(16):                                                      # oil, and salt flakes
        x, y = rnd.uniform(36, 92), rnd.uniform(46, 94)
        d.ellipse(sc([(x - 1.6, y - 1.1), (x + 1.6, y + 1.1)]), fill=(230, 200, 80, 150))
    for _ in range(18):
        x, y = rnd.uniform(36, 92), rnd.uniform(46, 94)
        d.rectangle(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=(255, 255, 255, 255))
    for (x, y, a) in ((cx - 4, cy - 2, 20), (cx + 6, cy + 4, 140), (cx + 1, cy - 6, 260)):      # dark leaves
        ca, sa = math.cos(math.radians(a)), math.sin(math.radians(a))
        d.polygon(sc([(x, y), (x + ca * 6 - sa * 3, y + sa * 6 + ca * 3), (x + ca * 12, y + sa * 12), (x + ca * 6 + sa * 3, y + sa * 6 - ca * 3)]), fill=(50, 90, 40, 255), outline=OL)
    d.polygon(sc([(96, 94), (112, 86), (114, 100)]), fill=(250, 226, 80, 255), outline=OL)                    # a wedge of lemon
    d.line(sc([(98, 94), (112, 88)]), fill=(255, 250, 200, 255), width=lw(1))
    dsave(im, 'SignatureBloodletterCarpaccio')


save_all('Fish_Pit_Bloodletter', leech_side(random.Random(9340)), leech_top(random.Random(9340)))
jaws_trophy().save(os.path.join(T, 'Cesspit', 'PitBloodletterJaws.png'))
pudding()
carpaccio()
print('ok')
