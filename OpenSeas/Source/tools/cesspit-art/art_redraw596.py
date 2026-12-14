# Redraw 596 (14 Dec): four of the plainest creatures in the roster, one of them a land animal made into a sea beast.
#   BoxJelly       the box jelly: was a blank white square with two threads. Now the box jelly as it is: a tall glassy
#                  cube of a bell, its corners rounded, the four leaf-pale gonads and the stomach hanging inside it,
#                  an eye-pit (the rhopalium, with its little cluster of eyes) low on each face, and at each corner the
#                  flat blade of a pedalium trailing a bunch of long banded tentacles.
#   BarometerCrab  the drowned weather station's barometer groundhog: was a plain brown groundhog. Now a groundhog-fish:
#                  the round furred head, the little ears, the buck teeth and whiskers on a plump brown body that runs
#                  back into a scaled tail and a fanned tail fin, the forepaws become brown fan fins, gill slits
#                  behind the cheek, a low dorsal along the back, and on its flank a pale ring marked like a
#                  barometer's dial.
#   BlueButton     the upside-down sea's blue button: was a stripe of dots seen edge-on. Now a porpita tilted to the
#                  eye: the golden float with its rings, the blue scalloped rim, and the blue tentacles hanging under
#                  it each tipped with a knot of darker beads; from above, the whole rayed coin of it.
#   AuroraStar     the aurora shelf's aurora starfish: was a green slug from the side. Now a starfish up on its arm tips
#                  from the side, tube feet under it, and from above five thick ridged arms set with plates, its
#                  lights green running to teal and violet down each arm like the aurora (the glow after the outline).
#   python art_redraw596.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def box_of(pts, pad=0):
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    return [(min(xs) - pad, min(ys) - pad), (max(xs) + pad, max(ys) + pad)]


def under(im, box, col, blur):
    g = new(); ImageDraw.Draw(g).ellipse(sc(box), fill=col)
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(blur * S)))


def fin(im, pts, col, rays=None, ray_col=None, n=6):
    """A translucent fin: drawn on its own layer so its alpha holds, with rays fanning from rays[0] to the points of rays[1]."""
    f = new(); fd = ImageDraw.Draw(f)
    fd.polygon(sc(pts), fill=col, outline=OL)
    if rays:
        o, ends = rays
        for k in range(n):
            t = k / float(n - 1)
            e = ends[0][0] + (ends[1][0] - ends[0][0]) * t, ends[0][1] + (ends[1][1] - ends[0][1]) * t
            fd.line(sc([o, e]), fill=ray_col, width=lw(0.6))
    im.alpha_composite(f)


def glow(points, cols, r=2.4, core=1.0):
    g = new(); gd = ImageDraw.Draw(g)
    for (x, y), c in zip(points, cols):
        gd.ellipse(sc([(x - r * 2.2, y - r * 2.2), (x + r * 2.2, y + r * 2.2)]), fill=c[:3] + (110,))
    g = g.filter(ImageFilter.GaussianBlur(2 * S))
    gd = ImageDraw.Draw(g)
    for (x, y), c in zip(points, cols):
        gd.ellipse(sc([(x - core * 1.4, y - core * 1.4), (x + core * 1.4, y + core * 1.4)]), fill=c[:3] + (255,))
        gd.ellipse(sc([(x - core * 0.5, y - core * 0.5), (x + core * 0.5, y + core * 0.5)]), fill=(255, 255, 255, 255))
    return g


def wavy(d, x0, y0, x1, y1, amp, waves, col, w, rnd, bands=None):
    pts = []
    for i in range(25):
        t = i / 24.0
        x, y = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t
        nx, ny = -(y1 - y0), (x1 - x0)
        L = math.hypot(nx, ny) or 1
        o = math.sin(t * waves * math.pi + rnd.uniform(0, 0.3)) * amp * t
        pts.append((x + nx / L * o, y + ny / L * o))
    d.line(sc(pts), fill=col, width=lw(w))
    if bands:
        for i in range(2, 25, 3):
            x, y = pts[i]
            d.ellipse(sc([(x - w * 0.55, y - w * 0.55), (x + w * 0.55, y + w * 0.55)]), fill=bands)
    return pts


