# Redraw 590: four more of the plainest fish.
#   the lamp jaw (was a dark round blob with a row of teeth: now a proper deep-sea angler, a humped black-brown body
#     rough with little skin spines and rows of pale sense pores, a lower jaw thrust out past the snout, two rows of
#     long glassy fangs leaning in, a dark red throat, a tiny bead of an eye, a low ragged crest down its back, dark
#     glassy rayed fins, and on a jointed rod off its brow the lure, a bulb lit yellow with filaments trailing),
#   the sleeper skate of the drowned railway station (was a plain brown kite: now a skate with a pointed snout, the
#     wings' edges rippling, the creosote brown grained like a sleeper and darker at the rims, two cream eyespots, a row
#     of pale thorns down the back and tail, two little dorsal fins near the tail's tip, the pelvic lobes at the back,
#     and across its middle two iron rail chairs bolted on, where the rails lay over it),
#   the forecast flounder of the drowned weather station (was a grey disc with lines on it: now a flounder, both eyes
#     standing up on the right of its head, a frilled rayed fin all round, the grey mottled and pale-spotted like
#     shingle, the sea areas of the shipping forecast drawn on its back in dark lines with their names as tiny script,
#     isobars curving round a low, wind arrows, and the lateral line arching over the pectoral fin),
#   the loosejaw of the glowing curtain (was a black stick with a white scribble: now a stoplight loosejaw, long and
#     scaleless, black with a bronze sheen, its long lower jaw hanging open with no floor to it, just the two bones and
#     fangs along them, a red light under its eye glowing and a small green one behind, and its dorsal and anal fins
#     set far back by the tail).
#   python art_redraw590.py <OpenSeas Textures>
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


def box_of(pts, pad=0):
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    return [(min(xs) - pad, min(ys) - pad), (max(xs) + pad, max(ys) + pad)]


def speckle(out, body, rnd, n, cols, rmin, rmax):
    l = new(); ld = ImageDraw.Draw(l)
    xs = [p[0] for p in body]; ys = [p[1] for p in body]
    for _ in range(n):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        r = rnd.uniform(rmin, rmax)
        ld.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice(cols))
    out.alpha_composite(clip_to(l, body))


def glassfin(d, pts, col, ray, rays):
    d.polygon(sc(pts), fill=col, outline=OL)
    for a, b in rays: d.line(sc([a, b]), fill=ray, width=lw(0.7))


# ---------------- the lamp jaw
LJ, LJD, LJL = (62, 50, 46, 255), (30, 24, 24, 255), (110, 92, 84, 255)
FIN = (70, 60, 64, 170)
LURE, LUREL = (255, 220, 90, 255), (255, 250, 210, 255)
FANG = (236, 240, 244, 255)


def fang(d, base, tip, w):
    d.polygon(sc([(base[0] - w, base[1]), tip, (base[0] + w, base[1])]), fill=FANG, outline=OL)


