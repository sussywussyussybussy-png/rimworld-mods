# The Mourner (leviathan 48, the drowned hall, 14 Dec): a stonefish as big as a plinth, mother of the hall's stonefish.
# A squat, warty lump, mottled marble grey and white with the green of old bronze, a broad flat head with a great
# upturned mouth like a slot cut in stone, two small eyes high on top nearly lost in warts, broad fan pectorals she
# rests on like folded hands, and thirteen thick grooved spines along her back, each with a green sac of venom at its
# root. Also her mouth and spines set on a plinth with a stone diver's helmet in her jaws (OS_PitMournerHead), and her
# two dishes: mourner soup (a lacquer bowl of clear broth with white flakes, ginger threads and a spring onion) and
# mourner usuzukuri (paper-thin slices fanned like a chrysanthemum on a patterned plate, blanched skin, liver, ponzu).
#   python art_mourner.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

MA, MAD, MAL = (172, 170, 160, 255), (104, 102, 96, 255), (226, 224, 214, 255)
BZ, BZD = (96, 150, 118, 255), (52, 92, 70, 255)
VEN, VEND = (176, 214, 90, 255), (98, 138, 40, 255)
RED = (150, 70, 60, 255)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def mottle(im, pts, rnd, n=60, warts=40, scale=1.0):
    """Weathered marble: blotches of white, grey and bronze green, dark veins, and raised warts with a lit top."""
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    g = Image.new('RGBA', im.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(g)
    for _ in range(n):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        r = rnd.uniform(3, 9) * scale
        col = rnd.choice([MAL, MAL, MAD, BZ, BZD, (140, 138, 128, 255)])
        gd.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=col[:3] + (150,))
    g = g.filter(ImageFilter.GaussianBlur(2.2 * S))
    gd = ImageDraw.Draw(g)
    for _ in range(int(n / 6)):   # veins
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        a = rnd.uniform(0, 2 * math.pi); ps = [(x, y)]
        for k in range(4):
            a += rnd.uniform(-0.9, 0.9); x += math.cos(a) * 6 * scale; y += math.sin(a) * 6 * scale; ps.append((x, y))
        gd.line(sc(spline(ps, 5)), fill=(70, 68, 64, 170), width=lw(0.8))
    for _ in range(warts):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        r = rnd.uniform(1.4, 3.2) * scale
        gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=MAD[:3] + (255,))
        gd.ellipse(sc([(x - r * 0.75, y - r * 0.85), (x + r * 0.5, y + r * 0.4)]), fill=rnd.choice([MA, MAL, BZ])[:3] + (255,))
        gd.ellipse(sc([(x - r * 0.5, y - r * 0.7), (x - r * 0.05, y - r * 0.25)]), fill=(245, 244, 236, 200))
    m = Image.new('L', im.size, 0); ImageDraw.Draw(m).polygon(sc(pts), fill=255)
    g.putalpha(ImageChops.multiply(g.split()[3], m))
    im.alpha_composite(g)


def venom_spine(d, bx, by, tx, ty, w=2.6):
    """A thick grooved spine with a green venom sac at its root."""
    d.ellipse(sc([(bx - 3.6, by - 4.2), (bx + 3.6, by + 1.6)]), fill=VEN, outline=OL)
    d.ellipse(sc([(bx - 2.0, by - 3.6), (bx + 0.4, by - 1.6)]), fill=(226, 246, 170, 255))
    d.polygon(sc([(bx - w, by - 1), (tx, ty), (bx + w, by - 1)]), fill=MAL, outline=OL)
    d.line(sc([(bx, by - 2), ((bx + tx) / 2 + (tx - bx) * 0.3, (by + ty) / 2 + (ty - by) * 0.3)]), fill=MAD, width=lw(0.8))


