# The stratum's new life, LXIX (PitStratumLifeLXIX.cs): four night creatures for the fourth layer's natural places.
# The brine vent crab of the vents (a ghost-white crab, rust-stained legs, hairy claws holding a silver nugget), the
# cinder blenny of the lava (a charcoal blenny freckled ember-orange, frilled horns over big eyes, a long dorsal fin),
# the seep snailfish of the tar (a soft pale-pink jelly tadpole, little black eyes, a sucker disc under it) and the
# spring nudibranch of the sulphur (a yellow sea slug with white edges and a fringe of orange cerata).
#   python art_stratumlife69.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def glow(im, pts_cols, blur, clip=None):
    g = new(); gd = ImageDraw.Draw(g)
    for box, col in pts_cols: gd.ellipse(sc(box), fill=col)
    g = g.filter(ImageFilter.GaussianBlur(blur * S))
    im.alpha_composite(clip_to(g, clip) if clip else g)


def oval(cx, cy, rx, ry, a=0.0, n=28):
    ca, sa = math.cos(a), math.sin(a)
    return [(cx + math.cos(t) * rx * ca - math.sin(t) * ry * sa, cy + math.cos(t) * rx * sa + math.sin(t) * ry * ca)
            for t in [k * 2 * math.pi / n for k in range(n)]]


# ---------------- the brine vent crab
CW, CWD, CWL = (226, 224, 214, 255), (170, 164, 150, 255), (250, 248, 240, 255)
RUST, RUSTD = (176, 82, 40, 255), (120, 50, 24, 255)
SIL = (212, 218, 228, 255)


def leg(d, pts, rnd):
    d.line(sc(pts), fill=OL, width=lw(4.6))
    d.line(sc(pts), fill=CW, width=lw(3.0))
    for k in range(1, len(pts)):   # the rust stain creeping up from the tips
        if k >= len(pts) - 2:
            d.line(sc([pts[k - 1], pts[k]]), fill=RUST, width=lw(2.6))
        x, y = pts[k - 1]; d.ellipse(sc([(x - 1.8, y - 1.8), (x + 1.8, y + 1.8)]), fill=CWD)


def claw(d, x, y, s, ang, rnd, nugget=False):
    ca, sa = math.cos(ang), math.sin(ang)
    P = lambda u, v: (x + u * ca - v * sa, y + u * sa + v * ca)
    palm = spline([P(0, -7 * s), P(14 * s, -12 * s), P(28 * s, -9 * s), P(33 * s, 0), P(26 * s, 9 * s), P(10 * s, 10 * s), P(-1 * s, 5 * s), P(0, -7 * s)], 6)
    d.polygon(sc(palm), fill=CW, outline=OL)
    d.line(sc(spline([P(6 * s, 6 * s), P(18 * s, 8 * s), P(28 * s, 4 * s)], 6)), fill=CWD, width=lw(1.0))
    d.polygon(sc(spline([P(28 * s, -7 * s), P(42 * s, -12 * s), P(52 * s, -6 * s), P(50 * s, -3 * s), P(32 * s, -1 * s)], 6)), fill=CWL, outline=OL)
    d.polygon(sc(spline([P(28 * s, 6 * s), P(40 * s, 9 * s), P(48 * s, 4 * s), P(46 * s, 2 * s), P(32 * s, 1 * s)], 6)), fill=CWD, outline=OL)
    for k in range(9):   # the hairs on the claws, where the bacteria grow
        u = rnd.uniform(4, 28) * s; v = rnd.choice([-1, 1]) * rnd.uniform(6, 9) * s
        a0, b0 = P(u, v); a1, b1 = P(u + rnd.uniform(-3, 3), v * 1.6)
        d.line(sc([(a0, b0), (a1, b1)]), fill=(200, 190, 160, 255), width=lw(0.6))
    if nugget:
        nx, ny = P(52 * s, 0)
        nug = oval(nx + 2, ny, 6 * s, 5 * s, 0.4, 9)
        nug = [(px + rnd.uniform(-1.2, 1.2), py + rnd.uniform(-1.2, 1.2)) for px, py in nug]
        d.polygon(sc(nug), fill=SIL, outline=OL)
        d.ellipse(sc([(nx - 1, ny - 3), (nx + 2, ny)]), fill=(255, 255, 255, 255))


