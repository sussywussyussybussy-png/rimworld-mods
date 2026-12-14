# Redraw 568: three drowned-place creatures still drawn as plain land animals with no water in them at all. The
# negative zebra of the drowned photographer's studio (now a hippocamp: a zebra's head and arched neck, black barred
# white, on a deep fish's body that carries the reversed stripes back to a black fanned tail fin with white rays; the
# mane become a white crest of dorsal fin down the neck, the forelegs two striped pectoral fins, gill slits behind the
# white-rimmed eye), the chambermaid magpie of the drowned grand hotel (now a magpie-fish: a black head and back, a
# white apron of belly with a frilled hem, its wings two big black pectoral fins with the white wing patch, its long
# tail a long blue-green streamer of tail fin, a gold-foil chocolate in its beak) and the bleeding-heart dove of the
# beating heart (now a round, puffer-plump dove-fish: grey-blue above, a white breast with the red splash on it, a
# small dove's head with a short beak-mouth and gill slits, its wings soft fan fins and its pink feet pink pelvic fins,
# a fanned tail).
#   python art_redraw568.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_undertaker.py')).read()
exec(src[src.index("import sys"):src.index("def scars(")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def layer_poly(pts, col):
    l = new(); ImageDraw.Draw(l).polygon(sc(pts), fill=col); return l


def lw(w): return max(1, int(w * S))


def at(line, x): return min(line, key=lambda q: abs(q[0] - x))


def body_of(spine, ws, nose=0.12):
    top, bot = nosed(spine, ws, nose)
    if sum(p[1] for p in top) > sum(p[1] for p in bot): top, bot = bot, top
    return top, bot, poly(top, bot)


def soft(out, body, ellipses, blur=5):
    sh = new(); sd = ImageDraw.Draw(sh)
    for box, col in ellipses: sd.ellipse(sc(box), fill=col)
    out.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(blur * S)), body))


def fan(d, x, y, a0, a1, r, col, ray, step=8):
    pts = [(x, y)] + [(x + r * math.cos(math.radians(a)), y + r * math.sin(math.radians(a))) for a in range(int(a0), int(a1) + 1, 4)]
    d.polygon(sc(pts), fill=col, outline=OL)
    a = a0 + 3
    while a < a1:
        d.line(sc([(x, y), (x + r * 0.94 * math.cos(math.radians(a)), y + r * 0.94 * math.sin(math.radians(a)))]), fill=ray, width=lw(0.6))
        a += step


def tailfan(d, x, y, h, L, col, ray, n=9, back=-1):
    """A forked, rayed tail fin from (x,y) running back (back=-1: to the left)."""
    pts = [(x, y - 4), (x + back * L, y - h), (x + back * L * 0.72, y), (x + back * L, y + h), (x, y + 4)]
    d.polygon(sc(pts), fill=col, outline=OL)
    for k in range(n):
        t = k / (n - 1)
        ey = y - h + 2 * h * t
        ex = x + back * (L - (L * 0.28) * (1 - abs(2 * t - 1)))
        d.line(sc([(x, y), (ex, ey)]), fill=ray, width=lw(0.7))


BLK, WHT, GRY = (24, 24, 28, 255), (236, 234, 228, 255), (120, 120, 126, 255)

# ---------------- the negative zebra