def handfan(d, x, y, a0, a1, r, col, edge, ray, rnd=None):
    """A broad pectoral fan, the rays bunched like fingers, the edge scalloped."""
    pts = [(x, y)]
    for a in range(int(a0), int(a1) + 1, 3):
        rr = r * (1 + 0.06 * math.cos(math.radians(a) * 7))
        pts.append((x + rr * math.cos(math.radians(a)), y + rr * math.sin(math.radians(a))))
    d.polygon(sc(pts), fill=col, outline=OL)
    inner = [(x, y)] + [(x + r * 0.55 * math.cos(math.radians(a)), y + r * 0.55 * math.sin(math.radians(a))) for a in range(int(a0), int(a1) + 1, 3)]
    d.polygon(sc(inner), fill=edge)
    a = a0 + 6
    while a < a1:
        d.line(sc([(x, y), (x + r * 0.96 * math.cos(math.radians(a)), y + r * 0.96 * math.sin(math.radians(a)))]), fill=ray, width=lw(1.0))
        a += 11


def mourner_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    # squat: a deep, wide-headed body tapering hard to a short tail stalk
    spine = [(176 - t * 4.2, 124 + 1.5 * math.sin(t / 7.0)) for t in range(26)]
    ws = [40, 54, 56, 50, 40, 28, 16, 12]
    top, bot, body = body_of(spine, ws, 0.22)
    tx, ty = spine[-1]
    # the far pectoral fan, behind, resting on the floor
    handfan(d, 140, 138, 90, 200, 30, MAD, BZD, (60, 60, 56, 255))
    # the rounded tail fan
    handfan(d, tx + 4, ty, 140, 220, 30, MA, MAD, (90, 88, 82, 255))
    # soft dorsal behind the spines, and the anal fin
    back = [p for p in top if tx + 6 < p[0] < 96]
    d2 = [(back[0][0], back[0][1] + 3)] + [(p[0] - 2, p[1] - 9 + 2 * (k % 2)) for k, p in enumerate(back[::2])] + [(back[-1][0], back[-1][1] + 3)]
    d.polygon(sc(d2), fill=MA, outline=OL)
    belly = [p for p in bot if tx + 8 < p[0] < 110]
    an = [(belly[0][0], belly[0][1] - 3)] + [(p[0] - 2, p[1] + 9) for p in belly[::2]] + [(belly[-1][0], belly[-1][1] - 3)]
    d.polygon(sc(an), fill=MA, outline=OL)
    # the thirteen venom spines along the back, from behind the head to the soft dorsal
    sp = [p for p in top if 96 <= p[0] <= 160]
    sp = [sp[int(k * (len(sp) - 1) / 12.0)] for k in range(13)]
    for k, (bx, by) in enumerate(sp):
        h = 14 + 6 * math.sin(math.pi * k / 12.0)
        venom_spine(d, bx, by + 3, bx - 5, by - h)
    # the body
    d.polygon(sc(body), fill=MA, outline=OL)
    soft(im, body, [([(120, 92), (180, 116)], MAL[:3] + (120,)), ([(70, 132), (176, 160)], MAD[:3] + (150,))], 6)
    mottle(im, body, rnd, 80, 46)
    d = ImageDraw.Draw(im)
    for line in (top, bot):
        for k in range(len(line) - 1): d.line(sc([line[k], line[k + 1]]), fill=OL, width=lw(1.6))
    # the warty brow ridges and the small eyes set high, nearly lost
    for (ex, ey) in ((148, 106),):
        d.ellipse(sc([(ex - 7, ey - 6), (ex + 7, ey + 3)]), fill=MAD, outline=OL)
        d.ellipse(sc([(ex - 3.4, ey - 3.6), (ex + 3.4, ey + 1.8)]), fill=(196, 60, 40, 255), outline=OL)
        d.ellipse(sc([(ex - 1.6, ey - 2.4), (ex + 1.6, ey + 0.8)]), fill=(10, 10, 12, 255))
        d.ellipse(sc([(ex - 1.4, ey - 3.0), (ex - 0.2, ey - 1.8)]), fill=(255, 255, 255, 230))
        for k in range(4):   # warts over the eye
            wx = ex - 6 + k * 4
            d.ellipse(sc([(wx - 2, ey - 9), (wx + 2, ey - 5)]), fill=MA, outline=OL)
    # the great upturned mouth: a slot from the top of the blunt snout down its face, lipped with warts
    # (cut along the upper front of the blunt head, from the snout tip up and back, the lower jaw jutting)
    mouth = [(160, 104), (164, 100), (172, 110), (180, 124), (177, 130), (170, 122), (162, 110)]
    d.polygon(sc(mouth), fill=(46, 30, 28, 255), outline=OL)
    d.line(sc([(163, 106), (175, 124)]), fill=RED, width=lw(1.6))
    for k in range(6):
        mx, my = 164 + k * 3.0, 101 + k * 4.4
        d.ellipse(sc([(mx + 1, my - 1.6), (mx + 4.2, my + 1.6)]), fill=MAL, outline=OL)
    # gill cover line
    d.arc(sc([(126, 98), (156, 150)]), 300, 60, fill=MAD, width=lw(1.8))
    # the near pectoral, a broad hand resting on the floor, and the pelvic fins under the chin
    handfan(d, 140, 136, 40, 150, 32, MA, (150, 170, 150, 255), MAD)
    d.polygon(sc([(160, 146), (170, 160), (156, 162), (152, 150)]), fill=MA, outline=OL)
    return im