def crab_carapace(im, cx, cy, rx, ry, rnd):
    body = oval(cx, cy, rx, ry, 0, 36)
    body = [(px, py - (8 if py < cy - ry * 0.6 else 0) * 0) for px, py in body]
    out = outlined(layer_poly(body, CW), 1.0)
    soft(out, body, [([(cx - rx, cy + ry * 0.2), (cx + rx, cy + ry * 1.2)], CWD[:3] + (150,)), ([(cx - rx * 0.6, cy - ry), (cx + rx * 0.4, cy - ry * 0.2)], CWL[:3] + (180,))], 6)
    mottle(out, body, rnd, 20, [RUST[:3] + (70,), CWD[:3] + (90,)], 2, 5)
    st = new(); sd = ImageDraw.Draw(st)   # rust bleeding up from the rim
    for k in range(10):
        t = rnd.uniform(0, 2 * math.pi); px, py = cx + math.cos(t) * rx, cy + math.sin(t) * ry
        sd.ellipse(sc([(px - 9, py - 7), (px + 9, py + 7)]), fill=RUST[:3] + (120,))
    out.alpha_composite(clip_to(st.filter(ImageFilter.GaussianBlur(3 * S)), body))
    d = ImageDraw.Draw(out)
    d.arc(sc([(cx - rx * 0.5, cy - ry * 0.5), (cx + rx * 0.5, cy + ry * 0.7)]), 200, 340, fill=CWD, width=lw(1.0))
    d.line(sc([(cx, cy - ry * 0.3), (cx, cy + ry * 0.5)]), fill=CWD[:3] + (160,), width=lw(0.8))
    im.alpha_composite(out)


def crab_top(rnd):
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 118
    for s in (-1, 1):
        for k in range(4):
            a = math.radians(-30 + k * 26)
            x0, y0 = cx + s * 30, cy - 4 + k * 10
            p1 = (x0 + s * math.cos(a) * 34, y0 + math.sin(a) * 34 - 10)
            p2 = (p1[0] + s * math.cos(a + 0.6) * 30, p1[1] + math.sin(a + 0.6) * 30 + 8)
            leg(d, [(x0, y0), p1, p2], rnd)
        claw(d, cx + s * 22, cy - 30, 1.0, math.radians(-90 + s * 36), rnd, nugget=(s > 0))
    crab_carapace(im, cx, cy, 46, 36, rnd)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):   # pale eyes on short stalks: vent crabs are near enough blind
        d.line(sc([(cx + s * 8, cy - 32), (cx + s * 11, cy - 42)]), fill=CWD, width=lw(2.2))
        d.ellipse(sc([(cx + s * 11 - 3, cy - 45), (cx + s * 11 + 3, cy - 39)]), fill=(240, 230, 220, 255), outline=OL)
    return im


def crab_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 108, 112
    for k in range(4):   # far legs, darker, then near legs
        x0 = cx - 26 + k * 16
        leg(d, [(x0, cy + 6), (x0 - 30 + k * 12, cy - 18), (x0 - 44 + k * 22, cy + 40)], rnd)
    crab_carapace(im, cx, cy, 52, 28, rnd)
    d = ImageDraw.Draw(im)
    for k in range(4):
        x0 = cx - 30 + k * 18
        leg(d, [(x0, cy + 16), (x0 - 26 + k * 14, cy - 6), (x0 - 40 + k * 24, cy + 50)], rnd)
    claw(d, cx + 44, cy + 2, 1.05, math.radians(-14), rnd, nugget=True)
    d.line(sc([(cx + 40, cy - 22), (cx + 46, cy - 34)]), fill=CWD, width=lw(2.2))
    d.ellipse(sc([(cx + 43, cy - 38), (cx + 50, cy - 31)]), fill=(240, 230, 220, 255), outline=OL)
    return im


# ---------------- the cinder blenny
BC, BCD, BCL = (58, 52, 54, 255), (30, 26, 28, 255), (96, 86, 84, 255)
EM, EML = (246, 120, 36, 255), (255, 200, 110, 255)


