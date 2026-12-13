# Round 268 of the perfect cesspit: the lava cooks' fish-smoking racks over the hot cracks, three ways (Graphic_Random). 1x1.
#   SmokeRack/SmokeRackA.png  two forked sticks and a crosspole over a glowing crack, four split fish hung on it, smoke rising.
#   SmokeRack/SmokeRackB.png  a low frame of three poles, fish laid across it flat, a bundle of sticks to feed it beside.
#   SmokeRack/SmokeRackC.png  a tall tripod with eels hung from the top, a basket of fish waiting at its foot.
#   python art_smokerack.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math
from PIL import Image, ImageDraw, ImageFilter

D = os.path.join(sys.argv[1], 'SmokeRack')
S = 4
OL = (24, 18, 16, 255)
STICK, STICK2 = (128, 92, 58, 255), (92, 64, 40, 255)
FISH, FISH2, FISH3 = (204, 140, 72, 255), (160, 98, 48, 255), (236, 196, 130, 255)
EEL, EEL2 = (66, 70, 56, 255), (186, 176, 130, 255)
CRACK, CRACK2 = (255, 128, 40, 255), (255, 214, 120, 255)
SMOKE = (210, 206, 200, 110)
WICKER, WICKER2 = (186, 150, 92, 255), (140, 108, 62, 255)
SHADOW = (10, 8, 8, 80)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def crack(im, pts, w=3):
    glow = Image.new('RGBA', im.size, (0, 0, 0, 0))
    g = ImageDraw.Draw(glow)
    g.line(sc(pts), fill=(255, 140, 50, 150), width=int(w * 4 * S))
    im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(4 * S)))
    d = ImageDraw.Draw(im)
    d.line(sc(pts), fill=OL, width=int((w + 2) * S))
    d.line(sc(pts), fill=CRACK, width=int(w * S))
    d.line(sc(pts), fill=CRACK2, width=int(w * 0.4 * S))
    return d


def smoke(im, x, y, h=30):
    sm = Image.new('RGBA', im.size, (0, 0, 0, 0))
    g = ImageDraw.Draw(sm)
    for k in range(5):
        t = k / 4.0
        cx, cy = x + math.sin(t * 3) * 5, y - t * h
        r = 4 + t * 5
        g.ellipse(sc([(cx - r, cy - r * 0.8), (cx + r, cy + r * 0.8)]), fill=SMOKE)
    im.alpha_composite(sm.filter(ImageFilter.GaussianBlur(2 * S)))
    return ImageDraw.Draw(im)


def stick(d, x0, y0, x1, y1, w=3.4):
    d.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=int((w + 2.2) * S))
    d.line(sc([(x0, y0), (x1, y1)]), fill=STICK, width=int(w * S))


def fork(d, x, y0, y1):
    stick(d, x, y0, x, y1)
    stick(d, x, y1, x - 5, y1 - 7, 2.6)
    stick(d, x, y1, x + 5, y1 - 7, 2.6)


def fish_shape(d, x, y, ln, down=True):
    # a split fish, tail at (x, y), head towards +ln: the tail fin, the body widening then tapering to the head, an eye
    sgn = 1 if down else -1
    def P(dx, t): return (x + dx, y + sgn * t)
    d.polygon(sc([P(-5, 0), P(5, 0), P(1.4, 5), P(-1.4, 5)]), fill=FISH2, outline=OL, width=int(1.2 * S))
    body = [P(-1.6, 4), P(-5, ln * 0.35), P(-6.4, ln * 0.62), P(-4.6, ln * 0.88), P(0, ln + 2), P(4.6, ln * 0.88), P(6.4, ln * 0.62), P(5, ln * 0.35), P(1.6, 4)]
    d.polygon(sc(body), fill=FISH, outline=OL, width=int(1.6 * S))
    inner = [P(-1, 7), P(-3.4, ln * 0.4), P(-4, ln * 0.66), P(0, ln * 0.82), P(4, ln * 0.66), P(3.4, ln * 0.4), P(1, 7)]
    d.polygon(sc(inner), fill=FISH3)
    d.line(sc([P(0, 7), P(0, ln * 0.8)]), fill=FISH2, width=int(1.2 * S))
    for k in range(4):
        t = ln * (0.3 + k * 0.12)
        d.line(sc([P(0, t), P(-3, t + 2.4)]), fill=FISH2, width=S)
        d.line(sc([P(0, t), P(3, t + 2.4)]), fill=FISH2, width=S)
    ex, ey = P(-2.4, ln * 0.9)
    d.ellipse(sc([(ex - 1.3, ey - 1.3), (ex + 1.3, ey + 1.3)]), fill=OL)