def mourner_top(rnd):
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    spine = [(cx + 1.5 * math.sin(t / 6.0), 46 + t * 4.6) for t in range(28)]
    ws = [58, 66, 62, 52, 40, 28, 16, 10]
    top, bot, body = body_of(spine, ws, 0.14)
    tx, ty = spine[-1]
    handfan(d, tx, ty, 50, 130, 28, MA, MAD, (90, 88, 82, 255))
    for s in (-1, 1):   # the broad pectoral hands spread flat
        a0, a1 = (120, 250) if s < 0 else (-70, 60)
        handfan(d, cx + s * 26, 92, a0, a1, 38, MA, (150, 170, 150, 255), MAD)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=MA, outline=OL)
    soft(im, body, [([(cx - 30, 46), (cx + 30, 100)], MAL[:3] + (110,))], 6)
    mottle(im, body, rnd, 90, 60)
    d = ImageDraw.Draw(im)
    for line in (top, bot):
        for k in range(len(line) - 1): d.line(sc([line[k], line[k + 1]]), fill=OL, width=lw(1.6))
    # the thirteen spines down the back, seen from above, splayed a little left and right
    for k in range(13):
        y = 80 + k * 5.6
        s = -1 if k % 2 else 1
        venom_spine(d, cx, y + 3, cx + s * 4, y - 6, 2.2)
    # the wide upturned mouth across the front of the head, seen from above as a long grim slot
    d.polygon(sc([(cx - 20, 50), (cx + 20, 50), (cx + 16, 56), (cx - 16, 56)]), fill=(46, 30, 28, 255), outline=OL)
    for k in range(7):
        wx = cx - 18 + k * 6
        d.ellipse(sc([(wx - 1.8, 46), (wx + 1.8, 50)]), fill=MAL, outline=OL)
    # the little eyes up on top, in their warty sockets
    for s in (-1, 1):
        ex, ey = cx + s * 14, 66
        d.ellipse(sc([(ex - 6, ey - 5), (ex + 6, ey + 5)]), fill=MAD, outline=OL)
        d.ellipse(sc([(ex - 3, ey - 3), (ex + 3, ey + 3)]), fill=(196, 60, 40, 255), outline=OL)
        d.ellipse(sc([(ex - 1.4, ey - 1.4), (ex + 1.4, ey + 1.4)]), fill=(10, 10, 12, 255))
    return im


