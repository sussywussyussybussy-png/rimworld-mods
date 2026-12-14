# The Old Soak (leviathan 42, the drowned bathhouse, 14 Dec): a walrus the size of a boat that soaks all day in the
# hottest pool, its hide scalded pink and folded in great wrinkles, two long yellow tusks, a bristling moustache, little
# bloodshot eyes, and a bathhouse towel striped green and white stuck across its back with the bathhouse's name on it.
# Also its tusks crossed on a square of the bathhouse's wave tiles as a plaque (OS_PitOldSoakTusks), and its two
# dishes: old soak nabe (a hot pot bubbling in a black iron pot) and old soak sashimi (dark slices on a chilled tile).
#   python art_oldsoak.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_undertaker.py')).read()
exec(src[src.index("import sys"):src.index("def scars(")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

def lw(w): return max(1, int(w * S))


def layer_poly(pts, col):
    l = new(); ImageDraw.Draw(l).polygon(sc(pts), fill=col); return l


def shadeov(out, shape, ellipses, blur):
    sh = new(); sd = ImageDraw.Draw(sh)
    for box, col in ellipses: sd.ellipse(sc(box), fill=col)
    out.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(blur * S)), shape))


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


HIDE, HIDED, HIDEL = (196, 128, 112, 255), (128, 74, 66, 255), (232, 176, 156, 255)
SCALD = (240, 120, 120, 255)
TUSK, TUSKD = (238, 222, 170, 255), (180, 160, 110, 255)
TOWEL, TOWELG = (244, 244, 236, 255), (60, 150, 110, 255)
TILEW, TILEG = (232, 240, 232, 255), (70, 150, 120, 255)


def wrinkles(im, shape, rnd, box, n, col=HIDED):
    l = new(); ld = ImageDraw.Draw(l)
    (x0, y0), (x1, y1) = box
    for _ in range(n):
        x, y = rnd.uniform(x0, x1), rnd.uniform(y0, y1); w = rnd.uniform(8, 20)
        ld.arc(sc([(x - w, y - w * 0.5), (x + w, y + w * 0.5)]), 200, 340, fill=col[:3] + (150,), width=lw(1.1))
    im.alpha_composite(clip_to(l, shape))


def towel(d, pts, stripes):
    d.polygon(sc(pts), fill=TOWEL, outline=OL)
    for a, b in stripes: d.line(sc([a, b]), fill=TOWELG, width=lw(2.4))


def side_view():
    rnd = random.Random(4201)
    im = new(); d = ImageDraw.Draw(im)
    # hind flippers, splayed at the tail end (left)
    for dy, col in ((-10, HIDED), (8, HIDE)):
        d.polygon(sc(spline([(46, 140 + dy), (22, 128 + dy), (10, 140 + dy), (14, 156 + dy), (30, 158 + dy), (52, 150 + dy)], 6)), fill=col, outline=OL)
    body = spline([(44, 146), (52, 112), (84, 86), (130, 78), (168, 88), (190, 108), (198, 132), (190, 156), (150, 168), (90, 168), (52, 160), (44, 146)], 10)
    out = outlined(layer_poly(body, HIDE), 1.0)
    shadeov(out, body, [([(70, 80), (180, 112)], HIDEL[:3] + (160,)), ([(50, 140), (200, 176)], HIDED[:3] + (140,)), ([(100, 96), (170, 140)], SCALD[:3] + (90,))], 8)
    wrinkles(out, body, rnd, ((56, 96), (190, 160)), 30)
    mottle(out, body, rnd, 30, [SCALD[:3] + (70,), HIDEL[:3] + (60,)], 3, 7)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the towel, stuck across its back
    towel(d, [(92, 84), (128, 76), (140, 82), (146, 112), (138, 128), (104, 124), (96, 110)], [((100, 90), (140, 86)), ((100, 98), (143, 95)), ((100, 116), (142, 118))])
    d.line(sc([(138, 128), (140, 136)]), fill=TOWEL, width=lw(1.4))   # a loose thread
    # the head: a heavy round muzzle at the right
    head = spline([(170, 96), (196, 92), (214, 104), (218, 122), (210, 136), (188, 140), (172, 128)], 8)
    out = outlined(layer_poly(head, HIDE), 1.0)
    shadeov(out, head, [([(176, 92), (214, 108)], HIDEL[:3] + (150,)), ([(180, 124), (216, 142)], SCALD[:3] + (110,))], 5)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(196, 112), (220, 136)]), fill=HIDEL, outline=OL)   # the whiskered pad
    for k in range(6):
        for j in range(3):
            x, y = 202 + j * 5, 116 + k * 3.4
            d.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=HIDED)
            d.line(sc([(x, y), (x + 8, y + (k - 2.5) * 1.6)]), fill=(250, 240, 220, 255), width=lw(0.7))
    eye(d, 190, 102, 2.6, iris=(120, 30, 30, 255))
    d.arc(sc([(184, 96), (196, 104)]), 190, 340, fill=HIDED, width=lw(1.2))
    # the tusks, long and yellow, down past the chin
    for x0, col in ((200, TUSKD), (208, TUSK)):
        t = spline([(x0 - 3, 132), (x0 - 2, 156), (x0 - 6, 176), (x0 - 10, 184), (x0 - 5, 172), (x0 + 2, 154), (x0 + 3, 132)], 6)
        d.polygon(sc(t), fill=col, outline=OL)
    # the fore flipper
    fl = spline([(132, 150), (150, 160), (164, 178), (150, 186), (128, 180), (118, 162)], 6)
    d.polygon(sc(fl), fill=HIDED, outline=OL)
    for k in range(4): d.line(sc([(126 + k * 7, 166), (132 + k * 7, 182)]), fill=HIDE, width=lw(0.8))
    # steam coming off its hide
    st = new(); sd = ImageDraw.Draw(st)
    for k in range(6):
        x = 70 + k * 22
        sd.line(sc(spline([(x, 84 - (k % 2) * 6), (x - 6, 66), (x + 4, 52), (x - 2, 38)], 6)), fill=(255, 255, 255, 90), width=lw(3))
    im.alpha_composite(st.filter(ImageFilter.GaussianBlur(1.6 * S)))
    return im