def lampjaw_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(150 - t * 4.2, 116 - math.sin(t / 7.0) * 6) for t in range(23)]
    top, bot, body = body_of(spine, [70, 84, 80, 66, 46, 26, 14], 0.06)
    tx, ty = spine[-1]
    hx = 150
    # the dark glassy fins: the tail fan, the soft dorsal and anal set back, the pectoral on a little arm
    tailfan(d, tx + 4, ty, 26, 30, FIN, (140, 130, 130, 200), 9)
    dx = [(x, at(top, x)[1] + 2) for x in range(96, 70, -4)]
    glassfin(d, dx[:1] + [(x - 6, y - 16) for x, y in dx] + dx[::-1], FIN, (140, 130, 130, 200), [((x, y), (x - 6, y - 15)) for x, y in dx])
    ax = [(x, at(bot, x)[1] - 2) for x in range(100, 76, -4)]
    glassfin(d, ax[:1] + [(x - 6, y + 14) for x, y in ax] + ax[::-1], FIN, (140, 130, 130, 200), [((x, y), (x - 6, y + 13)) for x, y in ax])
    # the lower jaw thrust out past the snout: drawn under the body as its own piece, with its fangs
    jaw = [(hx - 30, 128), (hx + 22, 118), (hx + 26, 124), (hx + 14, 144), (hx - 20, 150), (hx - 34, 140)]
    d.polygon(sc(jaw), fill=LJD, outline=OL)
    d.polygon(sc([(hx - 24, 128), (hx + 18, 120), (hx + 12, 134), (hx - 20, 140)]), fill=(120, 30, 40, 255))   # the red throat
    for k in range(7):
        x = hx - 18 + k * 6
        fang(d, (x, 136 - k * 2.2), (x + 3, 112 - k * 1.6 - (k % 2) * 6), 2.0)
    out = outlined(layer_poly(body, LJ), 1.0)
    soft(out, body, [(box_of(top, 4), LJD[:3] + (190,)), ([(60, 110), (150, 150)], LJL[:3] + (90,))], 6)
    speckle(out, body, rnd, 140, [LJD[:3] + (200,), LJL[:3] + (150,)], 0.6, 1.4)        # the little skin spines
    pores = new(); pd = ImageDraw.Draw(pores)
    for row in range(3):   # rows of pale sense pores along the head and flank
        for k in range(10):
            x = 140 - k * 9 - row * 3
            y = 92 + row * 16 + math.sin(k / 2.0) * 2
            pd.ellipse(sc([(x - 1.3, y - 1.3), (x + 1.3, y + 1.3)]), fill=(200, 190, 170, 220))
    out.alpha_composite(clip_to(pores, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the upper fangs hanging down over the lower jaw from the snout
    for k in range(6):
        x = hx - 14 + k * 6
        fang(d, (x, 118 - k * 1.6), (x + 1, 136 - k * 2.0 - (k % 2) * 5), 1.8)
    # the ragged crest down the back
    for x in range(126, 92, -5):
        y = at(top, x)[1]
        d.polygon(sc([(x - 2, y + 2), (x - 1, y - 6 - rnd.uniform(0, 3)), (x + 2, y + 2)]), fill=LJD, outline=OL)
    # the pectoral on its little arm, the gill slit behind it
    d.line(sc([(110, 132), (104, 140)]), fill=OL, width=lw(4)); d.line(sc([(110, 132), (104, 140)]), fill=LJD, width=lw(2.4))
    fan(d, 104, 140, 100, 170, 16, FIN, (140, 130, 130, 200), 7)
    d.arc(sc([(110, 112), (124, 136)]), 300, 60, fill=LJD, width=lw(1.6))
    # the tiny bead of an eye
    d.ellipse(sc([(hx - 18, 96), (hx - 11, 103)]), fill=(20, 16, 16, 255), outline=(150, 140, 120, 255))
    d.ellipse(sc([(hx - 16.5, 97.5), (hx - 14.5, 99.5)]), fill=(255, 255, 240, 255))
    # the rod off the brow, jointed, and the lure
    rod = spline([(hx - 22, 90), (hx - 10, 60), (hx + 14, 48), (hx + 32, 58)], 8)
    d.line(sc(rod), fill=OL, width=lw(3.4)); d.line(sc(rod), fill=(110, 90, 80, 255), width=lw(1.8))
    for i in range(4, len(rod) - 2, 6): d.ellipse(sc([(rod[i][0] - 1.6, rod[i][1] - 1.6), (rod[i][0] + 1.6, rod[i][1] + 1.6)]), fill=LJD, outline=OL)
    lx, ly = hx + 32, 64
    glow(im, [([(lx - 22, ly - 22), (lx + 22, ly + 22)], (255, 220, 100, 140))], 7)
    d = ImageDraw.Draw(im)
    for k in range(5):   # the trailing filaments, lit at the tips
        a = math.radians(40 + k * 22)
        ex, ey = lx + math.cos(a) * 14, ly + math.sin(a) * 14
        d.line(sc([(lx, ly), (ex, ey)]), fill=(200, 170, 90, 255), width=lw(0.8))
        d.ellipse(sc([(ex - 1.2, ey - 1.2), (ex + 1.2, ey + 1.2)]), fill=LUREL)
    d.ellipse(sc([(lx - 6, ly - 7), (lx + 6, ly + 6)]), fill=LURE, outline=OL)
    d.ellipse(sc([(lx - 3, ly - 5), (lx + 1, ly - 1)]), fill=LUREL)
    return im


def lampjaw_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx, 60 + t * 5.2) for t in range(23)]
    for s in (-1, 1): fan(d, cx + s * 30, 112, 0 if s > 0 else 120, 60 if s > 0 else 180, 20, FIN, (140, 130, 130, 200), 7)
    d.polygon(sc([(cx, 172), (cx - 22, 204), (cx, 194), (cx + 22, 204)]), fill=FIN, outline=OL)
    tp, bt = nosed(spine, [86, 90, 76, 58, 38, 22, 12], 0.06)
    body = poly(tp, bt)
    # the jaw's fangs showing round the front edge
    for k in range(-5, 6):
        x = cx + k * 7
        fang(d, (x, 66 + abs(k) * 1.6), (x, 52 + abs(k) * 1.8), 2.0)
    out = outlined(layer_poly(body, LJ), 1.0)
    soft(out, body, [([(cx - 10, 60), (cx + 10, 180)], LJD[:3] + (170,))], 6)
    speckle(out, body, rnd, 120, [LJD[:3] + (200,), LJL[:3] + (150,)], 0.6, 1.4)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    for s in (-1, 1): d.ellipse(sc([(cx + s * 20 - 3, 80), (cx + s * 20 + 3, 86)]), fill=(20, 16, 16, 255), outline=(150, 140, 120, 255))
    rod = [(cx, 84), (cx + 2, 56), (cx, 30)]
    d.line(sc(rod), fill=OL, width=lw(3.4)); d.line(sc(rod), fill=(110, 90, 80, 255), width=lw(1.8))
    glow(im, [([(cx - 18, 12), (cx + 18, 48)], (255, 220, 100, 140))], 6)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - 6, 24), (cx + 6, 36)]), fill=LURE, outline=OL)
    d.ellipse(sc([(cx - 3, 26), (cx + 1, 30)]), fill=LUREL)
    return im