def blenny_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(186 - t * 6.2, 118 + math.sin(t / 25 * 3.0) * 4) for t in range(26)]
    top, bot, body = body_of(spine, [40, 42, 36, 30, 24, 16, 10], 0.24)
    tx, ty = spine[-1]
    tailfan(d, tx + 4, ty, 22, 28, BCD, EM, 8)
    # the long dorsal fin, edged in ember
    dor = [(160, at(top, 160)[1] + 2)] + [(156 - k * 8, at(top, 156 - k * 8)[1] - 13 - 3 * math.sin(k * 0.9)) for k in range(14)] + [(44, at(top, 44)[1] + 2)]
    d.polygon(sc(dor), fill=BCD, outline=OL)
    d.line(sc(dor[1:-1]), fill=EM, width=lw(1.6))
    an = [(122, at(bot, 122)[1] - 2)] + [(118 - k * 8, at(bot, 118 - k * 8)[1] + 10) for k in range(9)] + [(48, at(bot, 48)[1] - 2)]
    d.polygon(sc(an), fill=BCD, outline=OL)
    out = outlined(layer_poly(body, BC), 1.0)
    soft(out, body, [([(40, 120), (200, 160)], BCL[:3] + (150,))], 5)
    fr = new(); fd = ImageDraw.Draw(fr)
    for _ in range(40):   # the ember freckles
        x, y = rnd.uniform(40, 186), rnd.uniform(86, 146); r = rnd.uniform(1.4, 3.2)
        fd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice([EM, EM, EML]))
    out.alpha_composite(clip_to(fr, body))
    im.alpha_composite(out)
    glow(im, [([(60, 100), (190, 140)], EM[:3] + (50,))], 8)
    d = ImageDraw.Draw(im)
    hx, hy = max(top + bot, key=lambda q: q[0])
    fan(d, hx - 34, hy + 10, 100, 200, 22, EM[:3] + (210,), BCD, 9)
    ex, ey = hx - 14, hy - 12
    for k in range(4):   # the frilled horn over the eye
        a = math.radians(-120 + k * 18)
        d.line(sc([(ex, ey - 6), (ex + math.cos(a) * 14, ey - 6 + math.sin(a) * 14)]), fill=EM, width=lw(1.4))
    d.ellipse(sc([(ex - 8, ey - 8), (ex + 8, ey + 8)]), fill=BCD, outline=OL)
    eye(d, ex, ey, 6.4, iris=(230, 160, 40, 255))
    d.arc(sc([(hx - 12, hy - 2), (hx + 2, hy + 12)]), 20, 140, fill=OL, width=lw(1.3))   # the blunt blenny face
    return im