def top_view():
    rnd = random.Random(4202)
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    for s in (-1, 1):   # hind flippers and fore flippers
        d.polygon(sc(spline([(cx + s * 10, 186), (cx + s * 30, 204), (cx + s * 22, 214), (cx + s * 4, 200)], 6)), fill=HIDED, outline=OL)
        d.polygon(sc(spline([(cx + s * 30, 92), (cx + s * 56, 104), (cx + s * 58, 122), (cx + s * 34, 116)], 6)), fill=HIDED, outline=OL)
    body = spline([(cx, 40), (cx + 34, 62), (cx + 44, 110), (cx + 36, 160), (cx + 14, 192), (cx, 196), (cx - 14, 192), (cx - 36, 160), (cx - 44, 110), (cx - 34, 62), (cx, 40)], 10)
    out = outlined(layer_poly(body, HIDE), 1.0)
    shadeov(out, body, [([(cx - 20, 50), (cx + 20, 170)], HIDEL[:3] + (140,)), ([(cx - 30, 90), (cx + 30, 150)], SCALD[:3] + (80,))], 8)
    wrinkles(out, body, rnd, ((cx - 40, 60), (cx + 40, 180)), 34)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    towel(d, [(cx - 38, 96), (cx + 38, 92), (cx + 40, 136), (cx - 36, 140)], [((cx - 36, 104), (cx + 38, 100)), ((cx - 36, 112), (cx + 39, 108)), ((cx - 35, 130), (cx + 40, 126))])
    d.ellipse(sc([(cx - 22, 30), (cx + 22, 62)]), fill=HIDEL, outline=OL)   # the muzzle from above
    for s in (-1, 1):
        eye(d, cx + s * 16, 52, 2.6, iris=(120, 30, 30, 255))
        d.polygon(sc([(cx + s * 6, 32), (cx + s * 9, 6), (cx + s * 12, 4), (cx + s * 12, 32)]), fill=TUSK, outline=OL)
        for k in range(4): d.line(sc([(cx + s * 12, 36 + k * 4), (cx + s * 26, 32 + k * 5)]), fill=(250, 240, 220, 255), width=lw(0.7))
    return im


def tusks_trophy():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).rectangle(sc([(16, 22), (116, 118)]), fill=(0, 0, 0, 120))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.rectangle(sc([(12, 16), (116, 112)]), fill=TILEW, outline=OL, width=lw(1.4))   # a square of the bathhouse's wave tiles
    for row in range(4):
        for col in range(4):
            x0, y0 = 12 + col * 26, 16 + row * 24
            d.rectangle(sc([(x0, y0), (x0 + 26, y0 + 24)]), outline=(190, 206, 196, 255), width=lw(0.8))
            d.arc(sc([(x0 + 2, y0 + 8), (x0 + 14, y0 + 20)]), 180, 360, fill=TILEG, width=lw(1.6))
            d.arc(sc([(x0 + 12, y0 + 8), (x0 + 24, y0 + 20)]), 0, 180, fill=TILEG, width=lw(1.6))
    for s in (-1, 1):   # the tusks, crossed
        a = math.radians(-120 if s < 0 else -60)
        bx, by = 64 - s * 30, 96
        pts = []
        for k in range(9):
            t = k / 8.0
            pts.append((bx + math.cos(a) * 78 * t + s * math.sin(t * math.pi) * 6, by + math.sin(a) * 78 * t))
        top = [(x - 3.4 * (1 - k / 9.0), y) for k, (x, y) in enumerate(pts)]
        bot = [(x + 3.4 * (1 - k / 9.0), y) for k, (x, y) in enumerate(pts)]
        d.polygon(sc(top + bot[::-1]), fill=TUSK, outline=OL)
        d.line(sc(pts[:6]), fill=TUSKD, width=lw(0.8))
    d.rounded_rectangle(sc([(42, 100), (86, 108)]), radius=1 * S, fill=(236, 210, 140, 255), outline=OL)   # the brass plate
    return im.resize((256, 256), Image.LANCZOS)


