# Return to Sender (leviathan 55, the sea's post office, 14 Dec): a gulper eel the length of the hall, a black whip of a
# body and a head that is nothing but mouth, the lower jaw a loose black pouch like a postman's sack, stuffed with
# letters that came back, envelopes showing at the gape; a tiny eye at the tip of the snout; at the end of its tail a
# red light like the lamp over a post office door. East: from the side, the jaw half open and the pouch sagging, the
# body curling back and up in a loop to the tail light. North: from above, the wide triangular head with the pouch
# bulging out both sides, the body an S down to the tail light. Also its trophy, the tail light hung from the scrolled
# brass bracket of a post office lamp (OS_PitReturnToSenderLamp), and its two dishes: return to sender kabayaki (glazed
# eel on rice in a black lacquer box) and return to sender usuzukuri (see-through slices fanned like envelopes).
#   python art_returntosender.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

BLK, BLKL, BLKD = (44, 46, 58, 255), (84, 88, 108, 255), (24, 24, 32, 255)
GAPE = (110, 30, 40, 255)
PAPER, PAPERD = (240, 232, 206, 255), (180, 168, 140, 255)
STAMP = (196, 40, 40, 255)
RED = (255, 70, 60)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def redglow(size, pts, r):
    g = Image.new('RGBA', (size * S, size * S), (0, 0, 0, 0))
    gd = ImageDraw.Draw(g)
    for x, y in pts:
        gd.ellipse(sc([(x - r * 2.8, y - r * 2.8), (x + r * 2.8, y + r * 2.8)]), fill=RED + (130,))
    g = g.filter(ImageFilter.GaussianBlur(r * 0.9 * S))
    gd = ImageDraw.Draw(g)
    for x, y in pts:
        gd.ellipse(sc([(x - r * 0.9, y - r * 0.9), (x + r * 0.9, y + r * 0.9)]), fill=(255, 150, 140, 255))
        gd.ellipse(sc([(x - r * 0.4, y - r * 0.6), (x, y - r * 0.2)]), fill=(255, 240, 236, 255))
    return g


def whip(d, pts, w0, w1, col=BLK, hi=BLKL):
    n = len(pts)
    for k in range(n - 1):
        t = k / float(n - 1)
        w = w0 + (w1 - w0) * t
        d.line(sc([pts[k], pts[k + 1]]), fill=OL, width=lw(w + 2.2))
    for k in range(n - 1):
        t = k / float(n - 1)
        w = w0 + (w1 - w0) * t
        d.line(sc([pts[k], pts[k + 1]]), fill=col, width=lw(w))
        d.line(sc([(pts[k][0], pts[k][1] - w * 0.25), (pts[k + 1][0], pts[k + 1][1] - w * 0.25)]), fill=hi, width=lw(max(0.8, w * 0.2)))
    for k in range(0, n - 1):
        x, y = pts[k]
        t = k / float(n - 1)
        r = (w0 + (w1 - w0) * t) / 2 + 0.6
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col)


def envelope(d, x, y, w, h, a, rnd):
    c, s_ = math.cos(a), math.sin(a)
    def P(u, v): return (x + u * c - v * s_, y + u * s_ + v * c)
    d.polygon(sc([P(-w, -h), P(w, -h), P(w, h), P(-w, h)]), fill=PAPER, outline=OL)
    d.line(sc([P(-w, -h), P(0, h * 0.2), P(w, -h)]), fill=PAPERD, width=lw(0.9))
    d.polygon(sc([P(w * 0.45, -h * 0.85), P(w * 0.9, -h * 0.85), P(w * 0.9, -h * 0.25), P(w * 0.45, -h * 0.25)]), fill=STAMP)