# ---------------- the box jelly
GLASS, GLASSD, GLASSL = (196, 222, 236, 255), (120, 160, 186, 255), (236, 248, 255, 255)
GONAD, TENT, TENTB = (238, 206, 170, 255), (206, 196, 226, 255), (150, 110, 170, 255)


def box_side():
    rnd = random.Random(5961)
    im = new(); d = ImageDraw.Draw(im)
    x0, x1, y0, y1 = 112, 178, 66, 150
    # the tentacles first, behind: from the two pedalia we can see, and two behind
    for (px, py), shade in (((x0 + 6, y0 + 8), 0.8), ((x0 + 6, y1 - 8), 0.8), ((x0 - 2, y0 + 2), 1.0), ((x0 - 2, y1 - 2), 1.0)):
        for k in range(5):
            ex, ey = 18 + rnd.uniform(-6, 10), py + (py - 108) * 0.5 + (k - 2) * 7
            col = tuple(int(c * shade) for c in TENT[:3]) + (255,)
            wavy(d, px - 8, py, ex, ey, 4, 3 + k % 2, col, 1.4, rnd, TENTB)
    # the pedalia: flat blades at the corners
    for py in (y0 + 4, y1 - 4):
        d.polygon(sc([(x0 + 4, py - 5), (x0 - 12, py - 3), (x0 - 14, py + 3), (x0 + 4, py + 5)]), fill=GLASSD, outline=OL)
    # the bell: a box, rounded on the far (head) end, the open end square
    pts = [(x0, y0 + 6)] + [(x1 - 14 + math.cos(a) * 14, y0 + 14 - math.sin(a) * 14) for a in [math.pi / 2 - i * math.pi / 2 / 8 for i in range(9)]] + \
          [(x1 - 14 + math.cos(a) * 14, y1 - 14 - math.sin(a) * 14) for a in [-i * math.pi / 2 / 8 for i in range(9)]] + [(x0, y1 - 6)]
    d.polygon(sc(pts), fill=GLASS, outline=OL)
    # the face nearer us, a little lighter, and the edges of the box
    d.polygon(sc([(x0 + 4, y0 + 18), (x1 - 12, y0 + 14), (x1 - 12, y1 - 14), (x0 + 4, y1 - 18)]), fill=GLASSL)
    d.line(sc([(x0 + 4, y0 + 18), (x1 - 12, y0 + 14)]), fill=GLASSD, width=lw(0.8))
    d.line(sc([(x0 + 4, y1 - 18), (x1 - 12, y1 - 14)]), fill=GLASSD, width=lw(0.8))
    # inside: the stomach hanging from the top of the bell toward the opening, and the four gonads
    d.polygon(sc([(x1 - 10, 102), (x0 + 22, 98), (x0 + 16, 108), (x0 + 22, 118), (x1 - 10, 114)]), fill=(246, 214, 206, 255), outline=GLASSD)
    for (gx, gy) in ((150, 86), (150, 130), (134, 90), (134, 126)):
        d.polygon(sc(blob(gx, gy, 10, 4, 24)), fill=GONAD, outline=(200, 150, 110, 255))
    # the rhopalium in its niche low on the near face: a little club with a cluster of eyes
    for ry in (y0 + 22, y1 - 22):
        d.ellipse(sc([(x0 + 8, ry - 5), (x0 + 20, ry + 5)]), fill=GLASSD, outline=OL)
        d.ellipse(sc([(x0 + 11, ry - 2.4), (x0 + 16, ry + 2.4)]), fill=(30, 26, 30, 255))
        d.ellipse(sc([(x0 + 15, ry - 1.2), (x0 + 18, ry + 1.2)]), fill=(30, 26, 30, 255))
    # the velarium, the shelf round the opening
    d.line(sc([(x0, y0 + 6), (x0 - 4, 108), (x0, y1 - 6)]), fill=GLASSD, width=lw(1.6))
    # the glassy highlights
    d.line(sc(spline([(x1 - 22, y0 + 6), (x1 - 6, y0 + 14), (x1 - 2, 98)])), fill=(255, 255, 255, 255), width=lw(1.6))
    return im