def nabe():
    rnd = random.Random(4203)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(8, 18), (124, 126)]), fill=(20, 16, 14, 120))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    for s in (-1, 1): d.rounded_rectangle(sc([(64 + s * 56 - 6, 58), (64 + s * 56 + 6, 72)]), radius=2 * S, fill=(40, 38, 40, 255), outline=OL)   # handles
    d.ellipse(sc([(8, 12), (120, 120)]), fill=(46, 44, 48, 255), outline=OL, width=lw(1.6))      # the black iron pot
    d.ellipse(sc([(16, 20), (112, 112)]), fill=(150, 90, 50, 255))                               # the broth
    for _ in range(30):
        x, y, r = rnd.uniform(24, 104), rnd.uniform(28, 104), rnd.uniform(1.5, 3.5)
        if (x - 64) ** 2 + (y - 66) ** 2 > 42 ** 2: continue
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), outline=(210, 160, 110, 255), width=lw(0.7))   # bubbles
    for k in range(5):   # slices of the dark meat, fanned
        a = math.radians(200 + k * 22)
        x, y = 64 + math.cos(a) * 26, 66 + math.sin(a) * 26
        d.ellipse(sc([(x - 11, y - 6), (x + 11, y + 6)]), fill=(150, 70, 66, 255), outline=OL)
        d.line(sc([(x - 8, y), (x + 8, y - 1)]), fill=(230, 200, 190, 255), width=lw(1))
    for x, y in ((80, 52), (92, 70), (78, 86)):   # tofu
        d.rectangle(sc([(x - 7, y - 6), (x + 7, y + 6)]), fill=(250, 246, 232, 255), outline=OL)
    for k in range(6):   # leek rounds and a fan of shiitake
        x, y = 44 + k * 7, 92 + (k % 2) * 4
        d.ellipse(sc([(x - 4, y - 4), (x + 4, y + 4)]), fill=(220, 236, 190, 255), outline=(120, 160, 90, 255))
    d.pieslice(sc([(56, 28), (76, 48)]), 180, 360, fill=(110, 70, 40, 255), outline=OL)
    st = dnew(); sd = ImageDraw.Draw(st)
    for k in range(4):
        x = 36 + k * 18
        sd.line(sc(spline([(x, 40), (x - 5, 26), (x + 4, 14), (x, 2)], 6)), fill=(255, 255, 255, 110), width=lw(3))
    im.alpha_composite(st.filter(ImageFilter.GaussianBlur(1.6 * S)))
    dsave(im, 'SignatureOldSoak')


def sashimi():
    rnd = random.Random(4204)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).rectangle(sc([(14, 22), (120, 120)]), fill=(20, 20, 30, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.rectangle(sc([(10, 16), (118, 114)]), fill=TILEW, outline=OL, width=lw(1.6))   # one of the bath's wave tiles, chilled
    for k in range(4):
        d.arc(sc([(14 + k * 26, 90), (40 + k * 26, 112)]), 180, 360, fill=TILEG, width=lw(2))
    fr = dnew(); fd = ImageDraw.Draw(fr)
    for _ in range(50):   # frost on the cold tile
        x, y = rnd.uniform(12, 116), rnd.uniform(18, 112)
        fd.ellipse(sc([(x - 1, y - 1), (x + 1, y + 1)]), fill=(255, 255, 255, 160))
    im.alpha_composite(fr)
    d = ImageDraw.Draw(im)
    for k in range(7):   # dark slices, overlapping in a row
        x, y = 30 + k * 9, 50 + k * 3
        d.polygon(sc([(x - 8, y - 12), (x + 10, y - 14), (x + 12, y + 14), (x - 6, y + 16)]), fill=(120, 40, 44, 255), outline=OL)
        d.line(sc([(x - 4, y - 8), (x + 6, y + 10)]), fill=(200, 120, 120, 255), width=lw(0.9))
    d.ellipse(sc([(90, 30), (106, 44)]), fill=(240, 200, 120, 255), outline=OL)     # grated ginger
    d.ellipse(sc([(88, 86), (110, 104)]), fill=(70, 40, 26, 255), outline=OL)       # a little dish of soy
    for k in range(3): d.line(sc([(20, 30 + k * 6), (40, 26 + k * 6)]), fill=(120, 190, 110, 255), width=lw(1.4))   # chives
    dsave(im, 'SignatureOldSoakSashimi')


if __name__ == '__main__' or True:
    save_all('Fish_Pit_OldSoak', side_view(), top_view())
    tusks_trophy().save(os.path.join(T, 'Cesspit', 'PitOldSoakTusks.png'))
    nabe()
    sashimi()
    print('ok')