def hung_fish(d, x, y, ln=22):
    d.line(sc([(x, y), (x, y + 3)]), fill=OL, width=int(1.4 * S))
    fish_shape(d, x, y + 3, ln)


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(16, 94), (112, 110)]), fill=SHADOW)
    d = crack(im, [(10, 104), (36, 98), (60, 104), (90, 98), (118, 102)])
    d = smoke(im, 46, 92, 26)
    d = smoke(im, 80, 92, 22)
    fork(d, 22, 102, 38)
    fork(d, 106, 100, 36)
    stick(d, 16, 34, 112, 32, 3)
    for k, x in enumerate((38, 54, 70, 88)):
        hung_fish(d, x, 33, 28 + (k % 2) * 5)
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(12, 88), (116, 108)]), fill=SHADOW)
    d = crack(im, [(14, 92), (44, 86), (70, 92), (108, 84)])
    d = smoke(im, 58, 80, 30)
    # the low frame: legs and three cross poles, seen from a little above
    for x in (24, 96):
        stick(d, x, 96, x, 64, 3)
    for y in (62, 72, 82):
        stick(d, 20, y, 100, y - 4, 2.6)
    # fish laid flat across it, split open
    for x, y in ((34, 84), (52, 82), (70, 80), (86, 78)):
        fish_shape(d, x, y, 20, down=False)
    # a bundle of sticks to feed it
    for k in range(4):
        stick(d, 92 + k * 2, 104 - k, 120 - k, 94 + k * 1.5, 2.4)
    d.line(sc([(104, 96), (106, 102)]), fill=(200, 180, 120, 255), width=int(2 * S))
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(20, 96), (110, 112)]), fill=SHADOW)
    d = crack(im, [(20, 104), (48, 100), (64, 106), (96, 100)])
    d = smoke(im, 60, 96, 30)
    # the tripod
    top = (62, 18)
    for fx in (30, 62, 94):
        stick(d, fx, 104 if fx != 62 else 96, top[0], top[1], 3)
    stick(d, top[0], top[1], top[0] - 4, top[1] - 8, 2.4)
    stick(d, top[0], top[1], top[0] + 5, top[1] - 7, 2.4)
    # eels hung from the top
    for k, (dx, ln) in enumerate(((-10, 42), (0, 50), (10, 40))):
        x = top[0] + dx
        pts = [(top[0], top[1] + 2)]
        for i in range(1, 9):
            t = i / 8.0
            pts.append((x + math.sin(t * 6 + k) * 2.4, top[1] + 4 + t * ln))
        d.line(sc(pts), fill=OL, width=int(6.4 * S))
        d.line(sc(pts), fill=EEL, width=int(3.8 * S))
        d.line(sc(pts[2:]), fill=EEL2, width=int(1.2 * S))
        hx, hy = pts[-1]
        d.ellipse(sc([(hx - 3.6, hy - 2), (hx + 3.6, hy + 5)]), fill=EEL, outline=OL, width=int(1.2 * S))
        d.ellipse(sc([(hx - 1.8, hy + 0.6), (hx - 0.2, hy + 2.2)]), fill=(230, 220, 150, 255))
    # a basket of fish at its foot
    d.polygon(sc([(84, 84), (112, 84), (108, 104), (88, 104)]), fill=WICKER, outline=OL, width=int(1.8 * S))
    for y in (90, 96):
        d.line(sc([(86, y), (110, y)]), fill=WICKER2, width=int(1.2 * S))
    for x, y in ((90, 72), (98, 70), (106, 72)):
        fish_shape(d, x, y, 14)
    return im


save(a(), 'SmokeRackA')
save(b(), 'SmokeRackB')
save(c(), 'SmokeRackC')
print('ok')