def box_top():
    rnd = random.Random(5962)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy, h = 112, 82, 32
    corners = [(cx - h, cy - h), (cx + h, cy - h), (cx + h, cy + h), (cx - h, cy + h)]
    # the tentacles, from the four corners, trailing back (down)
    for k, (px, py) in enumerate(corners):
        sx = -1 if px < cx else 1
        for j in range(5):
            ex = px + sx * (6 + j * 5) + rnd.uniform(-4, 4)
            ey = 206 - j * 6 + rnd.uniform(-6, 6)
            wavy(d, px + sx * 6, py + 6 * (1 if py > cy else -1), ex, ey, 5, 3, TENT, 1.4, rnd, TENTB)
    for px, py in corners:
        sx, sy = (-1 if px < cx else 1), (-1 if py < cy else 1)
        d.polygon(sc([(px - sx * 2, py), (px + sx * 10, py + sy * 8), (px + sx * 12, py + sy * 14), (px, py + sy * 4)]), fill=GLASSD, outline=OL)
    d.rounded_rectangle(sc([(cx - h, cy - h), (cx + h, cy + h)]), radius=12 * S, fill=GLASS, outline=OL, width=lw(1.2))
    d.rounded_rectangle(sc([(cx - h + 7, cy - h + 7), (cx + h - 7, cy + h - 7)]), radius=8 * S, fill=GLASSL)
    for s1 in (-1, 1):
        d.line(sc([(cx - h + 8, cy + s1 * (h - 8)), (cx + h - 8, cy - s1 * (h - 8))]), fill=GLASSD, width=lw(0.8))
    for k in range(4):
        a = math.pi / 4 + k * math.pi / 2
        gx, gy = cx + math.cos(a) * 15, cy + math.sin(a) * 15
        d.polygon(sc(blob(gx, gy, 7, 4, 24)), fill=GONAD, outline=(200, 150, 110, 255))
    d.ellipse(sc([(cx - 6, cy - 6), (cx + 6, cy + 6)]), fill=(246, 214, 206, 255), outline=GLASSD)
    for (rx, ry) in ((cx, cy - h + 4), (cx, cy + h - 4), (cx - h + 4, cy), (cx + h - 4, cy)):
        d.ellipse(sc([(rx - 3.4, ry - 3.4), (rx + 3.4, ry + 3.4)]), fill=GLASSD, outline=OL)
        d.ellipse(sc([(rx - 1.6, ry - 1.6), (rx + 1.6, ry + 1.6)]), fill=(30, 26, 30, 255))
    d.arc(sc([(cx - h + 3, cy - h + 3), (cx + 4, cy + 4)]), 190, 260, fill=(255, 255, 255, 255), width=lw(1.6))
    return im


# ---------------- the barometer groundhog
FUR, FURD, FURL = (138, 96, 58, 255), (86, 56, 32, 255), (190, 150, 104, 255)
FINC = (150, 108, 70, 210)


