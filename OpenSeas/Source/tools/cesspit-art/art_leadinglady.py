# The Leading Lady (leviathan 44, the drowned theatre, 14 Dec): a lionfish longer than the stage is deep, banded cream and
# claret from nose to tail like a striped costume, her pectoral fins two great fans of feathered rays held out like a
# boa, a crown of long venomous spines down her back, a plume over each eye like an aigrette. Also one of her fans spread
# on a gilt frame with her name card (OS_PitLeadingLadyFan), and her two dishes: leading lady karaage (fried fillets, the
# crisp fins fanned round a black plate, ponzu, lemon) and leading lady usuzukuri (slices so thin the painted plate shows
# through, laid in a fan, momiji oroshi, ponzu).
#   python art_leadinglady.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

CL, CLD, CLL = (150, 26, 44, 255), (96, 14, 28, 255), (196, 70, 80, 255)
CR, CRD = (246, 232, 206, 255), (214, 194, 160, 255)
MEM = (240, 214, 200, 120)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def banded(d, a, b, w, n, c0=CL, c1=CR):
    # a ray or spine banded claret and cream along its length
    for k in range(n):
        t0, t1 = k / n, (k + 1) / n
        p0 = (a[0] + (b[0] - a[0]) * t0, a[1] + (b[1] - a[1]) * t0)
        p1 = (a[0] + (b[0] - a[0]) * t1, a[1] + (b[1] - a[1]) * t1)
        d.line(sc([p0, p1]), fill=c0 if k % 2 == 0 else c1, width=lw(w))


def fanfin(im, x, y, a0, a1, r, n, rnd, mem=MEM, w=1.6, bands=7):
    # a lionfish's pectoral: separate feathered rays with a thin membrane between, longer in the middle
    l = new(); d = ImageDraw.Draw(l)
    tips = []
    for k in range(n):
        t = k / (n - 1)
        a = math.radians(a0 + (a1 - a0) * t)
        rr = r * (0.7 + 0.3 * math.sin(t * math.pi)) * rnd.uniform(0.92, 1.05)
        tips.append((x + math.cos(a) * rr, y + math.sin(a) * rr))
    d.polygon(sc([(x, y)] + [(x + (tx - x) * 0.82, y + (ty - y) * 0.82) for tx, ty in tips]), fill=mem)
    for tx, ty in tips:
        d.line(sc([(x, y), (tx, ty)]), fill=OL, width=lw(w + 1.0))
        banded(d, (x, y), (tx, ty), w, bands)
        for s in (-1, 1):   # the feathering at the ray's end
            ux, uy = tx - x, ty - y; L = math.hypot(ux, uy) or 1
            px, py = -uy / L * s, ux / L * s
            for j in range(3):
                fx, fy = x + ux * (0.7 + j * 0.1), y + uy * (0.7 + j * 0.1)
                d.line(sc([(fx, fy), (fx + px * 3 + ux / L * 2, fy + py * 3 + uy / L * 2)]), fill=CR, width=lw(0.6))
    im.alpha_composite(l)


def plume(d, x, y, ang, L):
    pts = [(x, y), (x + math.cos(ang) * L * 0.5, y + math.sin(ang) * L * 0.5 - 2), (x + math.cos(ang) * L, y + math.sin(ang) * L)]
    sp = spline(pts, 6)
    d.line(sc(sp), fill=CRD, width=lw(1.4))
    for k in range(2, len(sp), 2):
        px, py = sp[k]
        d.line(sc([(px, py), (px - 3, py - 3)]), fill=CR, width=lw(0.7)); d.line(sc([(px, py), (px + 3, py - 3)]), fill=CR, width=lw(0.7))


