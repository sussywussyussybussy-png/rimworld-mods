# The Last Express (leviathan 38, the drowned railway station, 14 Dec): an oarfish as long as a train, silver and
# soot-black, its long body in an S as it runs, marked off in panels like carriages with a lit window in each, a crimson
# crest of dorsal rays the whole length of it like a funnel's smoke, a blunt black head with a lamp on it (the lure grown
# into a headlamp) and a jaw of teeth set like a cowcatcher. Also its headlamp on the station's name board, as a plaque
# (OS_PitLastExpressLamp), and its two dishes: last express kabayaki (long glazed pieces laid like sleepers on a board)
# and last express usuzukuri (slices thin as tickets fanned round a black plate like a clock face).
#   python art_lastexpress.py <OpenSeas Textures>
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_undertaker.py')).read()
exec(src[src.index("import sys"):src.index("def scars(")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

SILV, SILVD, SILVL = (176, 186, 198, 255), (96, 104, 118, 255), (226, 232, 240, 255)
SOOT, SOOTD = (44, 44, 52, 255), (22, 22, 28, 255)
CRIM, CRIMD = (196, 40, 52, 255), (120, 20, 30, 255)
LAMP, LAMPL = (255, 210, 110, 255), (255, 244, 200, 255)
WIN = (255, 200, 96, 255)


def lw(w): return max(1, int(w * S))


def layer_poly(pts, col):
    l = new(); ImageDraw.Draw(l).polygon(sc(pts), fill=col); return l


def glow(im, pts, col, r, blur=4):
    g = new(); gd = ImageDraw.Draw(g)
    for (x, y) in pts: gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col)
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(blur * S)))


def frame(spine, ws):
    """Points along the spine with the unit normal and the half-width at each."""
    n = len(spine); out = []
    for i in range(n):
        a = spine[max(0, i - 1)]; b = spine[min(n - 1, i + 1)]
        tx, ty = b[0] - a[0], b[1] - a[1]; L = math.hypot(tx, ty) or 1
        f = i / (n - 1) * (len(ws) - 1); k = min(int(f), len(ws) - 2)
        w = ws[k] + (ws[k + 1] - ws[k]) * (f - k)
        out.append((spine[i], (-ty / L, tx / L), w / 2.0))
    return out


def express(spine, ws, rnd, up_sign, ridge=False):
    """The ribbon body on a spine (head first): crest on the side of the normal with up_sign, panels and windows."""
    im = new(); d = ImageDraw.Draw(im)
    fr = frame(spine, ws)
    top = [(p[0] + nx * w * up_sign, p[1] + ny * w * up_sign) for (p, (nx, ny), w) in fr]
    bot = [(p[0] - nx * w * up_sign, p[1] - ny * w * up_sign) for (p, (nx, ny), w) in fr]
    # the crest: crimson rays the whole length, longest just behind the head
    crest = []
    for i, (p, (nx, ny), w) in enumerate(fr):
        t = i / (len(fr) - 1)
        L = (16 if t < 0.12 else 11) * (1 - t * 0.5) + (3 if i % 2 else 0)
        crest.append((p[0] + nx * (w + L) * up_sign, p[1] + ny * (w + L) * up_sign))
    if not ridge:
        d.polygon(sc(top[2:] + crest[::-1][:-2]), fill=CRIM, outline=OL)
        for i in range(3, len(fr), 2):
            d.line(sc([top[i], crest[i]]), fill=CRIMD, width=lw(0.8))
    body = top + bot[::-1]
    out = outlined(layer_poly(body, SILV), 1.1)
    # soot along the back, silver below
    sh = new(); sd = ImageDraw.Draw(sh)
    back = [(p[0] + nx * w * 0.2 * up_sign, p[1] + ny * w * 0.2 * up_sign) for (p, (nx, ny), w) in fr]
    sd.polygon(sc(top + back[::-1]), fill=SOOT)
    out.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(1.2 * S)), body))
    hl = new(); hd = ImageDraw.Draw(hl)
    low = [(p[0] - nx * w * 0.55 * up_sign, p[1] - ny * w * 0.55 * up_sign) for (p, (nx, ny), w) in fr]
    hd.line(sc(low), fill=SILVL, width=lw(2.4))
    out.alpha_composite(clip_to(hl.filter(ImageFilter.GaussianBlur(1 * S)), body))
    # the carriages: a seam across every few points and a lit window in each panel
    pn = new(); pd = ImageDraw.Draw(pn)
    wins = []
    step = 5
    for i in range(step + 2, len(fr) - 4, step):
        (p, (nx, ny), w) = fr[i]
        pd.line(sc([(p[0] + nx * w * 1.1, p[1] + ny * w * 1.1), (p[0] - nx * w * 1.1, p[1] - ny * w * 1.1)]), fill=SOOTD, width=lw(1.2))
        j = i + step // 2
        if j < len(fr) - 3:
            (q, (mx, my), v) = fr[j]
            c = (q[0] - mx * v * 0.05 * up_sign, q[1] - my * v * 0.05 * up_sign)
            wins.append((c, v))
    out.alpha_composite(clip_to(pn, body))
    im.alpha_composite(out)
    if ridge:   # seen from above, the crest is a red ridge down the middle of the back, the rays fanning a little either side
        d = ImageDraw.Draw(im)
        for i, (p, (nx, ny), w) in enumerate(fr[2:]):
            if i % 2 == 0:
                for sgn in (-1, 1): d.line(sc([p, (p[0] + nx * sgn * w * 0.55, p[1] + ny * sgn * w * 0.55)]), fill=CRIMD, width=lw(0.9))
        d.line(sc([q[0] for q in fr[2:]]), fill=OL, width=lw(3.6)); d.line(sc([q[0] for q in fr[2:]]), fill=CRIM, width=lw(2.2))
    glow(im, [c for (c, v) in wins], (255, 190, 90, 120), 6, 3)
    d = ImageDraw.Draw(im)
    for (c, v) in wins:
        r = max(2.8, v * 0.52)
        d.rounded_rectangle(sc([(c[0] - r, c[1] - r * 0.7), (c[0] + r, c[1] + r * 0.7)]), radius=max(1, int(r * 0.4 * S)), fill=WIN, outline=SOOTD, width=lw(0.8))
        d.line(sc([(c[0] - r * 0.6, c[1] - r * 0.3), (c[0] - r * 0.1, c[1] - r * 0.3)]), fill=LAMPL, width=lw(0.8))
    # the tail: a thin red streamer
    (p, (nx, ny), w) = fr[-1]; (p2, _, _) = fr[-3]
    ux, uy = p[0] - p2[0], p[1] - p2[1]; L = math.hypot(ux, uy) or 1; ux, uy = ux / L, uy / L
    pts = spline([p, (p[0] + ux * 8 + nx * 3, p[1] + uy * 8 + ny * 3), (p[0] + ux * 16 - nx * 2, p[1] + uy * 16 - ny * 2), (p[0] + ux * 22, p[1] + uy * 22)], 6)
    d.line(sc(pts), fill=OL, width=lw(2.6)); d.line(sc(pts), fill=CRIM, width=lw(1.4))
    return im, fr