def zebra_side(rnd):
    # body: a deep fish, head end at the right joining the neck
    spine = [(150 - t * 4.4, 128) for t in range(26)]
    ws = [30, 34, 32, 26, 18, 11, 7, 5]
    top, bot, body = body_of(spine, ws, 0.05)
    im = new()
    d = ImageDraw.Draw(im)
    tx, ty = spine[-1]
    tailfan(d, tx + 4, ty, 30, 40, BLK, (200, 198, 192, 255), 11)
    # far pectoral (striped foreleg become fin)
    fan(d, 136, 152, 70, 130, 30, (60, 60, 66, 255), GRY, 10)
    # the neck and head as one piece
    neck = spline([(126, 112), (140, 86), (156, 62), (172, 52), (188, 54), (206, 66), (214, 80), (208, 88), (190, 84), (176, 82), (166, 98), (160, 130), (130, 150)], 60)
    hb = new(); ImageDraw.Draw(hb).polygon(sc(neck), fill=BLK)
    bl = new(); ImageDraw.Draw(bl).polygon(sc(body), fill=BLK)
    hb.alpha_composite(bl)
    whole = hb
    # reversed stripes: white on black, curving round the body
    st = new(); sd = ImageDraw.Draw(st)
    for k in range(13):
        x = 52 + k * 9.5
        sd.line(sc(spline([(x + 6, 90), (x, 112), (x + 2, 134), (x - 4, 162)], 10)), fill=WHT, width=lw(3.2 if k % 2 else 2.4))
    for k in range(6):   # neck stripes, across the neck
        a = 0.18 + k * 0.13
        p = neck[int(a * 30)]; q = neck[int(len(neck) - 1 - a * 26)]
        sd.line(sc([p, q]), fill=WHT, width=lw(2.6))
    out = outlined(whole, 1.0)
    allpts = body + neck
    mask = whole.split()[3]
    stl = Image.new('RGBA', whole.size, (0, 0, 0, 0)); stl.paste(st, (0, 0), ImageChops.multiply(st.split()[3], mask))
    out.alpha_composite(stl)
    sh = new(); sdd = ImageDraw.Draw(sh)
    sdd.ellipse(sc([(50, 140), (160, 175)]), fill=(255, 255, 255, 50))
    sdd.ellipse(sc([(40, 92), (150, 112)]), fill=(0, 0, 0, 120))
    shs = sh.filter(ImageFilter.GaussianBlur(5 * S)); shl = Image.new('RGBA', whole.size, (0, 0, 0, 0)); shl.paste(shs, (0, 0), ImageChops.multiply(shs.split()[3], mask))
    out.alpha_composite(shl)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the white mane become a dorsal crest down the neck and back
    crest = [(170, 52), (164, 40), (154, 50), (148, 44), (140, 62), (132, 60), (126, 80), (116, 80), (110, 98), (96, 96)]
    base = [(96, 102), (112, 104), (130, 92), (144, 74), (158, 60), (172, 54)]
    d.polygon(sc(crest + base), fill=WHT, outline=OL)
    for (a, b) in zip(crest[::2], base[::-1]):
        d.line(sc([a, b]), fill=(170, 168, 160, 255), width=lw(0.6))
    # the muzzle: white (negative), a dark nostril, white-rimmed dark eye, ears
    d.ellipse(sc([(196, 64), (218, 90)]), fill=WHT, outline=OL)
    d.ellipse(sc([(208, 72), (212, 76)]), fill=BLK)
    d.line(sc([(200, 86), (214, 84)]), fill=BLK, width=lw(0.8))
    d.polygon(sc([(176, 52), (172, 34), (184, 48)]), fill=BLK, outline=WHT)
    d.ellipse(sc([(178, 56), (190, 66)]), fill=WHT)
    eye(d, 184, 61, 3.0, iris=(16, 12, 10, 255))
    for k in range(3):   # gill slits behind the jaw
        d.line(sc(spline([(168 - k * 4, 70), (166 - k * 4, 78), (168 - k * 4, 86)], 6)), fill=WHT, width=lw(1.0))
    # near pectoral: a striped fin where the foreleg was
    pts = [(140, 148)] + [(140 + 34 * math.cos(math.radians(a)), 148 + 34 * math.sin(math.radians(a))) for a in range(60, 125, 4)]
    fl = new(); fd = ImageDraw.Draw(fl); fd.polygon(sc(pts), fill=BLK)
    for k in range(5): fd.arc(sc([(140 - 10 - k * 5, 148 - 10 - k * 5), (140 + 10 + k * 5, 148 + 10 + k * 5)]), 55, 130, fill=WHT, width=lw(1.6))
    im.alpha_composite(outlined(fl, 0.8))
    # a little pelvic fin and an anal fin
    fan(d, 92, 152, 80, 130, 14, BLK, GRY)
    d.polygon(sc([(68, 140), (60, 156), (50, 140)]), fill=BLK, outline=WHT)
    return im