def stripes(out, body, x0, x1, step, rnd, tilt=0.25, vertical=True):
    g = new(); gd = ImageDraw.Draw(g)
    k = 0; x = x0
    while x < x1:
        w = step * (0.45 if k % 3 else 0.7)
        if vertical:
            gd.polygon(sc([(x, 0), (x + w, 0), (x + w + 224 * tilt, 224), (x + 224 * tilt, 224)]), fill=CL)
        else:
            gd.rectangle(sc([(0, x), (224, x + w)]), fill=CL)
        x += step; k += 1
    out.alpha_composite(clip_to(g, body))


def lady_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(176 - t * 4.4, 118 + (t / 25) ** 2 * 2) for t in range(26)]
    top, bot, body = body_of(spine, [42, 54, 52, 44, 32, 20, 12], 0.26)
    # the crown of spines down her back, each with its own strip of membrane
    for k in range(13):
        x = 156 - k * 6.4
        bx, by = at(top, x)
        h = 58 - abs(k - 4) * 3.2 + rnd.uniform(-4, 4)
        tx, ty = bx - 10 - k * 0.8, by - h
        d.polygon(sc([(bx, by + 2), (tx, ty), (tx - 3, ty + h * 0.5), (bx - 5, by + 2)]), fill=MEM)
        d.line(sc([(bx, by + 2), (tx, ty)]), fill=OL, width=lw(2.4))
        banded(d, (bx, by + 2), (tx, ty), 1.4, 6)
    # the soft rear dorsal, the anal fin and the rounded tail, spotted
    tx, ty = spine[-1]
    rd = [(at(top, 98)[0], at(top, 98)[1] + 2), (90, at(top, 90)[1] - 24), (76, at(top, 76)[1] - 20), (70, at(top, 70)[1] + 2)]
    d.polygon(sc(rd), fill=(240, 220, 210, 170), outline=OL)
    an = [(104, at(bot, 104)[1] - 2), (94, at(bot, 94)[1] + 24), (78, at(bot, 78)[1] + 18), (72, at(bot, 72)[1] - 2)]
    d.polygon(sc(an), fill=(240, 220, 210, 170), outline=OL)
    d.pieslice(sc([(tx - 24, ty - 28), (tx + 28, ty + 28)]), 110, 250, fill=(240, 220, 210, 190), outline=OL)
    for poly_, n in ((rd, 10), (an, 8)):
        xs = [p[0] for p in poly_]; ys = [p[1] for p in poly_]
        for _ in range(n): x, y = rnd.uniform(min(xs) + 2, max(xs) - 2), rnd.uniform(min(ys) + 3, max(ys) - 3); d.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=CLD)
    for _ in range(16):
        a = math.radians(rnd.uniform(120, 240)); r = rnd.uniform(8, 22)
        x, y = tx + 2 + math.cos(a) * r, ty + math.sin(a) * r
        d.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=CLD)
    out = outlined(layer_poly(body, CR), 1.0)
    stripes(out, body, 50, 186, 11, rnd, -0.12)
    soft(out, body, [([(60, 92), (180, 108)], CLD[:3] + (90,)), ([(70, 128), (180, 146)], (255, 250, 240, 110))], 5)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    hx, hy = max(top + bot, key=lambda q: q[0])
    d.line(sc([(hx, hy + 2), (hx - 12, hy + 4)]), fill=OL, width=lw(1.2))
    for k in range(3): d.line(sc([(hx - 4 - k * 5, hy + 6), (hx - 2 - k * 5, hy + 12)]), fill=CR, width=lw(1.0))   # the little tassels under the chin
    eye(d, hx - 18, hy - 10, 5, iris=(120, 20, 30, 255))
    plume(d, hx - 18, hy - 15, math.radians(-110), 22)
    plume(d, hx - 14, hy - 14, math.radians(-80), 18)
    # the great fan, held out back and down like a boa, over the body
    fanfin(im, hx - 36, hy + 10, 62, 168, 78, 14, rnd)
    return im