def east_view():
    rnd = random.Random(5501)
    im = new(); d = ImageDraw.Draw(im)
    # the body: a whip curling back from the head, round and up in a loop, to the tail light
    body = spline([(118, 112), (90, 120), (62, 118), (36, 102), (28, 76), (44, 56), (72, 54), (88, 70), (80, 88), (62, 86)], 14)
    whip(d, body, 15, 2.2)
    # a low fringe of fin along the back of the whip
    for k in range(2, len(body) - 6, 3):
        x, y = body[k]; x2, y2 = body[k + 1]
        a = math.atan2(y2 - y, x2 - x) - math.pi / 2
        w = 15 - 12.8 * k / float(len(body))
        d.line(sc([(x + math.cos(a) * w * 0.45, y + math.sin(a) * w * 0.45), (x + math.cos(a) * (w * 0.45 + 4), y + math.sin(a) * (w * 0.45 + 4))]), fill=BLKD, width=lw(1.2))
    tx, ty = body[-1]
    # the lower jaw: the pouch, a great sagging black sack from the hinge to the jaw tip
    hinge = (116, 108)
    pouch = spline([hinge, (126, 140), (150, 168), (176, 164), (196, 136), (206, 108)], 16)
    top = [(206, 108), (180, 112), (150, 114), (126, 112), hinge]
    d.polygon(sc(pouch + top), fill=BLK, outline=OL)
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.ellipse(sc([(130, 120), (192, 160)]), fill=BLKL)
    sh = sh.filter(ImageFilter.GaussianBlur(9 * S))
    m = new(); ImageDraw.Draw(m).polygon(sc(pouch + top), fill=(255, 255, 255, 255))
    sh.putalpha(ImageChops.multiply(sh.split()[3], m.split()[3]))
    im.alpha_composite(sh)
    d = ImageDraw.Draw(im)
    # folds in the pouch skin
    for k in range(4):
        x0 = 132 + k * 16
        d.arc(sc([(x0 - 10, 118 + k * 2), (x0 + 12, 160 - abs(k - 1.5) * 4)]), 30, 150, fill=BLKD, width=lw(1.2))
    # a red post mark stamped on the sack, faded
    d.ellipse(sc([(148, 134), (170, 152)]), outline=(170, 50, 50, 255), width=lw(1.4))
    for k in range(3): d.line(sc([(172, 138 + k * 5), (186, 137 + k * 5)]), fill=(170, 50, 50, 255), width=lw(1.1))
    # the gape: open a little, dark red, letters showing between the jaws
    d.polygon(sc([hinge, (206, 100), (206, 108), (150, 114), (126, 112)]), fill=GAPE, outline=OL)
    envelope(d, 158, 108, 9, 6, -0.32, rnd)
    envelope(d, 178, 104, 8, 5.4, 0.18, rnd)
    envelope(d, 140, 110, 7, 4.8, -0.6, rnd)
    # the upper jaw: long and thin as a beak, from the head out to the snout, with fine teeth
    up = [(108, 96), (150, 92), (208, 94), (212, 100), (150, 102), (114, 108)]
    d.polygon(sc(up), fill=BLK, outline=OL)
    d.line(sc([(118, 97), (204, 95)]), fill=BLKL, width=lw(1.4))
    for k in range(12):
        x = 124 + k * 7
        d.polygon(sc([(x - 1, 101.5), (x, 105), (x + 1, 101.5)]), fill=(232, 228, 214, 255))
    # the head behind the hinge, and its gill slit
    d.ellipse(sc([(96, 92), (126, 120)]), fill=BLK, outline=OL)
    d.arc(sc([(100, 98), (116, 118)]), 300, 60, fill=BLKD, width=lw(1.6))
    d.line(sc([(102, 96), (120, 96)]), fill=BLKL, width=lw(1.2))
    # the eye: tiny, right at the tip of the snout
    eye(d, 202, 92, 2.6, (40, 40, 60, 255))
    # the tail light: a little bulb at the end of the whip
    d.ellipse(sc([(tx - 4, ty - 4), (tx + 4, ty + 4)]), fill=RED + (255,), outline=OL)
    return im, [(tx, ty)]