def blenny_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    for s in (-1, 1): fan(d, cx + s * 14, 66, 180 if s < 0 else -40, 220 if s < 0 else 0, 28, EM[:3] + (210,), BCD, 9)
    d.polygon(sc([(cx, 186), (cx - 18, 214), (cx, 206), (cx + 18, 214)]), fill=BCD, outline=OL)
    spine = [(cx, 34 + t * 6.0) for t in range(26)]
    tp, bt = nosed(spine, [34, 36, 30, 24, 18, 12, 8], 0.24)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, BC), 1.0)
    fr = new(); fd = ImageDraw.Draw(fr)
    for _ in range(30):
        x, y = rnd.uniform(cx - 20, cx + 20), rnd.uniform(40, 186); r = rnd.uniform(1.4, 3)
        fd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice([EM, EML]))
    out.alpha_composite(clip_to(fr, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    d.line(sc([(cx, 60), (cx, 182)]), fill=EM, width=lw(2.0))
    for s in (-1, 1):
        for k in range(3):
            a = math.radians(-90 + s * (20 + k * 16))
            d.line(sc([(cx + s * 11, 44), (cx + s * 11 + math.cos(a) * 12, 44 + math.sin(a) * 12)]), fill=EM, width=lw(1.3))
        eye(d, cx + s * 11, 48, 5, iris=(230, 160, 40, 255))
    return im


# ---------------- the seep snailfish
SN, SND, SNL = (244, 190, 200, 190), (210, 130, 150, 230), (255, 230, 236, 210)


def snail_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(176 - t * 6.0, 110 + math.sin(t / 25 * 2.6) * 8 + t * 0.4) for t in range(26)]
    ws = [54, 58, 46, 30, 18, 10, 4]
    top, bot, body = body_of(spine, ws, 0.36)
    # the soft fin that runs all round the tail, as snailfish have
    t2, b2, fin = body_of(spine, [0, 30, 40, 34, 26, 20, 14], 0.36)
    tip = spine[-1]
    fin = [p for p in t2[6:]] + [(tip[0] - 14, tip[1])] + [p for p in b2[6:]][::-1]
    d.polygon(sc(spline(fin, 4)), fill=SND[:3] + (120,), outline=SND)
    for i in range(8, 25, 2):
        d.line(sc([spine[i], t2[i]]), fill=SND[:3] + (90,), width=lw(0.6)); d.line(sc([spine[i], b2[i]]), fill=SND[:3] + (90,), width=lw(0.6))
    out = outlined(layer_poly(body, SN), 1.0)
    soft(out, body, [([(110, 70), (190, 110)], SNL[:3] + (170,)), ([(60, 120), (190, 160)], SND[:3] + (110,))], 7)
    g = new(); gd = ImageDraw.Draw(g)   # the gut and liver seen through the jelly
    gd.ellipse(sc([(118, 104), (148, 126)]), fill=(170, 70, 90, 150))
    out.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(3 * S)), body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    hx, hy = max(top + bot, key=lambda q: q[0])
    # the sucker disc under the throat
    d.ellipse(sc([(hx - 44, at(bot, hx - 34)[1] - 6), (hx - 22, at(bot, hx - 34)[1] + 6)]), fill=SNL, outline=SND)
    d.ellipse(sc([(hx - 38, at(bot, hx - 34)[1] - 3), (hx - 28, at(bot, hx - 34)[1] + 3)]), outline=SND, width=lw(0.8))
    fan(d, hx - 38, hy + 6, 120, 200, 20, SNL[:3] + (170,), SND, 7)
    d.ellipse(sc([(hx - 20, hy - 16), (hx - 12, hy - 8)]), fill=(20, 12, 16, 255))
    d.ellipse(sc([(hx - 18, hy - 15), (hx - 16, hy - 13)]), fill=(255, 255, 255, 255))
    d.arc(sc([(hx - 12, hy - 2), (hx + 2, hy + 10)]), 30, 150, fill=SND, width=lw(1.2))
    return im


def snail_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    for s in (-1, 1): fan(d, cx + s * 18, 78, 180 if s < 0 else -30, 220 if s < 0 else 0, 26, SNL[:3] + (170,), SND, 7)
    spine = [(cx + math.sin(t / 25 * 3) * 6 * (t / 25), 36 + t * 6.6) for t in range(26)]
    tp, bt = nosed(spine, [40, 42, 32, 22, 14, 9, 5], 0.36)
    body = poly(tp, bt)
    t2, b2 = nosed(spine, [0, 30, 30, 26, 22, 18, 14], 0.36)
    fin = t2[8:] + [(spine[-1][0], spine[-1][1] + 12)] + b2[8:][::-1]
    d.polygon(sc(spline(fin, 4)), fill=SND[:3] + (110,), outline=SND)
    out = outlined(layer_poly(body, SN), 1.0)
    soft(out, body, [([(cx - 20, 40), (cx + 20, 110)], SNL[:3] + (170,))], 7)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        d.ellipse(sc([(cx + s * 16 - 4, 50), (cx + s * 16 + 4, 58)]), fill=(20, 12, 16, 255))
    return im


# ---------------- the spring nudibranch
NY, NYD, NYW = (244, 212, 50, 255), (190, 150, 20, 255), (255, 250, 230, 255)
CER, CERD = (246, 130, 30, 255), (190, 80, 16, 255)


