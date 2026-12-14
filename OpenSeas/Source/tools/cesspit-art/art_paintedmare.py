# The Painted Mare (leviathan 45, the drowned fairground, 14 Dec): a seahorse as tall as the carousel is wide, painted
# like a carousel galloper: dappled white over its bony rings, a red and gold saddle-cloth with tassels down her flanks,
# a gilt mane that is her dorsal fin, a coronet, a glass eye, a bridle of brass rings round her snout, and in her curled
# tail one of the carousel's twisted brass poles. Also her head and mane on a brass pole in a turned base
# (OS_PitPaintedMareHead), and her two dishes: painted mare kabayaki (glazed grilled fillets over rice in a red and black
# lacquer box, sansho) and painted mare namerou (a chopped raw mound on a shiso leaf on a board, ginger, spring onion).
#   python art_paintedmare.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

WH, WHD, WHL = (240, 236, 226, 255), (190, 184, 172, 255), (255, 253, 246, 255)
RED, REDD = (196, 30, 36, 255), (130, 16, 22, 255)
GOLD, GOLDD, GOLDL = (226, 180, 60, 255), (160, 116, 30, 255), (255, 226, 130, 255)
BR, BRD, BRL = (196, 150, 70, 255), (130, 92, 36, 255), (246, 214, 140, 255)
GLASS = (60, 110, 160, 255)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def pole(d, x, y0, y1, w=5):
    d.rectangle(sc([(x - w, y0), (x + w, y1)]), fill=BR, outline=OL, width=lw(1.0))
    for y in range(int(y0), int(y1), 9):   # the twist
        d.line(sc([(x - w, y), (x + w, y + 6)]), fill=BRL, width=lw(1.6))
        d.line(sc([(x - w, y + 3), (x + w, y + 9)]), fill=BRD, width=lw(1.0))


def ribbon(spine, ws):
    top, bot = [], []
    n = len(spine)
    for i in range(n):
        x0, y0 = spine[max(0, i - 1)]; x1, y1 = spine[min(n - 1, i + 1)]
        a = math.atan2(y1 - y0, x1 - x0); w = ws[i]
        top.append((spine[i][0] + math.sin(a) * w, spine[i][1] - math.cos(a) * w))
        bot.append((spine[i][0] - math.sin(a) * w, spine[i][1] + math.cos(a) * w))
    return top, bot