def north_view():
    rnd = random.Random(5502)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    body = spline([(cx, 90), (cx + 14, 120), (cx - 10, 150), (cx - 16, 178), (cx + 6, 200), (cx + 22, 206)], 14)
    whip(d, body, 15, 2.2)
    tx, ty = body[-1]
    # the head from above: a wide triangle of jaw, the pouch bulging out both sides
    pouch = spline([(cx, 96), (cx - 30, 84), (cx - 46, 56), (cx - 30, 26), (cx, 12), (cx + 30, 26), (cx + 46, 56), (cx + 30, 84), (cx, 96)], 18)
    d.polygon(sc(pouch), fill=BLK, outline=OL)
    sh = new(); sd = ImageDraw.Draw(sh)
    sd.ellipse(sc([(cx - 36, 34), (cx - 4, 80)]), fill=BLKL); sd.ellipse(sc([(cx + 6, 34), (cx + 38, 80)]), fill=BLKL)
    sh = sh.filter(ImageFilter.GaussianBlur(7 * S))
    m = new(); ImageDraw.Draw(m).polygon(sc(pouch), fill=(255, 255, 255, 255))
    sh.putalpha(ImageChops.multiply(sh.split()[3], m.split()[3]))
    im.alpha_composite(sh)
    d = ImageDraw.Draw(im)
    # the upper jaw down the middle like a keel, the gape either side showing letters
    d.polygon(sc([(cx - 9, 86), (cx - 4, 14), (cx + 4, 14), (cx + 9, 86)]), fill=GAPE, outline=OL)
    envelope(d, cx, 54, 7, 5, 1.45, rnd)
    envelope(d, cx - 1, 34, 6, 4.4, 1.7, rnd)
    d.polygon(sc([(cx - 4, 92), (cx - 2.5, 10), (cx + 2.5, 10), (cx + 4, 92)]), fill=BLK, outline=OL)
    d.line(sc([(cx, 88), (cx, 14)]), fill=BLKL, width=lw(1.2))
    for k in range(5):
        y = 40 + k * 8
        d.arc(sc([(cx - 40 + k * 3, y - 10), (cx - 12, y + 14)]), 100, 200, fill=BLKD, width=lw(1.1))
        d.arc(sc([(cx + 12, y - 10), (cx + 40 - k * 3, y + 14)]), 340, 80, fill=BLKD, width=lw(1.1))
    # the eyes at the tip of the snout
    eye(d, cx - 4, 16, 2.2, (40, 40, 60, 255)); eye(d, cx + 4, 16, 2.2, (40, 40, 60, 255))
    d.ellipse(sc([(tx - 4, ty - 4), (tx + 4, ty + 4)]), fill=RED + (255,), outline=OL)
    return im, [(tx, ty)]


def lamp_trophy():
    big = new(); d = ImageDraw.Draw(big)
    sh = new(); ImageDraw.Draw(sh).ellipse(sc([(64, 186), (160, 204)]), fill=(20, 14, 10, 110))
    big.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(big)
    BR, BRD = (206, 160, 70, 255), (150, 110, 40, 255)
    # a brass post office lamp bracket: a foot, an upright, and a scrolled arm out over the top
    d.polygon(sc([(70, 196), (118, 196), (110, 184), (78, 184)]), fill=BR, outline=OL)
    d.rectangle(sc([(89, 60), (99, 186)]), fill=BR, outline=OL)
    d.line(sc([(92, 64), (92, 182)]), fill=(240, 210, 130, 255), width=lw(1.4))
    arm = spline([(94, 64), (110, 50), (140, 46), (164, 54), (172, 70)], 10)
    d.line(sc(arm), fill=OL, width=lw(7)); d.line(sc(arm), fill=BR, width=lw(4.6))
    sc_ = spline([(110, 50), (106, 66), (116, 74), (124, 66), (118, 60)], 10)
    d.line(sc(sc_), fill=OL, width=lw(4.4)); d.line(sc(sc_), fill=BRD, width=lw(2.4))
    # a little sign plate on the upright: POST
    d.rectangle(sc([(80, 104), (108, 120)]), fill=(150, 30, 30, 255), outline=OL)
    for k in range(4): d.rectangle(sc([(84 + k * 6, 109), (87 + k * 6, 115)]), fill=(240, 220, 150, 255))
    # the tail tip, black, hanging from the arm's end, and the red light at its end
    tail = spline([(172, 70), (176, 90), (168, 112), (172, 128)], 10)
    whip(d, tail, 6, 3)
    bx, by = 172, 136
    d.ellipse(sc([(bx - 10, by - 10), (bx + 10, by + 10)]), fill=RED + (255,), outline=OL)
    out = outlined(big, 0.6)
    out.alpha_composite(redglow(224, [(bx, by)], 10))
    return fit(out, 8).resize((256, 256), Image.LANCZOS)