def nudi(im, spine, ws, rnd, top_view):
    d = ImageDraw.Draw(im)
    top, bot, body = body_of(spine, ws, 0.4)
    # the white skirt edge (mantle), a little wider than the body
    t2, b2, skirt = body_of(spine, [w + 5 for w in ws], 0.4)
    d.polygon(sc(skirt), fill=NYW, outline=OL)
    out = outlined(layer_poly(body, NY), 1.0)
    soft(out, body, [([(min(p[0] for p in body), min(p[1] for p in body)), (max(p[0] for p in body), (min(p[1] for p in body) + max(p[1] for p in body)) / 2)], (255, 240, 140, 150))], 6)
    mottle(out, body, rnd, 16, [NYW[:3] + (120,), NYD[:3] + (80,)], 1.5, 3)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the cerata: finger plumes in rows down the back, orange tipped white
    n = len(spine)
    for i in range(4, n - 4, 3):
        cx, cy = spine[i]
        for side in ((-1, 1) if top_view else (0,)):
            for k in range(3 if top_view else 2):
                if top_view:
                    x0, y0 = cx + side * (3 + k * 5), cy + k * 2
                    x1, y1 = x0 + side * (6 + k * 2) + rnd.uniform(-1.5, 1.5), y0 + 7 + rnd.uniform(-2, 2)
                else:
                    tx, ty = top[i]
                    x0, y0 = tx + (k - 0.5) * 6, ty + 6
                    x1, y1 = x0 + 6 + rnd.uniform(-2, 3), ty - 10 - rnd.uniform(0, 5)
                d.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=lw(6.4))
                d.line(sc([(x0, y0), (x1, y1)]), fill=CER, width=lw(4.6))
                d.line(sc([(x0, y0), ((x0 + x1) / 2, (y0 + y1) / 2)]), fill=CERD, width=lw(2.4))
                d.ellipse(sc([(x1 - 2.2, y1 - 2.2), (x1 + 2.2, y1 + 2.2)]), fill=NYW, outline=OL)
    return top, bot


def nudi_side(rnd):
    im = new()
    spine = [(186 - t * 6.4, 126 - 6 * math.sin(t / 25 * math.pi)) for t in range(26)]
    top, bot = nudi(im, spine, [22, 30, 30, 26, 20, 12, 4], rnd, False)
    d = ImageDraw.Draw(im)
    hx, hy = spine[0]
    for k in (0, 1):   # rhinophores and the oral tentacle
        d.line(sc([(hx - 8 - k * 6, hy - 14), (hx - 2 - k * 8, hy - 34)]), fill=OL, width=lw(4.6))
        d.line(sc([(hx - 8 - k * 6, hy - 14), (hx - 2 - k * 8, hy - 34)]), fill=CERD, width=lw(3.0))
        d.ellipse(sc([(hx - 2 - k * 8 - 2.4, hy - 34 - 2.4), (hx - 2 - k * 8 + 2.4, hy - 34 + 2.4)]), fill=CERD, outline=OL)
    d.line(sc([(hx, hy + 2), (hx + 16, hy + 10)]), fill=NYD, width=lw(2.4))
    return im


def nudi_top(rnd):
    im = new()
    spine = [(112 + math.sin(t / 25 * math.pi * 1.2) * 8, 28 + t * 7.0) for t in range(26)]
    nudi(im, spine, [22, 30, 30, 26, 20, 12, 4], rnd, True)
    d = ImageDraw.Draw(im)
    hx, hy = spine[0]
    for s in (-1, 1):
        d.line(sc([(hx + s * 6, hy + 8), (hx + s * 12, hy - 10)]), fill=OL, width=lw(4.6))
        d.line(sc([(hx + s * 6, hy + 8), (hx + s * 12, hy - 10)]), fill=CERD, width=lw(3.0))
        d.line(sc([(hx + s * 10, hy + 2), (hx + s * 24, hy - 2)]), fill=NYD, width=lw(2.2))
    return im


save_all('Fish_Pit_VentCrab', crab_side(random.Random(6901)), crab_top(random.Random(6901)))
save_all('Fish_Pit_CinderBlenny', blenny_side(random.Random(6902)), blenny_top(random.Random(6902)))
save_all('Fish_Pit_SeepSnailfish', snail_side(random.Random(6903)), snail_top(random.Random(6903)))
save_all('Fish_Pit_SpringNudibranch', nudi_side(random.Random(6904)), nudi_top(random.Random(6904)))