def mare_body(im, spine, ws, rnd, saddle_from, saddle_to, mane_side):
    d = ImageDraw.Draw(im)
    top, bot = ribbon(spine, ws)
    body = top + bot[::-1]
    back = top if mane_side < 0 else bot
    # the gilt mane, her dorsal fin: strands out along the back, waving
    for i in (range(1, int(len(spine) * 0.62)) if mane_side != 0 else []):
        x, y = back[i]; cx, cy = spine[i]
        ux, uy = x - cx, y - cy; L = math.hypot(ux, uy) or 1; ux, uy = ux / L, uy / L
        for k in range(3):
            ln = 12 + 6 * math.sin(i * 0.7 + k) + k * 3
            px, py = x + ux * ln - uy * (k - 1) * 3, y + uy * ln + ux * (k - 1) * 3 + 4
            pts = spline([(x, y), (x + ux * ln * 0.5 + rnd.uniform(-2, 2), y + uy * ln * 0.5 + 2), (px, py)], 4)
            d.line(sc(pts), fill=OL, width=lw(3.2))
            d.line(sc(pts), fill=rnd.choice([GOLD, GOLDL, GOLD]), width=lw(2.0))
    out = outlined(layer_poly(body, WH), 1.0)
    soft(out, body, [([(min(p[0] for p in body), min(p[1] for p in body)), (max(p[0] for p in body), max(p[1] for p in body))], WHL[:3] + (90,))], 6)
    dp = new(); dd = ImageDraw.Draw(dp)   # the dapples
    for _ in range(40):
        i = rnd.randrange(len(spine)); x, y = spine[i]; r = rnd.uniform(2, 5)
        x += rnd.uniform(-ws[i], ws[i]); y += rnd.uniform(-ws[i], ws[i])
        dd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(170, 170, 176, 110))
    out.alpha_composite(clip_to(dp.filter(ImageFilter.GaussianBlur(1.2 * S)), body))
    rd = ImageDraw.Draw(out)
    for i in range(2, len(spine) - 1, 2):   # the bony rings
        rd.line(sc([top[i], bot[i]]), fill=WHD[:3] + (200,), width=lw(1.0))
    # the saddle-cloth: red, edged gold, over the chest and belly
    sd = new(); sdd = ImageDraw.Draw(sd)
    a, b = saddle_from, saddle_to
    cloth = [top[i] for i in range(a, b)] + [bot[i] for i in range(b - 1, a - 1, -1)]
    sdd.polygon(sc(cloth), fill=RED)
    sdd.line(sc([top[a], bot[a]]), fill=GOLD, width=lw(3.0))
    sdd.line(sc([top[b - 1], bot[b - 1]]), fill=GOLD, width=lw(3.0))
    for i in range(a, b):   # little gold diamonds down the middle
        if (i - a) % 2 == 0:
            x, y = spine[i]
            sdd.polygon(sc([(x, y - 3), (x + 3, y), (x, y + 3), (x - 3, y)]), fill=GOLDL)
    out.alpha_composite(clip_to(sd, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    front = bot if mane_side < 0 else top
    for i in (range(a, b, 2) if mane_side != 0 else []):   # tassels hanging off the cloth's lower edge
        x, y = front[i]
        d.line(sc([(x, y), (x + 1, y + 6)]), fill=GOLDD, width=lw(1.0))
        d.ellipse(sc([(x - 1.6, y + 5), (x + 2.4, y + 9)]), fill=GOLD, outline=OL)
    return top, bot


def head(im, hx, hy, ang, s, rnd, flip=False):
    # the head: a skull with a long snout tube to 'ang', a coronet, a glass eye, a bridle of brass rings
    d = ImageDraw.Draw(im)
    ca, sa = math.cos(ang), math.sin(ang)
    P = lambda u, v: (hx + s * (u * ca - v * sa), hy + s * (u * sa + v * ca))
    skull = [P(-14, -6), P(-6, -14), P(8, -12), P(16, -6), P(40, -4), P(44, -6), P(46, 0), P(44, 6), P(40, 4), P(16, 7), P(4, 14), P(-10, 10), P(-16, 2)]
    skull = spline(skull + skull[:1], 5)
    out = outlined(layer_poly(skull, WH), 1.0)
    q0, q1 = P(-10, -14), P(14, 0)
    soft(out, skull, [([(min(q0[0], q1[0]), min(q0[1], q1[1])), (max(q0[0], q1[0]), max(q0[1], q1[1]))], WHL[:3] + (140,))], 4)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for k in range(5):   # the coronet, gilt
        bx, by = P(-8 + k * 4, -12 - (2 if k == 2 else 0))
        tx, ty = P(-10 + k * 5, -22 - (5 if k == 2 else 0))
        d.polygon(sc([(bx - 2 * s, by), (tx, ty), (bx + 2 * s, by)]), fill=GOLD, outline=OL)
    # bridle: a strap round the snout and over the cheek, brass rings
    d.line(sc([P(28, -5), P(28, 5)]), fill=REDD, width=lw(2.4 * s))
    d.line(sc([P(28, 0), P(4, 6)]), fill=REDD, width=lw(2.0 * s))
    for u, v in ((28, -6), (28, 6), (4, 7)):
        x, y = P(u, v); r = 2.6 * s
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), outline=OL, width=lw(2.6))
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), outline=BRL, width=lw(1.4))
    ex, ey = P(2, -3)
    eye(d, ex, ey, 5.2 * s, iris=GLASS)
    d.ellipse(sc([(ex - 1.8 * s, ey - 2.8 * s), (ex - 0.2 * s, ey - 1.2 * s)]), fill=(255, 255, 255, 255))
    gx, gy = P(-4, 8)   # a gilt cheek flourish, the carousel painter's
    d.arc(sc([(gx - 6 * s, gy - 4 * s), (gx + 6 * s, gy + 4 * s)]), 200 + math.degrees(ang), 340 + math.degrees(ang), fill=GOLD, width=lw(1.4))


def curl(d, cx, cy, r0, w0, rnd, front=True):
    # the tail curling round the pole: the half in front
    pts = []
    for k in range(26):
        t = k / 25
        a = math.radians(-100 + 330 * t)
        r = r0 * (1 - 0.55 * t)
        pts.append((cx + math.cos(a) * r, cy + math.sin(a) * r * 0.8))
    ws = [w0 * (1 - 0.7 * k / 25) for k in range(26)]
    top, bot = ribbon(pts, ws)
    seg = top + bot[::-1]
    d.polygon(sc(seg), fill=WH, outline=OL)
    for i in range(2, 25, 2): d.line(sc([top[i], bot[i]]), fill=WHD, width=lw(0.9))