def hog_side():
    rnd = random.Random(5963)
    im = new(); d = ImageDraw.Draw(im)
    spine = [(178 - t * 6.4, 112 + 8 * math.sin(t / 20.0 * math.pi) * 0.4) for t in range(21)]
    top, bot, body = body_of(spine, [52, 64, 70, 70, 64, 52, 38, 24, 14], 0.10)
    tx, ty = spine[-1]
    tailfan(d, tx + 6, ty, 20, 26, FINC, FURL, 10)
    fin(im, [at(top, 112), (98, at(top, 98)[1] - 12), (74, at(top, 74)[1] - 8), at(top, 68)], FINC, ((108, at(top, 108)[1]), [(98, at(top, 98)[1] - 10), (72, at(top, 72)[1] - 6)]), FURL)
    fin(im, [at(bot, 90), (82, at(bot, 82)[1] + 10), (70, at(bot, 70)[1] + 8), at(bot, 68)], FINC, ((88, at(bot, 88)[1]), [(80, at(bot, 80)[1] + 8), (68, at(bot, 68)[1] + 6)]), FURL)
    out = outlined(layer_poly(body, FUR), 1.0)
    soft(out, body, [(box_of(bot, 4), FURL[:3] + (200,)), ([(100, 70), (190, 100)], FURD[:3] + (150,))], 6)
    g = new(); gd = ImageDraw.Draw(g)
    # fur strokes over the front half, scales over the rear
    for _ in range(120):
        x = rnd.uniform(118, 182); y = rnd.uniform(at(top, x)[1] + 3, at(bot, x)[1] - 3)
        gd.line(sc([(x, y), (x - 3, y + 1.5)]), fill=FURD[:3] + (170,), width=lw(0.6))
    for _ in range(130):
        x = rnd.uniform(56, 112); y = rnd.uniform(at(top, x)[1] + 2, at(bot, x)[1] - 2)
        gd.arc(sc([(x - 2.4, y - 2), (x + 2.4, y + 2)]), 100, 260, fill=FURD[:3] + (190,), width=lw(0.6))
    # the barometer ring on its flank
    gd.ellipse(sc([(98, 98), (126, 126)]), fill=FURL[:3] + (255,), outline=FURD)
    for k in range(9):
        a = math.radians(200 + k * 17.5)
        gd.line(sc([(112 + math.cos(a) * 10, 112 + math.sin(a) * 10), (112 + math.cos(a) * 13, 112 + math.sin(a) * 13)]), fill=FURD, width=lw(0.6))
    gd.line(sc([(112, 112), (120, 104)]), fill=(60, 40, 24, 255), width=lw(1.0))
    out.alpha_composite(clip_to(g, body))
    im.alpha_composite(out); out = im          # the tail and the fins behind the body
    d = ImageDraw.Draw(out)
    hx, hy = spine[0]
    hx -= 6
    # the gill slits behind the cheek
    for k in range(3):
        d.arc(sc([(150 - k * 5, 98), (164 - k * 5, 128)]), 110, 250, fill=FURD, width=lw(1.0))
    # the pectoral fan fin where the forepaw was
    fin(out, [(150, 126), (140, 150), (154, 156), (164, 130)], FINC, ((154, 128), [(140, 150), (156, 154)]), FURL)
    d = ImageDraw.Draw(out)
    # the ear, the eye, the nose, the buck teeth, the whiskers
    d.polygon(sc(blob(156, 86, 5, 4, 20)), fill=FURD, outline=OL)
    d.polygon(sc(blob(156, 87, 2.6, 2, 16)), fill=(200, 140, 120, 255))
    eye(d, 166, 98, 3.4, iris=(30, 22, 18, 255))
    d.ellipse(sc([(hx + 1, hy - 7), (hx + 7, hy - 2)]), fill=(40, 26, 22, 255), outline=OL)
    d.rectangle(sc([(hx - 2, hy + 2), (hx + 3, hy + 9)]), fill=(250, 244, 220, 255), outline=OL)
    d.line(sc([(hx + 0.5, hy + 2), (hx + 0.5, hy + 9)]), fill=OL, width=lw(0.5))
    for k in range(3):
        d.line(sc([(hx + 2, hy - 1 + k * 2), (hx + 18, hy - 7 + k * 6)]), fill=(240, 230, 210, 255), width=lw(0.5))
    return out