def lady_top(rnd):
    cx = 112
    im = new()
    # the two fans spread wide either side, like a boa held out
    fanfin(im, cx - 10, 84, 100, 250, 92, 14, rnd)
    fanfin(im, cx + 10, 84, -70, 80, 92, 14, rnd)
    d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(cx - 5, 150), (cx - 20, 182), (cx - 14, 200), (cx, 194), (cx + 14, 200), (cx + 20, 182), (cx + 5, 150)], 6)), fill=(240, 220, 210, 190), outline=OL)
    spine = [(cx, 36 + t * 5.0) for t in range(26)]
    tp, bt = nosed(spine, [34, 40, 36, 28, 20, 12, 8], 0.24)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, CR), 1.0)
    stripes(out, body, 40, 176, 10, rnd, vertical=False)
    soft(out, body, [([(cx - 6, 40), (cx + 6, 170)], CLD[:3] + (110,))], 3)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for k in range(13):   # the spines seen end-on down the back, fanned a little each way
        y = 66 + k * 6.4
        s = 1 if k % 2 else -1
        banded(d, (cx, y), (cx + s * 8, y + 4), 1.6, 3)
    for s in (-1, 1):
        eye(d, cx + s * 12, 50, 4.4, iris=(120, 20, 30, 255))
        plume(d, cx + s * 12, 46, math.radians(-90 + s * 30), 18)
    return im


def fan_trophy():
    rnd = random.Random(4405)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).rectangle(sc([(10, 10), (122, 120)]), fill=(0, 0, 0, 120))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    GILT, GILTD, GILTL = (214, 170, 70, 255), (150, 110, 40, 255), (250, 220, 130, 255)
    d.rectangle(sc([(6, 6), (122, 116)]), fill=GILT, outline=OL, width=lw(1.4))
    for k in range(0, 116, 6):   # the moulding
        d.ellipse(sc([(6 + k - 1.4, 7), (6 + k + 1.4, 10)]), fill=GILTL); d.ellipse(sc([(6 + k - 1.4, 112), (6 + k + 1.4, 115)]), fill=GILTD)
    d.rectangle(sc([(14, 14), (114, 108)]), fill=(70, 12, 24, 255), outline=GILTD, width=lw(1.2))   # velvet
    l = Image.new('RGBA', (224 * S, 224 * S), (0, 0, 0, 0))
    fanfin(l, 112, 186, 192, 348, 150, 15, rnd, mem=(240, 214, 200, 170), w=2.6, bands=8)
    l = l.resize((128 * S, 128 * S), Image.LANCZOS)
    im.alpha_composite(l)
    d = ImageDraw.Draw(im)
    d.rectangle(sc([(42, 92), (86, 104)]), fill=(232, 200, 120, 255), outline=OL)    # the name card in its brass holder
    d.rectangle(sc([(45, 94), (83, 102)]), fill=(246, 238, 220, 255))
    d.line(sc([(48, 98), (74, 98)]), fill=(60, 50, 60, 255), width=lw(1.0))
    d.polygon(sc([(79, 95), (80, 97.5), (82.5, 97.5), (80.5, 99), (81.2, 101.5), (79, 100), (76.8, 101.5), (77.5, 99), (75.5, 97.5), (78, 97.5)]), fill=(200, 150, 40, 255))
    return im.resize((256, 256), Image.LANCZOS)