def head(im, fr, up_sign, side):
    """The blunt black head with the headlamp on its stalk and the cowcatcher jaw."""
    d = ImageDraw.Draw(im)
    (p, (nx, ny), w) = fr[0]; (p2, _, _) = fr[3]
    ux, uy = p[0] - p2[0], p[1] - p2[1]; L = math.hypot(ux, uy) or 1; ux, uy = ux / L, uy / L
    hx, hy = p[0] - ux * 4, p[1] - uy * 4
    r = w * 1.25
    d.ellipse(sc([(hx - r, hy - r), (hx + r, hy + r)]), fill=SOOT, outline=OL, width=lw(1.2))
    upx, upy = nx * up_sign, ny * up_sign
    if side:
        # the cowcatcher jaw: underslung, a row of teeth raked forward
        jaw = [(hx - upx * r * 0.1 + ux * r * 0.3, hy - upy * r * 0.1 + uy * r * 0.3), (hx + ux * r * 1.35 - upx * r * 0.35, hy + uy * r * 1.35 - upy * r * 0.35),
               (hx + ux * r * 0.9 - upx * r * 1.05, hy + uy * r * 0.9 - upy * r * 1.05), (hx - ux * r * 0.4 - upx * r * 0.9, hy - uy * r * 0.4 - upy * r * 0.9)]
        d.polygon(sc(jaw), fill=SOOTD, outline=OL)
        for k in range(6):
            t = k / 5.0
            bx = jaw[1][0] + (jaw[2][0] - jaw[1][0]) * t; by = jaw[1][1] + (jaw[2][1] - jaw[1][1]) * t
            tip = (bx + ux * 5 + upx * 3, by + uy * 5 + upy * 3)
            d.polygon(sc([(bx - upx * 1.6, by - upy * 1.6), tip, (bx + upx * 1.6 - ux * 1, by + upy * 1.6 - uy * 1)]), fill=SILVL, outline=OL)
        ex, ey = hx + ux * r * 0.25 + upx * r * 0.3, hy + uy * r * 0.25 + upy * r * 0.3
        eye(d, ex, ey, r * 0.24, iris=(200, 30, 30, 255))
        for k in range(3):
            gx, gy = hx - ux * r * (0.55 + k * 0.18), hy - uy * r * (0.55 + k * 0.18)
            d.line(sc([(gx + upx * r * 0.5, gy + upy * r * 0.5), (gx - upx * r * 0.6, gy - upy * r * 0.6)]), fill=SOOTD, width=lw(1))
    else:
        for s in (-1, 1):
            ex, ey = hx + ux * r * 0.3 + nx * s * r * 0.55, hy + uy * r * 0.3 + ny * s * r * 0.55
            eye(d, ex, ey, r * 0.2, iris=(200, 30, 30, 255))
        for k in range(5):
            t = (k - 2) / 2.0
            bx, by = hx + ux * r * 0.95 + nx * t * r * 0.7, hy + uy * r * 0.95 + ny * t * r * 0.7
            d.polygon(sc([(bx - nx * 1.6, by - ny * 1.6), (bx + ux * 5, by + uy * 5), (bx + nx * 1.6, by + ny * 1.6)]), fill=SILVL, outline=OL)
    # the headlamp on its stalk, out ahead over the snout
    base = (hx + upx * r * 0.9, hy + upy * r * 0.9) if side else (hx + ux * r * 0.4, hy + uy * r * 0.4)
    tip = (base[0] + ux * r * 1.6 + upx * r * 0.9, base[1] + uy * r * 1.6 + upy * r * 0.9) if side else (base[0] + ux * r * 2.0, base[1] + uy * r * 2.0)
    mid = ((base[0] + tip[0]) / 2 + upx * r * 0.6, (base[1] + tip[1]) / 2 + upy * r * 0.6) if side else ((base[0] + tip[0]) / 2, (base[1] + tip[1]) / 2)
    stalk = spline([base, mid, tip], 8)
    d.line(sc(stalk), fill=OL, width=lw(3.2)); d.line(sc(stalk), fill=SOOT, width=lw(1.8))
    lr = r * 0.48
    glow(im, [tip], (255, 210, 110, 170), lr * 2.6, 5)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(tip[0] - lr, tip[1] - lr), (tip[0] + lr, tip[1] + lr)]), fill=LAMP, outline=OL, width=lw(1))
    d.ellipse(sc([(tip[0] - lr * 0.5, tip[1] - lr * 0.55), (tip[0] + lr * 0.1, tip[1] - lr * 0.0)]), fill=LAMPL)
    # a beam ahead of it
    beam = new(); bd = ImageDraw.Draw(beam)
    bd.polygon(sc([tip, (tip[0] + ux * 18 + nx * 7, tip[1] + uy * 18 + ny * 7), (tip[0] + ux * 18 - nx * 7, tip[1] + uy * 18 - ny * 7)]), fill=(255, 220, 140, 50))
    im.alpha_composite(beam.filter(ImageFilter.GaussianBlur(3 * S)))