def hog_top():
    rnd = random.Random(5964)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    spine = [(cx, 40 + t * 7.4) for t in range(21)]
    top, bot, body = body_of(spine, [44, 56, 62, 62, 56, 44, 30, 20, 12], 0.10)
    tx, ty = spine[-1]
    # the tail fin spread at the end
    d.polygon(sc([(tx - 3, ty - 2), (tx - 20, ty + 22), (tx, ty + 14), (tx + 20, ty + 22), (tx + 3, ty - 2)]), fill=FINC, outline=OL)
    for k in range(7):
        d.line(sc([(tx, ty), (tx - 18 + k * 6, ty + 20 - abs(k - 3) * 2)]), fill=FURL, width=lw(0.6))
    for s in (-1, 1):   # the pectoral fans, the little pelvic fins
        fin(im, [(cx + s * 24, 74), (cx + s * 50, 88), (cx + s * 44, 100), (cx + s * 24, 90)], FINC, ((cx + s * 24, 80), [(cx + s * 50, 88), (cx + s * 44, 100)]), FURL)
        fin(im, [(cx + s * 16, 124), (cx + s * 30, 136), (cx + s * 16, 138)], FINC)
    out = outlined(layer_poly(body, FUR), 1.0)
    soft(out, body, [([(cx - 10, 40), (cx + 10, 180)], FURD[:3] + (160,))], 6)
    g = new(); gd = ImageDraw.Draw(g)
    for _ in range(140):
        y = rnd.uniform(46, 110); x = cx + rnd.uniform(-26, 26)
        gd.line(sc([(x, y), (x + rnd.uniform(-1, 1), y + 3)]), fill=FURD[:3] + (160,), width=lw(0.6))
    for _ in range(100):
        y = rnd.uniform(112, 182); x = cx + rnd.uniform(-20, 20)
        gd.arc(sc([(x - 2.4, y - 2), (x + 2.4, y + 2)]), 200, 340, fill=FURD[:3] + (180,), width=lw(0.6))
    for k in range(4):   # a low dorsal ridge
        gd.line(sc([(cx, 92 + k * 12), (cx, 100 + k * 12)]), fill=FURL, width=lw(1.6))
    out.alpha_composite(clip_to(g, body))
    im.alpha_composite(out); out = im
    d = ImageDraw.Draw(out)
    for s in (-1, 1):
        d.polygon(sc(blob(cx + s * 15, 48, 5, 4, 20)), fill=FURD, outline=OL)
        eye(d, cx + s * 11, 40, 2.8, iris=(30, 22, 18, 255))
        for k in range(3):
            d.arc(sc([(cx + s * 22 - 6, 54 + k * 4), (cx + s * 22 + 6, 62 + k * 4)]), 0 if s > 0 else 180, 180 if s > 0 else 360, fill=FURD, width=lw(0.8))
        for k in range(3):
            d.line(sc([(cx + s * 4, 30 + k * 2), (cx + s * 20, 24 + k * 5)]), fill=(240, 230, 210, 255), width=lw(0.5))
    d.ellipse(sc([(cx - 3, 26), (cx + 3, 31)]), fill=(40, 26, 22, 255), outline=OL)
    return out


# ---------------- the blue button
GOLD, GOLDD, BLUE, BLUED, BLUEL = (226, 186, 96, 255), (160, 120, 50, 255), (60, 130, 220, 255), (30, 70, 150, 255), (140, 200, 250, 255)


def button_side():
    rnd = random.Random(5965)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy, rx, ry = 112, 84, 58, 20
    # the tentacles hanging under it, each a knot of beads at the tip
    for k in range(23):
        t = k / 22.0
        x0 = cx - rx * 0.86 + t * rx * 1.72
        y0 = cy + ry * 0.55 * math.sqrt(max(0, 1 - ((x0 - cx) / rx) ** 2)) + 2
        L = 34 + rnd.uniform(0, 26) * (1 - abs(t - 0.5))
        pts = wavy(d, x0, y0, x0 + rnd.uniform(-6, 6), y0 + L, 2, 2, BLUE, 1.6, rnd)
        bx, by = pts[-1]
        for j in range(4):
            d.ellipse(sc([(bx - 2.2 + rnd.uniform(-1.2, 1.2), by - 2.2 + j * 2.4 - 3), (bx + 2.2, by + j * 2.4 - 1)]), fill=BLUED, outline=OL)
    # the blue rim: a scalloped disc, tilted
    pts = []
    for i in range(72):
        a = i * 2 * math.pi / 72
        r = 1.0 + 0.05 * math.cos(a * 18)
        pts.append((cx + math.cos(a) * rx * r, cy + math.sin(a) * ry * r))
    d.polygon(sc(pts), fill=BLUE, outline=OL)
    d.ellipse(sc([(cx - rx * 0.92, cy - ry * 0.92), (cx + rx * 0.92, cy + ry * 0.92)]), fill=BLUEL)
    # the golden float, raised a little, its rings
    d.ellipse(sc([(cx - rx * 0.64, cy - ry * 0.64 - 4), (cx + rx * 0.64, cy + ry * 0.64 - 4)]), fill=GOLDD, outline=OL)
    d.ellipse(sc([(cx - rx * 0.62, cy - ry * 0.62 - 6), (cx + rx * 0.62, cy + ry * 0.62 - 6)]), fill=GOLD, outline=OL)
    for k in range(1, 5):
        f = 0.62 * (1 - k * 0.2)
        d.ellipse(sc([(cx - rx * f, cy - ry * f - 6), (cx + rx * f, cy + ry * f - 6)]), outline=GOLDD, width=lw(0.8))
    for k in range(16):
        a = k * 2 * math.pi / 16
        d.line(sc([(cx + math.cos(a) * rx * 0.1, cy - 6 + math.sin(a) * ry * 0.1), (cx + math.cos(a) * rx * 0.6, cy - 6 + math.sin(a) * ry * 0.6)]), fill=GOLDD, width=lw(0.5))
    return im