def karaage():
    rnd = random.Random(4403)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(10, 18), (124, 124)]), fill=(20, 16, 14, 120))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(6, 10), (122, 118)]), fill=(26, 22, 24, 255), outline=OL, width=lw(1.6))     # a black lacquer plate
    d.ellipse(sc([(14, 18), (114, 110)]), outline=(150, 30, 40, 255), width=lw(1.2))
    # the crisp fins fanned round the rim like her costume
    l = Image.new('RGBA', (224 * S, 224 * S), (0, 0, 0, 0))
    for k in range(6):
        a = -150 + k * 60
        fx, fy = 112 + math.cos(math.radians(a)) * 34, 112 + math.sin(math.radians(a)) * 30
        fanfin(l, fx, fy, a - 36, a + 36, 62, 9, rnd, mem=(220, 160, 80, 190), w=1.8, bands=5)
    im.alpha_composite(l.resize((128 * S, 128 * S), Image.LANCZOS))
    d = ImageDraw.Draw(im)
    for _ in range(7):   # the fried fillets, golden and craggy
        x, y = rnd.uniform(44, 84), rnd.uniform(44, 80); r = rnd.uniform(9, 13)
        pts = blob(x, y, r, r * 0.75, 24, lambda a: 1 + 0.12 * math.sin(a * 5 + x))
        d.polygon(sc(pts), fill=(206, 150, 70, 255), outline=OL)
        for _ in range(8):
            px, py = x + rnd.uniform(-r * 0.7, r * 0.7), y + rnd.uniform(-r * 0.5, r * 0.5)
            d.ellipse(sc([(px - 1.4, py - 1), (px + 1.4, py + 1)]), fill=rnd.choice([(236, 190, 110, 255), (170, 110, 50, 255)]))
    d.ellipse(sc([(88, 80), (108, 98)]), fill=(120, 70, 30, 255), outline=OL)     # ponzu
    d.pieslice(sc([(24, 76), (48, 100)]), 200, 340, fill=(250, 230, 90, 255), outline=OL)   # a lemon wedge
    return dsave(im, 'SignatureLeadingLady')


def usuzukuri():
    rnd = random.Random(4404)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(10, 18), (124, 124)]), fill=(20, 20, 30, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(6, 10), (122, 118)]), fill=(244, 240, 232, 255), outline=OL, width=lw(1.6))   # a painted plate
    pat = dnew(); pd = ImageDraw.Draw(pat)
    for k in range(10):   # its pattern, a ring of blue and red flourishes
        a = math.radians(k * 36)
        x, y = 64 + math.cos(a) * 30, 64 + math.sin(a) * 27
        pd.arc(sc([(x - 8, y - 8), (x + 8, y + 8)]), k * 36, k * 36 + 220, fill=(40, 70, 160, 255), width=lw(1.6))
        pd.ellipse(sc([(x - 2, y - 2), (x + 2, y + 2)]), fill=(180, 40, 50, 255))
    im.alpha_composite(pat)
    sl = dnew(); sd = ImageDraw.Draw(sl)
    n = 18
    for k in range(n):   # the slices, so thin the pattern shows through, laid in a fan round the plate
        a = math.radians(-200 + k * (220 / (n - 1)))
        x, y = 64 + math.cos(a) * 26, 66 + math.sin(a) * 23
        pts = blob(x, y, 13, 6, 30)
        c, s_ = math.cos(a + math.pi / 2), math.sin(a + math.pi / 2)
        pts = [(x + (px - x) * c - (py - y) * s_, y + (px - x) * s_ + (py - y) * c) for px, py in pts]
        sd.polygon(sc(pts), fill=(255, 222, 216, 150), outline=(200, 130, 130, 235))
        sd.line(sc([(x - c * 9, y - s_ * 9), (x + c * 9, y + s_ * 9)]), fill=(230, 160, 160, 170), width=lw(0.8))
    im.alpha_composite(sl)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(52, 54), (76, 76)]), fill=(120, 70, 30, 255), outline=OL)       # ponzu in the middle
    d.ellipse(sc([(80, 84), (92, 94)]), fill=(240, 120, 60, 255), outline=OL)      # momiji oroshi
    for k in range(5): d.line(sc([(84 + k * 2, 84), (88 + k * 2, 78)]), fill=(80, 160, 60, 255), width=lw(1.2))   # chives
    return dsave(im, 'SignatureLeadingLadyUsu')


save_all('Fish_Pit_LeadingLady', lady_side(random.Random(4401)), lady_top(random.Random(4402)))
fan_trophy().save(os.path.join(T, 'Cesspit', 'PitLeadingLadyFan.png'))
karaage()
usuzukuri()
print('ok')