def head_trophy():
    big = new(); d = ImageDraw.Draw(big)
    # the plinth: a stepped marble block, a little cracked, with a bronze name plate
    d.polygon(sc([(56, 204), (168, 204), (172, 216), (52, 216)]), fill=MAD, outline=OL)
    d.rectangle(sc([(66, 140), (158, 204)]), fill=MA, outline=OL, width=lw(1.4))
    d.rectangle(sc([(58, 132), (166, 144)]), fill=MAL, outline=OL, width=lw(1.2))
    mottle(big, [(66, 140), (158, 140), (158, 204), (66, 204)], random.Random(4807), 30, 0)
    d = ImageDraw.Draw(big)
    d.line(sc([(140, 144), (134, 164), (142, 180)]), fill=(70, 68, 64, 255), width=lw(1.0))
    d.rounded_rectangle(sc([(88, 170), (136, 186)]), radius=2 * S, fill=BZ, outline=OL)
    for k in range(3): d.line(sc([(94, 175 + k * 4), (130 - k * 6, 175 + k * 4)]), fill=BZD, width=lw(0.8))
    # her front half on the plinth, mouth up, spines raised
    fish = mourner_side(random.Random(4801))
    crop = fish.crop((92 * S, 60 * S, 196 * S, 166 * S))
    cut = Image.new('L', crop.size, 0)
    ImageDraw.Draw(cut).polygon([(14 * S, 0), (crop.size[0], 0), (crop.size[0], crop.size[1]), (0, crop.size[1]), (0, 40 * S)], fill=255)
    crop.putalpha(ImageChops.multiply(crop.split()[3], cut))
    crop = crop.resize((int(crop.size[0] * 1.2), int(crop.size[1] * 1.2)), Image.LANCZOS)
    big.alpha_composite(crop, (int(44 * S), int(14 * S)))
    d = ImageDraw.Draw(big)
    # a stone diver's bronze helmet held in her upturned jaws
    hx, hy = 142, 62
    d.ellipse(sc([(hx - 14, hy - 14), (hx + 14, hy + 14)]), fill=BZ, outline=OL, width=lw(1.4))
    d.ellipse(sc([(hx - 7, hy - 7), (hx + 7, hy + 7)]), fill=(40, 60, 56, 255), outline=BZD, width=lw(1.2))
    d.ellipse(sc([(hx - 4, hy - 5), (hx - 1, hy - 2)]), fill=(200, 230, 220, 200))
    for a in range(0, 360, 45):
        bx, by = hx + math.cos(math.radians(a)) * 10.5, hy + math.sin(math.radians(a)) * 10.5
        d.ellipse(sc([(bx - 1.2, by - 1.2), (bx + 1.2, by + 1.2)]), fill=(200, 180, 100, 255))
    d.rectangle(sc([(hx - 10, hy + 12), (hx + 10, hy + 18)]), fill=BZD, outline=OL)
    out = outlined(big, 0.6)
    return out.resize((256, 256), Image.LANCZOS)


def soup_dish():
    rnd = random.Random(4803)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(12, 30), (124, 116)]), fill=(20, 14, 10, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(8, 24), (120, 112)]), fill=(40, 22, 20, 255), outline=OL, width=lw(1.6))   # black lacquer bowl
    d.ellipse(sc([(12, 28), (116, 106)]), fill=(150, 36, 30, 255))                               # red lacquer inside
    d.ellipse(sc([(18, 34), (110, 100)]), fill=(222, 214, 180, 255), outline=(170, 150, 110, 255), width=lw(1))   # clear broth
    g = dnew(); ImageDraw.Draw(g).ellipse(sc([(28, 40), (80, 66)]), fill=(255, 252, 236, 140))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(4 * S)))
    d = ImageDraw.Draw(im)
    for _ in range(7):   # white flakes of her, with a scrap of mottled skin
        x, y = rnd.uniform(34, 92), rnd.uniform(48, 86)
        d.polygon(sc(blob(x, y, rnd.uniform(6, 9), rnd.uniform(4, 6), 12)), fill=(248, 246, 238, 255), outline=(150, 140, 120, 255))
        d.arc(sc([(x - 5, y - 3), (x + 5, y + 3)]), 200, 330, fill=(210, 200, 180, 255), width=lw(0.8))
    sk = blob(72, 60, 9, 5, 14)
    d.polygon(sc(sk), fill=MA, outline=OL)
    mottle(im, sk, random.Random(4808), 10, 5, 0.5)
    d = ImageDraw.Draw(im)
    for _ in range(14):   # ginger threads
        x, y = rnd.uniform(40, 90), rnd.uniform(44, 88)
        a = rnd.uniform(0, math.pi)
        d.line(sc([(x, y), (x + math.cos(a) * 6, y + math.sin(a) * 6)]), fill=(240, 200, 90, 255), width=lw(1.0))
    for _ in range(10):   # spring onion rings
        x, y = rnd.uniform(36, 92), rnd.uniform(44, 88)
        d.ellipse(sc([(x - 2.2, y - 2.2), (x + 2.2, y + 2.2)]), outline=(90, 160, 60, 255), width=lw(1.1))
    for _ in range(12):   # beads of fat
        x, y = rnd.uniform(30, 98), rnd.uniform(42, 92)
        d.ellipse(sc([(x - 1.2, y - 1), (x + 1.2, y + 1)]), fill=(255, 240, 190, 220))
    return dsave(im, 'SignatureMourner')