def button_top():
    rnd = random.Random(5966)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 112
    for k in range(40):
        a = k * 2 * math.pi / 40 + rnd.uniform(-0.04, 0.04)
        L = rnd.uniform(70, 92)
        x0, y0 = cx + math.cos(a) * 40, cy + math.sin(a) * 40
        pts = wavy(d, x0, y0, cx + math.cos(a) * L, cy + math.sin(a) * L, 2.4, 2, BLUE, 1.6, rnd)
        for j in range(3):
            bx, by = pts[-1 - j * 3]
            d.ellipse(sc([(bx - 2.4, by - 2.4), (bx + 2.4, by + 2.4)]), fill=BLUED if j == 0 else BLUE, outline=OL)
    pts = []
    for i in range(96):
        a = i * 2 * math.pi / 96
        r = 46 + 2.4 * math.cos(a * 24)
        pts.append((cx + math.cos(a) * r, cy + math.sin(a) * r))
    d.polygon(sc(pts), fill=BLUE, outline=OL)
    d.ellipse(sc([(cx - 40, cy - 40), (cx + 40, cy + 40)]), fill=BLUEL)
    d.ellipse(sc([(cx - 32, cy - 32), (cx + 32, cy + 32)]), fill=GOLD, outline=OL)
    for k in range(1, 5):
        r = 32 - k * 6.4
        d.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), outline=GOLDD, width=lw(0.8))
    for k in range(24):
        a = k * 2 * math.pi / 24
        d.line(sc([(cx + math.cos(a) * 4, cy + math.sin(a) * 4), (cx + math.cos(a) * 31, cy + math.sin(a) * 31)]), fill=GOLDD, width=lw(0.5))
    d.ellipse(sc([(cx - 4, cy - 4), (cx + 4, cy + 4)]), fill=GOLDD, outline=OL)
    d.arc(sc([(cx - 30, cy - 30), (cx + 10, cy + 10)]), 190, 260, fill=(255, 246, 210, 255), width=lw(1.6))
    return im


# ---------------- the aurora starfish
STARC, STARD, STARL = (36, 84, 64, 255), (18, 44, 34, 255), (70, 130, 100, 255)
AUR = [(120, 255, 160), (90, 240, 220), (110, 180, 255), (190, 130, 255)]


def star_pts(cx, cy, R, r, ky=1.0, rot=-math.pi / 2):
    pts = []
    for i in range(10):
        a = rot + i * math.pi / 5
        rr = R if i % 2 == 0 else r
        pts.append((cx + math.cos(a) * rr, cy + math.sin(a) * rr * ky))
    return pts


def round_star(cx, cy, R, r, ky=1.0, rot=-math.pi / 2, n=12):
    """A star with soft, rounded arm tips and bulging sides: a spline through the tip and armpit points."""
    base = star_pts(cx, cy, R, r, ky, rot)
    out = []
    for i in range(10):
        p0, p1 = base[i], base[(i + 1) % 10]
        for k in range(n):
            t = k / float(n)
            # bulge the arm sides outward a little
            mx, my = p0[0] + (p1[0] - p0[0]) * t, p0[1] + (p1[1] - p0[1]) * t
            bul = math.sin(t * math.pi) * R * 0.06
            dx, dy = mx - cx, (my - cy) / ky
            L = math.hypot(dx, dy) or 1
            out.append((mx + dx / L * bul, my + dy / L * bul * ky))
    return out