def side_view():
    rnd = random.Random(9381)
    spine = [(168 - t * 5.8, 120 + math.sin(t / 26.0 * math.pi * 2.0) * 20 * min(1, t / 4.0)) for t in range(27)]
    im, fr = express(spine, [30, 26, 24, 22, 20, 16, 11, 6], rnd, 1)       # the normal of a right-to-left spine points up the frame
    head(im, fr, 1, True)
    return im


def top_view():
    rnd = random.Random(9382)
    spine = [(112 + math.sin(t / 26.0 * math.pi * 2.0) * 20 * min(1, t / 4.0), 56 + t * 5.8) for t in range(27)]
    im, fr = express(spine, [30, 26, 24, 22, 20, 16, 11, 6], rnd, 1, True)
    head(im, fr, 1, False)
    return im


# ---------------- the headlamp on the name board
def lamp_trophy():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).rounded_rectangle(sc([(8, 34), (122, 104)]), radius=6 * S, fill=(0, 0, 0, 120))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.rounded_rectangle(sc([(6, 32), (122, 100)]), radius=8 * S, fill=(30, 60, 120, 255), outline=OL, width=lw(1.6))   # the enamel board
    d.rounded_rectangle(sc([(12, 38), (116, 94)]), radius=5 * S, outline=(240, 240, 236, 255), width=lw(1.6))
    for k in range(10):                                                                   # the station's name in white, worn
        x = 22 + k * 8.4
        d.rectangle(sc([(x, 74), (x + 5, 86)]), fill=(232, 232, 226, 255))
    for (x, y) in [(28, 78), (54, 80), (86, 76)]: d.ellipse(sc([(x, y), (x + 4, y + 3)]), fill=(140, 90, 60, 255))   # rust chips
    # the lamp on its stalk, mounted across the top
    stalk = spline([(30, 60), (44, 44), (64, 40), (80, 46)], 8)
    d.line(sc(stalk), fill=OL, width=lw(4.4)); d.line(sc(stalk), fill=SOOT, width=lw(2.8))
    glow(im, [(88, 52)], (255, 210, 110, 190), 26, 6)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(76, 40), (100, 64)]), fill=LAMP, outline=OL, width=lw(1.4))
    d.ellipse(sc([(80, 44), (90, 52)]), fill=LAMPL)
    d.rounded_rectangle(sc([(46, 102), (82, 110)]), radius=1 * S, fill=(230, 196, 120, 255), outline=OL)      # the brass plate
    for k in range(5): d.line(sc([(50 + k * 6, 106), (54 + k * 6, 106)]), fill=(150, 116, 60, 255), width=lw(0.5))
    return im.resize((256, 256), Image.LANCZOS)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def kabayaki():
    rnd = random.Random(9383)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).rounded_rectangle(sc([(6, 30), (124, 112)]), radius=4 * S, fill=(20, 16, 14, 100))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.rounded_rectangle(sc([(4, 28), (122, 106)]), radius=4 * S, fill=(176, 130, 80, 255), outline=OL, width=lw(1.4))   # the long board
    for k in range(5): d.line(sc([(8, 40 + k * 14), (118, 42 + k * 14)]), fill=(140, 100, 60, 255), width=lw(0.7))
    for k in range(6):                                                                     # the pieces, laid like sleepers
        x = 14 + k * 17.5
        d.rounded_rectangle(sc([(x, 38), (x + 13, 96)]), radius=3 * S, fill=(120, 60, 30, 255), outline=OL, width=lw(1))
        for j in range(5): d.line(sc([(x + 2, 44 + j * 11), (x + 11, 47 + j * 11)]), fill=(70, 30, 16, 255), width=lw(1.4))   # the grill bars
        d.line(sc([(x + 3, 40), (x + 3, 94)]), fill=(200, 130, 70, 255), width=lw(1))        # the shine of the glaze
        for j in range(2): d.line(sc([(x + 4 + j * 5, 34), (x + 4 + j * 5, 100)]), fill=(220, 200, 160, 255), width=lw(0.8))   # the skewers
    d.line(sc([(10, 67), (116, 67)]), fill=(90, 120, 50, 255), width=lw(2.2))               # sansho down the middle, the rail
    for _ in range(30):
        x = rnd.uniform(12, 114); d.point(sc([(x, 67 + rnd.uniform(-2, 2))]), fill=(60, 90, 30, 255))
    dsave(im, 'SignatureLastExpress')