def zebra_top(rnd):
    cx = 112
    spine = [(cx, 24 + t * 7.0) for t in range(26)]
    ws = [14, 22, 32, 36, 32, 22, 12, 7]
    top, bot = nosed(spine, ws, 0.14)
    body = poly(top, bot)
    im = new()
    d = ImageDraw.Draw(im)
    tl = spine[-1]
    d.polygon(sc([(cx - 3, tl[1] - 16), (cx - 30, tl[1] + 20), (cx, tl[1] + 10), (cx + 30, tl[1] + 20), (cx + 3, tl[1] - 16)]), fill=BLK, outline=OL)
    for k in range(7): d.line(sc([(cx, tl[1] - 10), (cx - 28 + k * 9.3, tl[1] + 18)]), fill=(200, 198, 192, 255), width=lw(0.7))
    for s in (-1, 1):
        pts = [(cx + s * 22, 92)] + [(cx + s * 22 + 30 * math.cos(math.radians(a)), 92 + 30 * math.sin(math.radians(a))) for a in (range(-20, 60, 4) if s > 0 else range(120, 200, 4))]
        fl = new(); fd = ImageDraw.Draw(fl); fd.polygon(sc(pts), fill=BLK)
        for k in range(4): fd.arc(sc([(cx + s * 22 - 10 - k * 6, 82 - k * 6), (cx + s * 22 + 10 + k * 6, 102 + k * 6)]), -20 if s > 0 else 120, 60 if s > 0 else 200, fill=WHT, width=lw(1.6))
        im.alpha_composite(outlined(fl, 0.8))
    out = outlined(layer_poly(body, BLK), 1.0)
    st = new(); sd = ImageDraw.Draw(st)
    for y in range(40, 200, 9):
        sd.line(sc([(cx - 30, y + 4), (cx - 6, y), (cx + 6, y), (cx + 30, y + 4)]), fill=WHT, width=lw(2.6))
    out.alpha_composite(clip_to(st, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.line(sc([(cx, 34), (cx, 150)]), fill=WHT, width=lw(3.2))   # the mane-crest seen from above
    d.ellipse(sc([(cx - 8, 14), (cx + 8, 30)]), fill=WHT, outline=OL)
    for s in (-1, 1):
        d.polygon(sc([(cx + s * 6, 40), (cx + s * 12, 30), (cx + s * 10, 44)]), fill=BLK, outline=WHT)
        d.ellipse(sc([(cx + s * 9 - 3, 46), (cx + s * 9 + 3, 52)]), fill=WHT)
    return im


# ---------------- the chambermaid magpie
MG, MGD = (20, 22, 30, 255), (60, 70, 100, 255)
IRID = (40, 120, 120, 255)


def magpie_side(rnd):
    spine = [(176 - t * 4.2, 116) for t in range(26)]
    ws = [24, 40, 46, 42, 32, 20, 10, 6]
    top, bot, body = body_of(spine, ws, 0.14)
    im = new(); d = ImageDraw.Draw(im)
    tx, ty = spine[-1]
    # the long tail: a streamer of tail fin, iridescent blue-green
    st = [(tx + 6, ty - 3), (tx - 40, ty - 8), (tx - 76, ty - 6), (tx - 82, ty), (tx - 76, ty + 6), (tx - 40, ty + 7), (tx + 6, ty + 3)]
    tl = new(); td = ImageDraw.Draw(tl); td.polygon(sc(st), fill=IRID)
    td.line(sc([(tx, ty), (tx - 80, ty)]), fill=(20, 60, 70, 255), width=lw(1.2))
    for k in range(12): td.line(sc([(tx - k * 6.5, ty), (tx - k * 6.5 - 8, ty - 6)]), fill=(90, 180, 170, 255), width=lw(0.6)); td.line(sc([(tx - k * 6.5, ty), (tx - k * 6.5 - 8, ty + 6)]), fill=(90, 180, 170, 255), width=lw(0.6))
    im.alpha_composite(outlined(tl, 0.8))
    fan(d, 120, 132, 60, 120, 18, MG, MGD)   # far pelvic
    out = outlined(layer_poly(body, MG), 1.0)
    # the white apron of belly, with a frilled hem
    ap = new(); ad = ImageDraw.Draw(ap)
    hem = [(160, 112)] + [(150 - k * 7, 116 + (3 if k % 2 else 0)) for k in range(10)] + [(80, 140), (170, 140)]
    ad.polygon(sc(hem), fill=WHT)
    for k in range(10): ad.ellipse(sc([(150 - k * 7 - 3.5, 113), (150 - k * 7 + 3.5, 120)]), outline=(170, 170, 176, 255), width=lw(0.6))
    out.alpha_composite(clip_to(ap, body))
    soft(out, body, [([(60, 92), (176, 106)], (90, 100, 150, 120)), ([(80, 126), (170, 142)], (255, 255, 255, 80))])
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the wing become a big black pectoral fin with the white patch
    wing = [(148, 112), (138, 98), (102, 94), (74, 106), (94, 122), (124, 128), (150, 122)]
    d.polygon(sc(spline(wing, 30)), fill=MG, outline=OL)
    d.polygon(sc(spline([(136, 104), (116, 100), (102, 108), (124, 116)], 10)), fill=WHT, outline=(150, 150, 156, 255))
    for k in range(5): d.line(sc([(140, 114), (90 + k * 4, 110 + k * 2)]), fill=MGD, width=lw(0.6))
    # dorsal fin, small and black with a blue sheen
    d.polygon(sc([(124, 92), (112, 74), (90, 78), (84, 96)]), fill=MG, outline=OL)
    for k in range(4): d.line(sc([(106 - k * 6, 98), (108 - k * 5, 84)]), fill=IRID, width=lw(0.6))
    # beak, eye, gills, and the chocolate in gold foil
    d.polygon(sc([(172, 110), (192, 115), (172, 120)]), fill=(30, 30, 34, 255), outline=OL)
    eye(d, 164, 108, 2.8, iris=(14, 10, 8, 255))
    for k in range(3): d.line(sc(spline([(154 - k * 4, 104), (152 - k * 4, 114), (154 - k * 4, 124)], 6)), fill=(80, 90, 120, 255), width=lw(1.0))
    d.rectangle(sc([(190, 111), (200, 119)]), fill=(222, 178, 60, 255), outline=OL)
    d.line(sc([(190, 113), (200, 117)]), fill=(255, 230, 140, 255), width=lw(0.8))
    fan(d, 130, 128, 70, 120, 16, MG, MGD)   # near pelvic
    return im


def magpie_top(rnd):
    cx = 112
    spine = [(cx, 30 + t * 4.6) for t in range(26)]
    ws = [14, 26, 30, 28, 22, 14, 8, 5]
    top, bot = nosed(spine, ws, 0.16)
    body = poly(top, bot)
    im = new(); d = ImageDraw.Draw(im)
    tl = spine[-1]
    st = [(cx - 3, tl[1] - 6), (cx - 7, tl[1] + 40), (cx, tl[1] + 70), (cx + 7, tl[1] + 40), (cx + 3, tl[1] - 6)]
    d.polygon(sc(st), fill=IRID, outline=OL)
    d.line(sc([(cx, tl[1]), (cx, tl[1] + 66)]), fill=(20, 60, 70, 255), width=lw(1.0))
    for s in (-1, 1):
        wing = [(cx + s * 14, 66), (cx + s * 44, 70), (cx + s * 54, 90), (cx + s * 40, 98), (cx + s * 16, 92)]
        d.polygon(sc(spline(wing, 30)), fill=MG, outline=OL)
        d.polygon(sc([(cx + s * 20, 74), (cx + s * 36, 76), (cx + s * 34, 86), (cx + s * 20, 84)]), fill=WHT, outline=(150, 150, 156, 255))
        for k in range(5): d.line(sc([(cx + s * 16, 80), (cx + s * (40 + k * 3), 72 + k * 5)]), fill=MGD, width=lw(0.6))
    out = outlined(layer_poly(body, MG), 1.0)
    soft(out, body, [([(cx - 4, 40), (cx + 18, 140)], (90, 110, 170, 110))])
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(cx - 4, 34), (cx, 18), (cx + 4, 34)]), fill=(30, 30, 34, 255), outline=OL)
    d.rectangle(sc([(cx - 5, 10), (cx + 5, 18)]), fill=(222, 178, 60, 255), outline=OL)
    for s in (-1, 1): eye(d, cx + s * 7, 42, 2.0, iris=(14, 10, 8, 255))
    return im