def star_lights(cx, cy, R, ky, rot, rnd):
    pts, cols = [], []
    for arm in range(5):
        a = rot + arm * 2 * math.pi / 5
        for j in range(5):
            t = 0.22 + j * 0.17
            side = (j % 2) * 2 - 1
            x = cx + math.cos(a) * R * t - math.sin(a) * side * R * 0.05
            y = cy + (math.sin(a) * R * t + math.cos(a) * side * R * 0.05) * ky
            pts.append((x, y)); cols.append(AUR[min(3, j * 4 // 5)])
    return pts, cols


def star_side():
    rnd = random.Random(5967)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy, R = 112, 118, 72
    ky = 0.36
    rot = -math.pi / 2 + 0.3
    # the tube feet under the arms, tiny, reaching down to the slate
    for arm in range(5):
        a = rot + arm * 2 * math.pi / 5
        for j in range(6):
            t = 0.25 + j * 0.12
            x = cx + math.cos(a) * R * t
            y = cy + math.sin(a) * R * t * ky
            if math.sin(a) < -0.3: continue
            d.line(sc([(x, y + 4), (x + rnd.uniform(-1, 1), y + 12)]), fill=(200, 220, 180, 255), width=lw(1.4))
            d.ellipse(sc([(x - 1.4, y + 11), (x + 1.4, y + 13.4)]), fill=(230, 240, 210, 255))
    # the body: the star seen low from the side, arched up in the middle (the disc raised on the arm tips)
    pts = round_star(cx, cy, R, R * 0.42, ky, rot)
    pts = [(x, y - 14 * max(0.0, 1 - math.hypot(x - cx, (y - cy) / ky) / R)) for x, y in pts]
    d.polygon(sc(pts), fill=STARC, outline=OL)
    # its side, the thickness of the arms below the rim
    under_pts = [(x, y + 6) for x, y in pts]
    lay = new(); ImageDraw.Draw(lay).polygon(sc(under_pts), fill=STARD)
    im2 = new(); im2.alpha_composite(lay); im2.alpha_composite(im)
    d = ImageDraw.Draw(im2)
    # the disc raised in the middle and the ridges down each arm
    d.ellipse(sc([(cx - 20, cy - 22), (cx + 20, cy - 4)]), fill=STARL, outline=STARD)
    for arm in range(5):
        a = rot + arm * 2 * math.pi / 5
        d.line(sc([(cx, cy - 12), (cx + math.cos(a) * R * 0.85, cy + math.sin(a) * R * 0.85 * ky - 2)]), fill=STARL, width=lw(1.8))
    return im2, star_lights(cx, cy - 8, R, ky, rot, rnd)


def star_top():
    rnd = random.Random(5968)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy, R = 112, 112, 92
    rot = -math.pi / 2
    pts = round_star(cx, cy, R, R * 0.38, 1.0, rot)
    d.polygon(sc(pts), fill=STARC, outline=OL)
    # the plates: rows of little knobs down each arm, a ridge along it, and the disc's rosette
    for arm in range(5):
        a = rot + arm * 2 * math.pi / 5
        ux, uy = math.cos(a), math.sin(a)
        d.line(sc([(cx + ux * 10, cy + uy * 10), (cx + ux * R * 0.88, cy + uy * R * 0.88)]), fill=STARL, width=lw(3.0))
        for j in range(12):
            t = 0.16 + j * 0.065
            w = (1 - t) * R * 0.16
            for s in (-1, 1):
                x = cx + ux * R * t - uy * s * w
                y = cy + uy * R * t + ux * s * w
                d.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=STARD)
    d.polygon(sc(star_pts(cx, cy, 18, 9, 1.0, rot + math.pi / 5)), fill=STARL, outline=STARD)
    d.ellipse(sc([(cx - 4, cy - 4), (cx + 4, cy + 4)]), fill=STARD)
    d.ellipse(sc([(cx + 10, cy + 6), (cx + 15, cy + 11)]), fill=(200, 190, 120, 255), outline=STARD)   # the madreporite
    return im, star_lights(cx, cy, R, 1.0, rot, rnd)


save_all('Fish_Pit_BoxJelly', outlined(box_side(), 0.6), outlined(box_top(), 0.6))
save_all('Fish_Pit_BarometerCrab', outlined(hog_side(), 0.6), outlined(hog_top(), 0.6))
save_all('Fish_Pit_BlueButton', outlined(button_side(), 0.6), outlined(button_top(), 0.6))
se, (sp, scol) = star_side()
ne, (np_, ncol) = star_top()
se = outlined(se, 0.6); se.alpha_composite(glow(sp, scol, 1.8, 0.8))
ne = outlined(ne, 0.6); ne.alpha_composite(glow(np_, ncol, 2.2, 1.0))
save_all('Fish_Pit_AuroraStar', se, ne)