def usuzukuri():
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(8, 14), (124, 124)]), fill=(20, 20, 30, 100))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(6, 10), (122, 120)]), fill=(24, 24, 28, 255), outline=OL, width=lw(1.4))   # the black plate
    d.ellipse(sc([(12, 16), (116, 114)]), outline=(60, 60, 70, 255), width=lw(0.8))
    cx, cy = 64, 65
    for k in range(12):                                                                    # slices thin as tickets, round like a clock face
        a = k / 12.0 * 2 * math.pi
        u = (math.cos(a), math.sin(a)); v = (-u[1], u[0])
        r0, r1 = 16, 46
        pts = [(cx + u[0] * r0 + v[0] * 5, cy + u[1] * r0 + v[1] * 5), (cx + u[0] * r1 + v[0] * 6.5, cy + u[1] * r1 + v[1] * 6.5),
               (cx + u[0] * r1 - v[0] * 6.5, cy + u[1] * r1 - v[1] * 6.5), (cx + u[0] * r0 - v[0] * 5, cy + u[1] * r0 - v[1] * 5)]
        l = dnew(); ImageDraw.Draw(l).polygon(sc(pts), fill=(250, 232, 232, 140))
        im.alpha_composite(l)
        d = ImageDraw.Draw(im)
        d.line(sc([pts[0], pts[1]]), fill=(200, 196, 210, 255), width=lw(0.6))
        d.line(sc([(cx + u[0] * (r1 - 4) + v[0] * 2, cy + u[1] * (r1 - 4) + v[1] * 2), (cx + u[0] * (r1 - 10) - v[0] * 2, cy + u[1] * (r1 - 10) - v[1] * 2)]), fill=(150, 156, 170, 255), width=lw(0.6))
    d.ellipse(sc([(cx - 9, cy - 9), (cx + 9, cy + 9)]), fill=(240, 236, 226, 255), outline=OL)   # radish and chilli, the lamp
    d.ellipse(sc([(cx - 4, cy - 5), (cx + 3, cy + 2)]), fill=(232, 96, 50, 255))
    d.ellipse(sc([(98, 92), (112, 104)]), fill=(70, 40, 24, 255), outline=OL)              # ponzu
    dsave(im, 'SignatureLastExpressUsu')


save_all('Fish_Pit_LastExpress', side_view(), top_view())
lamp_trophy().save(os.path.join(T, 'Cesspit', 'PitLastExpressLamp.png'))
kabayaki()
usuzukuri()
print('ok')