# ---------------- the bleeding-heart dove
DV, DVD, DVL = (132, 146, 170, 255), (78, 88, 112, 255), (182, 192, 210, 255)
RED, PINK = (204, 26, 36, 255), (226, 132, 150, 255)


def dove_side(rnd):
    cx, cy = 112, 120
    body = blob(cx, cy, 44, 34, 64)
    im = new(); d = ImageDraw.Draw(im)
    tailfan(d, cx - 36, cy - 2, 24, 34, DVD, DVL, 9)
    fan(d, cx + 4, cy + 26, 70, 120, 18, PINK, (180, 90, 110, 255))   # far pelvic (a pink foot)
    out = outlined(layer_poly(body, DV), 1.0)
    br = new(); bd = ImageDraw.Draw(br)
    bd.ellipse(sc([(cx - 6, cy - 14), (cx + 52, cy + 40)]), fill=WHT)
    # the red splash, as if stabbed: a drop and runnels
    bd.polygon(sc(spline([(cx + 28, cy + 2), (cx + 36, cy + 8), (cx + 34, cy + 18), (cx + 26, cy + 20), (cx + 22, cy + 12)], 20)), fill=RED)
    bd.line(sc([(cx + 28, cy + 18), (cx + 26, cy + 30)]), fill=RED, width=lw(1.6))
    bd.line(sc([(cx + 32, cy + 16), (cx + 33, cy + 25)]), fill=RED, width=lw(1.2))
    out.alpha_composite(clip_to(br.filter(ImageFilter.GaussianBlur(0.6 * S)), body))
    soft(out, body, [([(cx - 50, cy - 40), (cx + 30, cy - 10)], (50, 60, 90, 120)), ([(cx - 20, cy + 14), (cx + 40, cy + 40)], (255, 255, 255, 60))])
    # scales on the rump, under the feathers
    sl = new(); sld = ImageDraw.Draw(sl)
    for row in range(5):
        for k in range(4):
            x, y = cx - 40 + k * 8 + (row % 2) * 4, cy - 14 + row * 7
            sld.arc(sc([(x - 4, y - 4), (x + 4, y + 4)]), 90, 270, fill=DVD, width=lw(0.6))
    out.alpha_composite(clip_to(sl, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the wing as a soft fan fin, spotted dark like a ground dove's
    fan(d, cx + 6, cy - 6, 160, 215, 34, DVD, DVL, 7)
    for (x, y) in ((cx - 16, cy - 14), (cx - 8, cy - 22), (cx - 22, cy - 4)):
        d.ellipse(sc([(x - 2.2, y - 1.6), (x + 2.2, y + 1.6)]), fill=(40, 40, 56, 255))
    # the dorsal fin
    d.polygon(sc([(cx + 2, cy - 32), (cx - 14, cy - 46), (cx - 26, cy - 30)]), fill=DVD, outline=OL)
    # head: small, with a short dark beak-mouth, the eye, gills
    d.polygon(sc([(cx + 42, cy - 12), (cx + 54, cy - 9), (cx + 42, cy - 5)]), fill=(56, 46, 50, 255), outline=OL)
    eye(d, cx + 32, cy - 14, 3.0, iris=(110, 20, 20, 255))
    for k in range(3): d.line(sc(spline([(cx + 20 - k * 4, cy - 14), (cx + 18 - k * 4, cy - 4), (cx + 20 - k * 4, cy + 6)], 6)), fill=DVD, width=lw(1.0))
    fan(d, cx + 12, cy + 28, 70, 125, 20, PINK, (180, 90, 110, 255))  # near pelvic: the pink foot
    return im


def dove_top(rnd):
    cx, cy = 112, 114
    body = blob(cx, cy, 34, 44, 64)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc([(cx - 4, cy + 38), (cx - 28, cy + 70), (cx, cy + 62), (cx + 28, cy + 70), (cx + 4, cy + 38)]), fill=DVD, outline=OL)
    for k in range(7): d.line(sc([(cx, cy + 42), (cx - 26 + k * 8.7, cy + 68)]), fill=DVL, width=lw(0.7))
    fan(d, cx + 26, cy - 2, -40, 40, 28, DVD, DVL)
    fan(d, cx - 26, cy - 2, 140, 220, 28, DVD, DVL)
    out = outlined(layer_poly(body, DV), 1.0)
    soft(out, body, [([(cx - 12, cy - 44), (cx + 30, cy + 40)], (210, 220, 236, 110))])
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for (x, y) in ((cx - 18, cy + 4), (cx + 18, cy + 4), (cx - 14, cy + 16), (cx + 14, cy + 16)):
        d.ellipse(sc([(x - 2.4, y - 1.8), (x + 2.4, y + 1.8)]), fill=(40, 40, 56, 255))
    d.polygon(sc([(cx - 3, cy - 42), (cx, cy - 52), (cx + 3, cy - 42)]), fill=(56, 46, 50, 255), outline=OL)
    d.ellipse(sc([(cx - 5, cy - 40), (cx + 5, cy - 32)]), fill=RED)   # the splash shows at the throat from above
    for s in (-1, 1): eye(d, cx + s * 12, cy - 30, 2.4, iris=(110, 20, 20, 255))
    d.polygon(sc([(cx - 2, cy - 18), (cx, cy + 20), (cx + 2, cy - 18)]), fill=DVD)
    return im


save_all('Fish_Pit_NegativeSquid', zebra_side(random.Random(5681)), zebra_top(random.Random(5681)))
save_all('Fish_Pit_ChambermaidCuttle', magpie_side(random.Random(5682)), magpie_top(random.Random(5682)))
save_all('Fish_Pit_HeartJelly', dove_side(random.Random(5683)), dove_top(random.Random(5683)))
print('ok')