def mare_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    px = 66
    pole(d, px, 0, 224)
    spine = [(122, 66), (112, 80), (104, 96), (104, 114), (110, 132), (114, 150), (108, 166), (96, 178), (84, 186), (74, 190)]
    spine = spline(spine, 3)
    n = len(spine)
    ws = [10 + 14 * math.sin(min(1, i / (n * 0.55)) * math.pi * 0.95) ** 0.8 if i < n * 0.55 else max(4, 22 * (1 - (i - n * 0.55) / (n * 0.45)) + 3) for i in range(n)]
    ws[0] = 11
    # the dorsal fin, a gilt fan at the back of the belly
    fan(d, 86, 128, 130, 230, 20, GOLDL[:3] + (220,), GOLDD, 7)
    mare_body(im, spine, ws, rnd, int(n * 0.2), int(n * 0.52), 1)
    d = ImageDraw.Draw(im)
    curl(d, px, 196, 16, 6, rnd)
    head(im, 124, 52, math.radians(28), 1.25, rnd)
    # a pectoral fin, a little gilt flutter behind the head
    fan(d, 118, 84, -40, 30, 10, GOLDL[:3] + (200,), GOLDD, 6)
    return im


def mare_top(rnd):
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    # pole seen end on, below, with the tail round it
    d.ellipse(sc([(cx - 9, 186), (cx + 9, 204)]), fill=BR, outline=OL)
    d.ellipse(sc([(cx - 4, 191), (cx + 4, 199)]), fill=BRL)
    spine = [(cx, 46 + t * 6.0) for t in range(25)]
    n = len(spine)
    ws = [12, 16, 18, 20, 22, 23, 24, 24, 23, 22, 20, 18, 16, 14, 12, 11, 10, 9, 8, 7, 7, 6, 6, 5, 5]
    mare_body(im, spine, ws, rnd, 4, 13, 0)
    d = ImageDraw.Draw(im)
    d.arc(sc([(cx - 14, 180), (cx + 14, 208)]), 160, 380, fill=OL, width=lw(8))
    d.arc(sc([(cx - 14, 180), (cx + 14, 208)]), 160, 380, fill=WH, width=lw(6))
    # mane down the middle of the back, gilt, over the cloth
    for i in range(1, 15):
        x, y = spine[i]
        for k in (-1, 1):
            d.line(sc([(x, y), (x + k * 5, y + 7)]), fill=OL, width=lw(3.0))
            d.line(sc([(x, y), (x + k * 5, y + 7)]), fill=GOLD, width=lw(1.8))
    head(im, cx, 40, -math.pi / 2, 1.1, rnd)
    for s in (-1, 1): fan(d, cx + s * 20, 64, min(-90 + s * 70, -90 + s * 130), max(-90 + s * 70, -90 + s * 130), 12, GOLDL[:3] + (200,), GOLDD, 6)
    return im