def sashimi_dish():
    rnd = random.Random(4804)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(8, 14), (124, 122)]), fill=(20, 14, 10, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(4, 8), (120, 116)]), fill=(240, 240, 236, 255), outline=OL, width=lw(1.6))   # a round plate
    # the plate's pattern, blue, under the slices: rings and a ring of little waves
    for r in (50, 40):
        d.ellipse(sc([(62 - r, 62 - r), (62 + r, 62 + r)]), outline=(70, 100, 170, 255), width=lw(1.2))
    for k in range(18):
        a = 2 * math.pi * k / 18
        x, y = 62 + math.cos(a) * 45, 62 + math.sin(a) * 45
        d.arc(sc([(x - 3, y - 3), (x + 3, y + 3)]), 180, 360, fill=(70, 100, 170, 255), width=lw(1.0))
    # the slices, paper thin, fanned round like a chrysanthemum: translucent so the pattern shows through
    g = dnew(); gd = ImageDraw.Draw(g)
    for k in range(16):
        a = 2 * math.pi * k / 16
        cx, cy = 62 + math.cos(a) * 26, 62 + math.sin(a) * 26
        pts = []
        for t in range(0, 360, 20):
            u = math.radians(t)
            lx, ly = math.cos(u) * 15, math.sin(u) * 6
            pts.append((cx + lx * math.cos(a) - ly * math.sin(a), cy + lx * math.sin(a) + ly * math.cos(a)))
        gd.polygon(sc(pts), fill=(250, 232, 226, 200), outline=(176, 150, 144, 255))
        gd.line(sc([(62 + math.cos(a) * 16, 62 + math.sin(a) * 16), (62 + math.cos(a) * 38, 62 + math.sin(a) * 38)]), fill=(240, 210, 210, 120), width=lw(0.8))
    im.alpha_composite(g)
    d = ImageDraw.Draw(im)
    # the middle: blanched strips of her mottled skin, a nub of liver, grated radish with chilli, a sudachi half
    sk = blob(56, 58, 9, 6, 14)
    d.polygon(sc(sk), fill=MA, outline=OL)
    mottle(im, sk, random.Random(4809), 10, 6, 0.5)
    d = ImageDraw.Draw(im)
    d.polygon(sc(blob(70, 56, 6, 5, 12)), fill=(190, 140, 120, 255), outline=OL)   # liver
    d.polygon(sc(blob(64, 70, 7, 4.5, 12)), fill=(246, 200, 176, 255), outline=OL)   # momiji oroshi
    d.ellipse(sc([(96, 92), (112, 108)]), fill=(120, 180, 60, 255), outline=OL)       # sudachi
    d.ellipse(sc([(99, 95), (109, 105)]), fill=(220, 240, 150, 255))
    for k in range(6):
        a = math.pi * k / 3
        d.line(sc([(104, 100), (104 + math.cos(a) * 4.5, 100 + math.sin(a) * 4.5)]), fill=(150, 190, 80, 255), width=lw(0.6))
    # a little dish of ponzu
    d.ellipse(sc([(8, 90), (30, 110)]), fill=(236, 232, 222, 255), outline=OL)
    d.ellipse(sc([(11, 93), (27, 107)]), fill=(110, 60, 30, 255))
    d.ellipse(sc([(13, 95), (19, 100)]), fill=(200, 150, 100, 160))
    return dsave(im, 'SignatureMournerSashimi')


if __name__ == '__main__' or True:
    save_all('Fish_Pit_Mourner', outlined(mourner_side(random.Random(4801)), 0.6), outlined(mourner_top(random.Random(4802)), 0.6))
    head_trophy().save(os.path.join(T, 'Cesspit', 'PitMournerHead.png'))
    soup_dish(); sashimi_dish()