def kabayaki_dish():
    rnd = random.Random(5503)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).rectangle(sc([(10, 30), (124, 120)]), fill=(20, 14, 10, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    # the lacquer box: black outside, red inside, like a parcel
    d.rounded_rectangle(sc([(8, 22), (120, 112)]), radius=5 * S, fill=(24, 22, 26, 255), outline=OL, width=lw(1.4))
    d.rounded_rectangle(sc([(14, 28), (114, 106)]), radius=3 * S, fill=(160, 30, 30, 255), outline=OL)
    # rice
    d.rectangle(sc([(18, 32), (110, 102)]), fill=(246, 244, 236, 255))
    for _ in range(60):
        x, y = rnd.uniform(20, 108), rnd.uniform(34, 100)
        d.ellipse(sc([(x - 1.4, y - 0.8), (x + 1.4, y + 0.8)]), fill=(226, 224, 214, 255))
    # the glazed fillets, three, side by side, with grill marks
    for k in range(3):
        y0 = 38 + k * 21
        pts = [(22, y0 + 2), (106, y0), (108, y0 + 16), (24, y0 + 18)]
        d.polygon(sc(pts), fill=(150, 78, 30, 255), outline=OL)
        d.line(sc([(26, y0 + 5), (104, y0 + 3)]), fill=(220, 150, 80, 255), width=lw(2.2))
        for j in range(6):
            x = 32 + j * 13
            d.line(sc([(x, y0 + 3), (x - 5, y0 + 16)]), fill=(70, 34, 14, 255), width=lw(1.6))
        d.line(sc([(24, y0 + 16), (106, y0 + 14)]), fill=(110, 56, 22, 255), width=lw(1.4))
    # sansho pepper and a sprig of kinome
    for _ in range(20):
        x, y = rnd.uniform(26, 102), rnd.uniform(40, 98)
        d.ellipse(sc([(x - 0.7, y - 0.7), (x + 0.7, y + 0.7)]), fill=(90, 110, 50, 255))
    for k in range(5):
        a = -1.2 + k * 0.6
        d.ellipse(sc([(96 + math.cos(a) * 5 - 3, 44 + math.sin(a) * 5 - 2), (96 + math.cos(a) * 5 + 3, 44 + math.sin(a) * 5 + 2)]), fill=(120, 190, 70, 255), outline=(60, 110, 40, 255))
    return dsave(im, 'SignatureReturnToSender')


def usu_dish():
    rnd = random.Random(5504)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(8, 18), (124, 126)]), fill=(20, 14, 10, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(6, 10), (122, 120)]), fill=(30, 40, 66, 255), outline=OL, width=lw(1.4))
    # a pattern on the plate, to show through the slices
    for k in range(10):
        a = k * math.pi / 5
        d.line(sc([(64 + math.cos(a) * 14, 65 + math.sin(a) * 14), (64 + math.cos(a) * 52, 65 + math.sin(a) * 50)]), fill=(70, 90, 140, 255), width=lw(1.0))
    d.ellipse(sc([(22, 22), (106, 108)]), outline=(70, 90, 140, 255), width=lw(1.0))
    # the slices: so thin the plate shows through, fanned round like envelopes
    sl = dnew(); s2 = ImageDraw.Draw(sl)
    for k in range(16):
        a = k * math.pi * 2 / 16
        c, s_ = math.cos(a), math.sin(a)
        def P(u, v): return (64 + u * c - v * s_, 65 + u * s_ + v * c)
        s2.polygon(sc([P(18, -5), P(50, -9), P(52, 3), P(20, 6)]), fill=(232, 228, 236, 120), outline=(200, 196, 214, 200))
        s2.line(sc([P(22, 0), P(48, -1)]), fill=(250, 250, 255, 160), width=lw(0.8))
    im.alpha_composite(sl)
    d = ImageDraw.Draw(im)
    # the shiso leaf folded like a letter, in the middle, and a little cone of momiji oroshi
    d.polygon(sc([(52, 56), (76, 56), (76, 74), (52, 74)]), fill=(70, 150, 70, 255), outline=OL)
    d.line(sc([(52, 56), (64, 66), (76, 56)]), fill=(40, 100, 40, 255), width=lw(1.0))
    d.polygon(sc([(58, 82), (70, 82), (64, 72)]), fill=(236, 120, 90, 255), outline=OL)
    # ponzu
    d.ellipse(sc([(90, 92), (116, 112)]), fill=(230, 226, 214, 255), outline=OL)
    d.ellipse(sc([(94, 96), (112, 108)]), fill=(150, 90, 40, 255))
    return dsave(im, 'SignatureReturnToSenderUsu')


if __name__ == '__main__' or True:
    ei, et = east_view()
    ni, nt = north_view()
    e = outlined(ei, 0.6); e.alpha_composite(redglow(224, et, 4))
    n = outlined(ni, 0.6); n.alpha_composite(redglow(224, nt, 4))
    save_all('Fish_Pit_ReturnToSender', e, n)
    lamp_trophy().save(os.path.join(T, 'Cesspit', 'PitReturnToSenderLamp.png'))
    kabayaki_dish(); usu_dish()