# ---------------- the sleeper skate
SK, SKD, SKL = (120, 80, 48, 255), (66, 42, 24, 255), (160, 116, 74, 255)
IRON, IROND = (90, 90, 96, 255), (50, 50, 56, 255)


def skate_body(cx, cy, flat, rnd):
    """The kite of the skate seen from above, the snout pointing right (flat=1) or squashed for the side view."""
    pts = []
    for k in range(80):
        a = 2 * math.pi * k / 80
        r = 1.0
        # a rhombus with rounded wing tips, a pointed snout at the front and a narrower back
        c, s = math.cos(a), math.sin(a)
        base = 1.0 / (abs(c) ** 1.08 + abs(s) ** 1.08) ** (1 / 1.08)
        rx = 58 if c > 0 else 40
        ry = 72
        if c > 0: base *= 1 - 0.12 * abs(s) * c        # the front edges a little concave, to the pointed snout
        wav = 1 + 0.025 * math.sin(a * 14)
        pts.append((cx + c * base * rx * wav, cy + s * base * ry * wav * flat))
    return pts


def skate(rnd, side):
    im = new(); d = ImageDraw.Draw(im)
    flat = 0.32 if side else 1.0
    cx, cy = 116, 112
    # the tail first, back to the left, with its two little dorsals, and the pelvic lobes
    tail = [(cx - 44, cy), (cx - 70, cy + 1), (cx - 96, cy + 2)]
    d.line(sc(tail), fill=OL, width=lw(7.6)); d.line(sc(tail), fill=SK, width=lw(5.6))
    for x in (cx - 80, cx - 90):
        d.polygon(sc([(x - 3, cy - 1), (x + 1, cy - 9 * (0.6 if side else 1)), (x + 4, cy - 1)]), fill=SKD, outline=OL)
    if not side:
        for s in (-1, 1): d.ellipse(sc([(cx - 54, cy + s * 12 - 9), (cx - 36, cy + s * 12 + 9)]), fill=SKD, outline=OL)
    body = skate_body(cx, cy, flat, rnd)
    out = outlined(layer_poly(body, SK), 1.0)
    soft(out, body, [([(cx - 40, cy - 40 * flat), (cx + 40, cy + 40 * flat)], SKL[:3] + (150,))], 10)
    rim = new(); ImageDraw.Draw(rim).polygon(sc(body), outline=SKD[:3] + (220,), width=lw(5))
    out.alpha_composite(clip_to(rim.filter(ImageFilter.GaussianBlur(2 * S)), body))
    grain = new(); gd = ImageDraw.Draw(grain)   # the grain of a creosoted sleeper, along the body
    for k in range(16):
        y = cy - 60 * flat + k * 8 * flat
        pts = [(cx - 50 + j * 10, y + math.sin(j * 0.8 + k) * 1.6 * flat) for j in range(12)]
        gd.line(sc(pts), fill=SKD[:3] + (120,), width=lw(0.8))
    out.alpha_composite(clip_to(grain, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    if not side:
        # the two cream eyespots on the wings
        for s in (-1, 1):
            ex, ey = cx - 4, cy + s * 30
            d.ellipse(sc([(ex - 7, ey - 7), (ex + 7, ey + 7)]), fill=(70, 46, 26, 255), outline=OL)
            d.ellipse(sc([(ex - 4.5, ey - 4.5), (ex + 4.5, ey + 4.5)]), fill=(236, 222, 180, 255))
            d.ellipse(sc([(ex - 2, ey - 2), (ex + 2, ey + 2)]), fill=(90, 60, 30, 255))
        # the two iron rail chairs bolted across the middle, where the rails lay over it
        for s in (-1, 1):
            y = cy + s * 46 * 0.5
            d.rectangle(sc([(cx - 14, y - 4), (cx + 14, y + 4)]), fill=IRON, outline=OL)
            d.rectangle(sc([(cx - 6, y - 4), (cx + 6, y + 4)]), fill=IROND)
            for bx in (cx - 10, cx + 10): d.ellipse(sc([(bx - 1.8, y - 1.8), (bx + 1.8, y + 1.8)]), fill=(150, 150, 156, 255), outline=OL)
        # the thorns down the back and the tail
        for x in list(range(int(cx + 24), int(cx - 44), -6)) + list(range(int(cx - 50), int(cx - 92), -6)):
            d.polygon(sc([(x - 1.8, cy + 1.4), (x + 2.6, cy), (x - 1.8, cy - 1.4)]), fill=(232, 214, 170, 255), outline=OL)
        # the eyes and spiracles, and the pointed snout's pale tip
        for s in (-1, 1):
            d.ellipse(sc([(cx + 30, cy + s * 9 - 3), (cx + 36, cy + s * 9 + 3)]), fill=(40, 30, 20, 255), outline=(220, 200, 150, 255))
            d.ellipse(sc([(cx + 22, cy + s * 9 - 2), (cx + 26, cy + s * 9 + 2)]), fill=SKD, outline=OL)
        d.polygon(sc([(cx + 54, cy - 4), (cx + 63, cy), (cx + 54, cy + 4)]), fill=SKL, outline=OL)
    else:
        # seen from the side: a thin wedge, the eyes on top, the chairs as two iron lumps on its back, rippling edge
        for x in (cx - 12, cx + 12):
            d.rectangle(sc([(x - 6, cy - 26 * flat - 4), (x + 6, cy - 26 * flat + 2)]), fill=IRON, outline=OL)
        d.ellipse(sc([(cx + 26, cy - 20 * flat - 4), (cx + 33, cy - 20 * flat + 2)]), fill=(40, 30, 20, 255), outline=(220, 200, 150, 255))
        for x in range(int(cx - 40), int(cx + 30), 6):
            d.polygon(sc([(x - 1.6, cy - 18 * flat + 1), (x, cy - 18 * flat - 3), (x + 1.6, cy - 18 * flat + 1)]), fill=(232, 214, 170, 255), outline=OL)
    return im


# ---------------- the forecast flounder
FL, FLD, FLL = (150, 150, 144, 255), (90, 92, 90, 255), (206, 204, 196, 255)
INK = (40, 46, 60, 255)


def flounder_body(cx, cy, flat):
    pts = []
    for k in range(80):
        a = 2 * math.pi * k / 80
        c, s = math.cos(a), math.sin(a)
        rx = 58 if c > 0 else 64
        pts.append((cx + c * rx, cy + s * 46 * flat * (1 - 0.12 * c)))
    return pts


def flounder(rnd, side):
    im = new(); d = ImageDraw.Draw(im)
    flat = 0.26 if side else 1.0
    cx, cy = 108, 112
    # the tail, and the frilled fin all round (top and bottom, with rays), drawn first
    tx = cx - 64
    d.polygon(sc([(tx + 6, cy - 6 * flat - 2), (tx - 28, cy - 22 * flat - 4), (tx - 22, cy), (tx - 28, cy + 22 * flat + 4), (tx + 6, cy + 6 * flat + 2)]), fill=FLD, outline=OL)
    for k in range(7): d.line(sc([(tx + 4, cy), (tx - 24, cy - 18 * flat + k * 6 * flat)]), fill=FL, width=lw(0.7))
    ring = flounder_body(cx, cy, flat)
    frill = []
    for k, (x, y) in enumerate(ring):
        a = 2 * math.pi * k / 80
        if math.cos(a) > 0.8 or math.cos(a) < -0.86: frill.append((x, y)); continue
        e = 9 * (1 if not side else 0.8)
        frill.append((cx + (x - cx) * 1.0, cy + (y - cy) + math.sin(a) * e * (1 + 0.15 * math.sin(k * 1.7))))
    d.polygon(sc(frill), fill=(120, 122, 118, 230), outline=OL)
    for k in range(0, 80, 2):
        a = 2 * math.pi * k / 80
        if math.cos(a) > 0.8 or math.cos(a) < -0.86: continue
        d.line(sc([ring[k], frill[k]]), fill=FLD, width=lw(0.7))
    body = ring
    out = outlined(layer_poly(body, FL), 0.8)
    soft(out, body, [([(cx - 40, cy - 30 * flat), (cx + 20, cy + 30 * flat)], FLL[:3] + (120,))], 10)
    speckle(out, body, rnd, 160, [FLD[:3] + (130,), FLL[:3] + (170,), (110, 104, 96, 140)], 0.8, 2.6)   # shingle mottling
    if not side:
        m = new(); md = ImageDraw.Draw(m)
        # the sea areas: dark lines, ragged like a coastline, dividing the back
        for pts in ([(cx - 50, cy - 20), (cx - 20, cy - 16), (cx + 4, cy - 30), (cx + 30, cy - 26)],
                    [(cx - 40, cy + 26), (cx - 12, cy + 8), (cx + 10, cy + 14), (cx + 40, cy + 4)],
                    [(cx - 12, cy - 44), (cx - 16, cy - 16), (cx - 12, cy + 8), (cx - 22, cy + 42)],
                    [(cx + 18, cy - 40), (cx + 10, cy + 14), (cx + 22, cy + 40)]):
            md.line(sc(spline(pts, 6)), fill=INK, width=lw(1.1))
        # their names, in tiny script, one in each area
        for x, y in ((cx - 34, cy - 30), (cx - 2, cy - 30), (cx + 26, cy - 10), (cx - 36, cy + 2), (cx - 4, cy + 26), (cx + 22, cy + 26), (cx - 30, cy + 34)):
            for j in range(3):
                md.line(sc([(x + j * 4, y), (x + j * 4 + 1.6, y - 1.6), (x + j * 4 + 3, y)]), fill=INK, width=lw(0.6))
        # isobars round a low, and its L, and two wind arrows
        for r in (8, 15, 22):
            md.ellipse(sc([(cx + 16 - r, cy + 2 - r * 0.7), (cx + 16 + r, cy + 2 + r * 0.7)]), outline=(60, 70, 110, 150), width=lw(0.8))
        md.line(sc([(cx + 13, cy - 2), (cx + 13, cy + 5), (cx + 18, cy + 5)]), fill=(150, 40, 40, 255), width=lw(1.2))
        for x, y, a in ((cx - 30, cy - 8, 0.4), (cx - 40, cy + 18, -0.3)):
            ex, ey = x + math.cos(a) * 10, y + math.sin(a) * 10
            md.line(sc([(x, y), (ex, ey)]), fill=INK, width=lw(0.9))
            md.line(sc([(x, y), (x - 2, y - 3)]), fill=INK, width=lw(0.9)); md.line(sc([(x + 2, y), (x, y - 3)]), fill=INK, width=lw(0.9))
        out.alpha_composite(clip_to(m, body))
        # the lateral line arching over the pectoral
        ll = new(); ImageDraw.Draw(ll).line(sc(spline([(cx - 58, cy), (cx - 10, cy - 2), (cx + 20, cy - 12), (cx + 34, cy - 6)], 6)), fill=FLL[:3] + (200,), width=lw(1.0))
        out.alpha_composite(clip_to(ll, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    if not side:
        fan(d, cx + 26, cy + 10, 50, 120, 14, (130, 130, 126, 220), FLD, 6)
        # both eyes standing up on the right of the head, and the twisted little mouth
        for ex, ey in ((cx + 40, cy - 10), (cx + 34, cy - 22)):
            d.ellipse(sc([(ex - 5, ey - 5), (ex + 5, ey + 5)]), fill=FLD, outline=OL)
            eye(d, ex, ey, 3.6, iris=(30, 34, 30, 255))
        d.arc(sc([(cx + 46, cy - 4), (cx + 56, cy + 6)]), 100, 220, fill=OL, width=lw(1.4))
    else:
        for ex in (cx + 34, cx + 42):
            d.ellipse(sc([(ex - 4, cy - 14 * flat - 6), (ex + 4, cy - 14 * flat + 2)]), fill=FLD, outline=OL)
            d.ellipse(sc([(ex - 2.2, cy - 14 * flat - 5), (ex + 2.2, cy - 14 * flat - 1)]), fill=(236, 226, 170, 255), outline=OL)
    return im


# ---------------- the loosejaw
LS, LSD, LSL = (28, 24, 26, 255), (12, 10, 12, 255), (120, 96, 60, 255)
RED, GRN = (255, 60, 50, 255), (120, 255, 160, 255)


def loosejaw_side(rnd):
    im = new(); d = ImageDraw.Draw(im)
    spine = [(160 - t * 6.0, 110 + math.sin(t / 4.0) * 2) for t in range(23)]
    top, bot, body = body_of(spine, [26, 30, 28, 24, 20, 16, 12], 0.1)
    tx, ty = spine[-1]
    hx = 160
    # the fins far back by the tail: dorsal over anal, and the tail
    d.polygon(sc([(52, at(top, 52)[1] + 1), (44, at(top, 44)[1] - 14), (32, at(top, 32)[1] - 10), (30, at(top, 30)[1] + 1)]), fill=(46, 40, 44, 220), outline=OL)
    d.polygon(sc([(54, at(bot, 54)[1] - 1), (46, at(bot, 46)[1] + 14), (32, at(bot, 32)[1] + 10), (30, at(bot, 30)[1] - 1)]), fill=(46, 40, 44, 220), outline=OL)
    tailfan(d, tx + 4, ty, 14, 18, (46, 40, 44, 220), (110, 100, 100, 200), 7)
    # the long open lower jaw: two thin bones hanging down from the hinge, no floor between, fangs along them
    hinge = (hx - 30, 118)
    tip = (hx + 34, 150)
    for off, col in ((3, LSD), (0, (54, 46, 44, 255))):
        jl = spline([hinge, ((hinge[0] + tip[0]) / 2, (hinge[1] + tip[1]) / 2 + 4 + off), (tip[0], tip[1] + off)], 6)
        d.line(sc(jl), fill=OL, width=lw(4.2)); d.line(sc(jl), fill=col, width=lw(2.6))
    for k in range(6):
        t = 0.25 + k * 0.13
        bx, by = hinge[0] + (tip[0] - hinge[0]) * t, hinge[1] + (tip[1] - hinge[1]) * t + 3
        d.polygon(sc([(bx - 1.4, by), (bx + 1, by - 9 - (k % 2) * 4), (bx + 1.6, by)]), fill=FANG, outline=OL)
    out = outlined(layer_poly(body, LS), 1.0)
    soft(out, body, [(box_of(bot, 2), LSL[:3] + (90,)), ([(70, 96), (150, 110)], (90, 70, 50, 110))], 6)   # the bronze sheen
    sheen = new(); ImageDraw.Draw(sheen).line(sc([(p[0], p[1] + 4) for p in top[2:-4]]), fill=(150, 120, 80, 120), width=lw(1.4))
    out.alpha_composite(clip_to(sheen, body))
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    # the upper jaw's fangs, curved down at the snout
    for k in range(4):
        x = hx - 20 + k * 7
        d.polygon(sc([(x - 1.4, 116), (x + 1, 128 + (k % 2) * 4), (x + 1.6, 116)]), fill=FANG, outline=OL)
    # the red light under the eye, glowing, and the small green one behind it
    glow(im, [([(hx - 40, 104), (hx - 14, 128)], (255, 60, 50, 150)), ([(hx - 52, 104), (hx - 38, 118)], (120, 255, 160, 110))], 4)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(hx - 33, 110), (hx - 22, 120)]), fill=RED, outline=OL)
    d.ellipse(sc([(hx - 31, 111), (hx - 27, 114)]), fill=(255, 200, 190, 255))
    d.ellipse(sc([(hx - 47, 108), (hx - 41, 114)]), fill=GRN, outline=OL)
    eye(d, hx - 26, 102, 4.0, iris=(20, 20, 30, 255))
    fan(d, hx - 50, 120, 110, 160, 10, (46, 40, 44, 220), (110, 100, 100, 200), 6)
    return im


def loosejaw_top(rnd):
    cx = 112
    im = new(); d = ImageDraw.Draw(im)
    spine = [(cx, 40 + t * 7.0) for t in range(23)]
    d.polygon(sc([(cx, 186), (cx - 14, 210), (cx, 202), (cx + 14, 210)]), fill=(46, 40, 44, 220), outline=OL)
    # the open lower jaw's two bones, splayed out ahead of the head
    for s in (-1, 1):
        d.line(sc([(cx + s * 7, 52), (cx + s * 12, 30), (cx + s * 6, 14)]), fill=OL, width=lw(4)); d.line(sc([(cx + s * 7, 52), (cx + s * 12, 30), (cx + s * 6, 14)]), fill=(54, 46, 44, 255), width=lw(2.4))
    tp, bt = nosed(spine, [16, 18, 17, 15, 12, 9, 7], 0.12)
    body = poly(tp, bt)
    out = outlined(layer_poly(body, LS), 1.0)
    soft(out, body, [([(cx - 4, 40), (cx + 4, 190)], (110, 90, 60, 120))], 4)
    im.alpha_composite(out)
    d = ImageDraw.Draw(im)
    glow(im, [([(cx - 18, 48), (cx + 18, 68)], (255, 60, 50, 120))], 3)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        d.ellipse(sc([(cx + s * 7 - 3, 54), (cx + s * 7 + 3, 60)]), fill=RED, outline=OL)
        eye(d, cx + s * 6, 48, 2.4, iris=(20, 20, 30, 255))
    return im


save_all('Fish_Pit_LampJaw', lampjaw_side(random.Random(5901)), lampjaw_top(random.Random(5901)))
save_all('Fish_Pit_SleeperSkate', skate(random.Random(5902), False), skate(random.Random(5902), False).rotate(90, resample=Image.BICUBIC))   # a flat fish: seen from above both ways, as before
save_all('Fish_Pit_ForecastFlounder', flounder(random.Random(5903), False), flounder(random.Random(5903), False).rotate(90, resample=Image.BICUBIC))
save_all('Fish_Pit_Loosejaw', loosejaw_side(random.Random(5904)), loosejaw_top(random.Random(5904)))