def head_trophy():
    rnd = random.Random(4505)
    big = Image.new('RGBA', (224 * S, 224 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(big)
    # a turned wooden base
    d.ellipse(sc([(52, 196), (172, 218)]), fill=(70, 40, 22, 255), outline=OL)
    d.rectangle(sc([(62, 186), (162, 206)]), fill=(110, 66, 36, 255), outline=OL)
    d.ellipse(sc([(62, 178), (162, 196)]), fill=(140, 90, 50, 255), outline=OL)
    pole(d, 112, 30, 188, 6)
    d.ellipse(sc([(104, 22), (120, 36)]), fill=GOLD, outline=OL)
    # the neck and the head on the pole, mane flying
    spine = spline([(124, 78), (114, 96), (110, 116), (114, 132)], 4)
    ws = [14, 16, 18, 18, 17, 16, 15, 14, 13, 12][:len(spine)] + [12] * max(0, len(spine) - 10)
    mare_body(big, spine, ws, rnd, 2, min(len(spine) - 1, 8), 1)
    head(big, 126, 64, math.radians(24), 1.6, rnd)
    im = big.resize((128 * S, 128 * S), Image.LANCZOS)
    return im.resize((256, 256), Image.LANCZOS)


def kabayaki():
    rnd = random.Random(4503)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).rectangle(sc([(12, 20), (122, 122)]), fill=(20, 14, 12, 120))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.rectangle(sc([(8, 14), (120, 116)]), fill=(26, 18, 18, 255), outline=OL, width=lw(1.6))   # the lacquer box, black outside
    d.rectangle(sc([(14, 20), (114, 110)]), fill=(160, 24, 28, 255), outline=(90, 12, 16, 255), width=lw(1.0))   # red inside
    d.rectangle(sc([(18, 24), (110, 106)]), fill=(246, 244, 236, 255))   # rice
    for _ in range(260):
        x, y = rnd.uniform(19, 109), rnd.uniform(25, 105)
        d.ellipse(sc([(x - 1.4, y - 0.8), (x + 1.4, y + 0.8)]), fill=rnd.choice([(255, 255, 250, 255), (226, 222, 210, 255)]))
    for k in range(3):   # the glazed fillets, grill-barred
        y0 = 30 + k * 25
        pts = [(22, y0 + 2), (106, y0), (108, y0 + 18), (24, y0 + 21)]
        d.polygon(sc(pts), fill=(120, 58, 24, 255), outline=OL)
        d.polygon(sc([(26, y0 + 4), (104, y0 + 2), (104, y0 + 8), (26, y0 + 10)]), fill=(176, 96, 40, 255))
        for gx in range(30, 104, 12):
            d.line(sc([(gx, y0 + 2), (gx + 6, y0 + 19)]), fill=(40, 18, 8, 255), width=lw(2.2))
        d.line(sc([(30, y0 + 5), (96, y0 + 3)]), fill=(255, 210, 140, 160), width=lw(1.4))   # the glaze's shine
    for _ in range(30):   # sansho
        x, y = rnd.uniform(24, 104), rnd.uniform(30, 100)
        d.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=(70, 110, 40, 255))
    return dsave(im, 'SignaturePaintedMare')


def namerou():
    rnd = random.Random(4504)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).rectangle(sc([(10, 26), (124, 118)]), fill=(20, 14, 10, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.rectangle(sc([(6, 22), (122, 112)]), fill=(200, 160, 110, 255), outline=OL, width=lw(1.6))   # the board
    for y in range(28, 110, 7): d.line(sc([(8, y), (120, y + rnd.uniform(-2, 2))]), fill=(176, 136, 90, 255), width=lw(0.8))
    leaf = blob(60, 66, 38, 28, 40, lambda a: 1 + 0.08 * math.sin(a * 9))
    d.polygon(sc(leaf), fill=(60, 120, 50, 255), outline=OL)   # the shiso leaf
    d.line(sc([(24, 66), (96, 66)]), fill=(90, 150, 70, 255), width=lw(1.0))
    for k in range(-3, 4): d.line(sc([(60 + k * 9, 66), (60 + k * 9 + 8, 66 - 18 + abs(k) * 2)]), fill=(90, 150, 70, 255), width=lw(0.7))
    mound = blob(60, 64, 26, 19, 30, lambda a: 1 + 0.1 * math.sin(a * 6))
    d.polygon(sc(mound), fill=(214, 130, 116, 255), outline=OL)   # the chopped raw flesh with miso through it
    for _ in range(120):
        x, y = rnd.uniform(38, 82), rnd.uniform(48, 80)
        if (x - 60) ** 2 / 26 ** 2 + (y - 64) ** 2 / 19 ** 2 > 0.85: continue
        d.ellipse(sc([(x - 1.4, y - 1), (x + 1.4, y + 1)]), fill=rnd.choice([(236, 160, 146, 255), (170, 96, 80, 255), (196, 140, 80, 255), (120, 170, 80, 255)]))
    d.polygon(sc(blob(100, 92, 9, 6, 16)), fill=(250, 200, 190, 255), outline=OL)   # pickled ginger
    for k in range(6):   # spring onion rings
        x, y = 92 + k * 4, 38 + (k % 2) * 4
        d.ellipse(sc([(x - 2.4, y - 2.4), (x + 2.4, y + 2.4)]), outline=(110, 170, 60, 255), width=lw(1.2))
    return dsave(im, 'SignaturePaintedMareNamerou')


save_all('Fish_Pit_PaintedMare', mare_side(random.Random(4501)), mare_top(random.Random(4502)))
head_trophy().save(os.path.join(T, 'Cesspit', 'PitPaintedMareHead.png'))
kabayaki()
namerou()
print('ok')
