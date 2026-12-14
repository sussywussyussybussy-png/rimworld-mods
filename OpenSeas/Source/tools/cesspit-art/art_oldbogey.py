# Old Bogey (leviathan 54, the drowned nursery, 14 Dec): the thing under the bed, a frogfish the size of a cart, grey
# and loose-skinned and lumpy as an old blanket, walking on its fins like hands, with a huge upturned mouth, little
# eyes up on top, ragged skin flaps all round it like a fringe, and on a long stalk off its forehead a lure that glows
# soft and orange like a nightlight. East: from the side, squatting on its hand-fins, the lure dangling forward over its
# mouth. North: from above, the broad lumpy body, the mouth across the front, the hand-fins out at the sides, the lure
# out in front. Also its trophy, the lure on its stalk in a brass lamp stand (OS_PitOldBogeyLure), and its two dishes:
# old bogey kawa (grey skin in folds on a dark plate, ponzu, daikon) and old bogey anko nabe (a clay pot, cream broth).
#   python art_oldbogey.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

SKIN, SKIND, SKINL = (138, 128, 150, 255), (88, 78, 102, 255), (186, 178, 196, 255)
BLOT = (104, 92, 118, 255)
MOUTH = (60, 30, 44, 255)
LURE = (255, 176, 90)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def lumpy(cx, cy, rx, ry, rnd, n=120, k=7, amp=0.07):
    ph = [rnd.uniform(0, 6.28) for _ in range(3)]
    return blob(cx, cy, rx, ry, n, lambda a: 1 + amp * math.sin(k * a + ph[0]) + amp * 0.6 * math.sin((k + 4) * a + ph[1]) + amp * 0.4 * math.sin(3 * a + ph[2]))


def warts(d, poly, rnd, box, n):
    from PIL import ImageDraw as _D
    for _ in range(n):
        x, y = rnd.uniform(box[0], box[2]), rnd.uniform(box[1], box[3])
        r = rnd.uniform(1.2, 3.0)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice([SKINL, BLOT, SKIND]))


def fringe(d, pts, rnd, out_dir, every=3):
    """ragged skin flaps along a line of points, pointing out_dir (a function of the point giving a unit vector)"""
    for i in range(0, len(pts) - 1, every):
        x, y = pts[i]; ux, uy = out_dir(x, y)
        L = rnd.uniform(4, 9); w = rnd.uniform(2, 3.5)
        nx, ny = -uy, ux
        tri = [(x - nx * w, y - ny * w), (x + ux * L + rnd.uniform(-2, 2), y + uy * L + rnd.uniform(-2, 2)), (x + nx * w, y + ny * w)]
        d.polygon(sc(tri), fill=SKIND, outline=OL)


def hand(d, x, y, ang, L, rnd, flip=1):
    """a frogfish's pectoral fin: an arm, an elbow, a splayed hand of rays on the floor"""
    ex, ey = x + math.cos(ang) * L * 0.55, y + math.sin(ang) * L * 0.55
    d.line(sc([(x, y), (ex, ey)]), fill=OL, width=lw(14)); d.line(sc([(x, y), (ex, ey)]), fill=SKIN, width=lw(11.5))
    hx, hy = ex + math.cos(ang + 0.9 * flip) * L * 0.4, ey + math.sin(ang + 0.9 * flip) * L * 0.4
    d.line(sc([(ex, ey), (hx, hy)]), fill=OL, width=lw(11)); d.line(sc([(ex, ey), (hx, hy)]), fill=SKIN, width=lw(8.6))
    d.ellipse(sc([(ex - 5, ey - 5), (ex + 5, ey + 5)]), fill=SKIN)
    a2 = math.atan2(hy - ey, hx - ex)
    fan = []
    for k in range(6):
        fa = a2 - 0.8 + k * 0.32
        fan.append((hx + math.cos(fa) * 14, hy + math.sin(fa) * 14))
    d.polygon(sc([(hx, hy)] + fan), fill=SKINL, outline=OL)
    for fx, fy in fan: d.line(sc([(hx, hy), (fx, fy)]), fill=SKIND, width=lw(0.9))


def glow(size, pts, r):
    g = Image.new('RGBA', (size * S, size * S), (0, 0, 0, 0))
    gd = ImageDraw.Draw(g)
    for x, y in pts:
        gd.ellipse(sc([(x - r * 2.6, y - r * 2.6), (x + r * 2.6, y + r * 2.6)]), fill=LURE + (120,))
    g = g.filter(ImageFilter.GaussianBlur(r * 0.9 * S))
    gd = ImageDraw.Draw(g)
    for x, y in pts:
        gd.ellipse(sc([(x - r * 0.9, y - r * 0.9), (x + r * 0.9, y + r * 0.9)]), fill=(255, 230, 180, 255))
        gd.ellipse(sc([(x - r * 0.4, y - r * 0.6), (x, y - r * 0.2)]), fill=(255, 255, 250, 255))
    return g


def bulb(d, x, y, r):
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=LURE + (255,), outline=OL)
    for k in range(5):   # little filaments off the bulb
        a = math.pi * 0.2 + k * 0.35
        d.line(sc([(x + math.cos(a) * r, y + math.sin(a) * r), (x + math.cos(a) * (r + 4), y + math.sin(a) * (r + 5))]), fill=(230, 140, 70, 255), width=lw(0.9))


def east_view():
    rnd = random.Random(5401)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 104, 128
    # the far hand, behind
    hand(d, cx - 6, cy + 18, 1.9, 40, rnd, -1)
    # the tail: a short rounded fan, low at the back
    tf = [(cx - 54, cy + 4), (cx - 82, cy - 12), (cx - 88, cy + 8), (cx - 84, cy + 28), (cx - 54, cy + 18)]
    d.polygon(sc(tf), fill=SKIN, outline=OL)
    for k in range(5): d.line(sc([(cx - 56, cy + 11), (cx - 84, cy - 8 + k * 9)]), fill=SKIND, width=lw(1.0))
    # the dorsal: a low ragged fin down the back
    d.polygon(sc([(cx - 50, cy - 18), (cx - 40, cy - 40), (cx - 20, cy - 46), (cx - 4, cy - 44), (cx + 4, cy - 34)]), fill=SKIND, outline=OL)
    # the body: a great lumpy ball, the belly sagging
    body = lumpy(cx, cy, 58, 46, rnd)
    d.polygon(sc(body), fill=SKIN, outline=OL)
    soft_l = new(); sd = ImageDraw.Draw(soft_l)
    sd.ellipse(sc([(cx - 40, cy + 6), (cx + 40, cy + 46)]), fill=SKINL)
    soft_l = soft_l.filter(ImageFilter.GaussianBlur(8 * S))
    m = new(); ImageDraw.Draw(m).polygon(sc(body), fill=(255, 255, 255, 255))
    soft_l.putalpha(ImageChops.multiply(soft_l.split()[3], m.split()[3]))
    im.alpha_composite(soft_l)
    d = ImageDraw.Draw(im)
    # blotches and warts
    for _ in range(9):
        x, y = cx + rnd.uniform(-44, 34), cy + rnd.uniform(-32, 24)
        r = rnd.uniform(4, 9)
        d.ellipse(sc(blob(x, y, r, r * 0.8, 20)) and sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=BLOT)
    warts(d, body, rnd, (cx - 46, cy - 34, cx + 40, cy + 30), 50)
    # the mouth: huge, upturned, a dark gape at the front, lips pale
    d.polygon(sc([(cx + 26, cy - 22), (cx + 62, cy - 30), (cx + 64, cy - 6), (cx + 44, cy + 6), (cx + 24, cy + 2)]), fill=MOUTH, outline=OL)
    d.line(sc([(cx + 24, cy - 21), (cx + 64, cy - 31)]), fill=SKINL, width=lw(3.2))
    d.line(sc([(cx + 26, cy + 3), (cx + 46, cy + 7), (cx + 65, cy - 5)]), fill=SKINL, width=lw(3.2))
    for k in range(7):   # little needle teeth along the lower lip
        x = cx + 30 + k * 5
        y = cy + 4 - k * 1.2
        d.polygon(sc([(x - 1, y), (x, y - 4), (x + 1, y)]), fill=(240, 236, 220, 255))
    # skin flaps: a fringe round the jaw and down the belly
    jaw = [(cx + 64, cy - 4 + t) for t in range(0, 12, 2)] + [(cx + 60 - t * 4, cy + 10 + t * 2.6) for t in range(10)]
    fringe(d, jaw, rnd, lambda x, y: (0.4, 0.92), 2)
    belly = [(cx - 40 + t * 7, cy + 40 + math.sin(t) * 2) for t in range(10)]
    fringe(d, belly, rnd, lambda x, y: (0.0, 1.0), 1)
    # the near hand, planted forward
    hand(d, cx + 6, cy + 20, 1.4, 46, rnd, -1)
    # the eye: small, high up behind the mouth, ringed
    eye(d, cx + 22, cy - 30, 4.6, (60, 40, 70, 255))
    d.arc(sc([(cx + 14, cy - 38), (cx + 30, cy - 22)]), 180, 340, fill=SKIND, width=lw(1.6))
    # the gill pore behind the hand, a little round hole
    d.ellipse(sc([(cx - 14, cy + 6), (cx - 6, cy + 13)]), fill=SKIND, outline=OL)
    # the lure: a long stalk off the forehead, curving up and over the mouth, the bulb dangling
    stalk = spline([(cx + 14, cy - 40), (cx + 26, cy - 72), (cx + 58, cy - 82), (cx + 78, cy - 66), (cx + 80, cy - 50)], 10)
    d.line(sc(stalk), fill=OL, width=lw(4.4), joint='curve'); d.line(sc(stalk), fill=SKINL, width=lw(2.6), joint='curve')
    bx, by = cx + 80, cy - 44
    bulb(d, bx, by, 5.6)
    return im, [(bx, by)]


def north_view():
    rnd = random.Random(5402)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 120
    # tail, at the bottom
    d.polygon(sc([(cx - 10, cy + 50), (cx - 22, cy + 84), (cx, cy + 92), (cx + 22, cy + 84), (cx + 10, cy + 50)]), fill=SKIN, outline=OL)
    for k in range(5): d.line(sc([(cx, cy + 54), (cx - 18 + k * 9, cy + 86)]), fill=SKIND, width=lw(1.0))
    # the hands out at the sides, elbows back
    hand(d, cx - 36, cy + 4, math.pi * 0.95, 48, rnd, 1)
    hand(d, cx + 36, cy + 4, math.pi * 0.05, 48, rnd, -1)
    body = lumpy(cx, cy, 50, 58, rnd)
    d.polygon(sc(body), fill=SKIN, outline=OL)
    for _ in range(10):
        x, y = cx + rnd.uniform(-36, 36), cy + rnd.uniform(-30, 44)
        r = rnd.uniform(4, 9)
        d.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=BLOT)
    warts(d, body, rnd, (cx - 40, cy - 40, cx + 40, cy + 46), 60)
    # the fringe all round the edge
    edge = body[::3]
    fringe(d, edge, rnd, lambda x, y: ((x - cx) / max(1, math.hypot(x - cx, y - cy)), (y - cy) / max(1, math.hypot(x - cx, y - cy))), 1)
    d.polygon(sc(body), fill=None, outline=OL)
    # the mouth across the front: a wide dark crescent with pale lips
    d.chord(sc([(cx - 40, cy - 66), (cx + 40, cy - 30)]), 0, 180, fill=MOUTH, outline=OL)
    d.arc(sc([(cx - 40, cy - 66), (cx + 40, cy - 30)]), 0, 180, fill=SKINL, width=lw(3))
    d.line(sc([(cx - 40, cy - 48), (cx + 40, cy - 48)]), fill=SKINL, width=lw(3))
    # eyes, up on top, set wide
    eye(d, cx - 18, cy - 24, 4.4, (60, 40, 70, 255)); eye(d, cx + 18, cy - 24, 4.4, (60, 40, 70, 255))
    # the lure: forward from the forehead, the bulb out in front
    stalk = spline([(cx, cy - 30), (cx + 6, cy - 60), (cx - 4, cy - 86), (cx + 2, cy - 100)], 10)
    d.line(sc(stalk), fill=OL, width=lw(4.4), joint='curve'); d.line(sc(stalk), fill=SKINL, width=lw(2.6), joint='curve')
    bx, by = cx + 2, cy - 104
    bulb(d, bx, by, 5.6)
    return im, [(bx, by)]


def lure_trophy():
    big = new(); d = ImageDraw.Draw(big)
    sh = new(); ImageDraw.Draw(sh).ellipse(sc([(64, 180), (160, 200)]), fill=(20, 14, 10, 110))
    big.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(big)
    # a brass nursery-lamp stand
    d.polygon(sc([(84, 192), (140, 192), (128, 178), (96, 178)]), fill=(200, 160, 70, 255), outline=OL)
    d.rectangle(sc([(108, 150), (116, 180)]), fill=(214, 172, 70, 255), outline=OL)
    # the stalk, a bent spine, up out of the stand and over
    stalk = spline([(112, 152), (108, 110), (120, 72), (146, 56), (162, 70), (164, 86)], 10)
    d.line(sc(stalk), fill=OL, width=lw(6.4), joint='curve'); d.line(sc(stalk), fill=SKINL, width=lw(4.2), joint='curve')
    for i in range(4, len(stalk), 6):   # the little joints of the spine
        x, y = stalk[i]
        d.ellipse(sc([(x - 2, y - 2), (x + 2, y + 2)]), fill=SKIN, outline=OL)
    bx, by = 164, 96
    bulb(d, bx, by, 11)
    out = outlined(big, 0.6)
    out.alpha_composite(glow(224, [(bx, by)], 11))
    return fit(out, 8).resize((256, 256), Image.LANCZOS)


def kawa_dish():
    rnd = random.Random(5403)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(8, 22), (124, 124)]), fill=(20, 14, 10, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(6, 12), (122, 118)]), fill=(36, 34, 42, 255), outline=OL, width=lw(1.4))
    d.ellipse(sc([(14, 20), (114, 110)]), outline=(60, 58, 70, 255), width=lw(1.0))
    # thin grey skin in folds, fanned like a blanket
    for k in range(11):
        a = math.pi * 1.02 + k * 0.1
        x, y = 62 + math.cos(a) * 6, 92 + math.sin(a) * 6
        pts = [(x, y)]
        for t in range(1, 9):
            r = t * 5.4
            pts.append((x + math.cos(a) * r + math.sin(t * 1.3) * 1.6, y + math.sin(a) * r + math.cos(t * 1.3) * 1.6))
        pts2 = [(px + math.cos(a + 1.57) * 7, py + math.sin(a + 1.57) * 7) for px, py in pts]
        d.polygon(sc(pts + pts2[::-1]), fill=(rnd.choice([150, 160, 170]), 146, 166, 235), outline=(70, 62, 84, 255))
        for px, py in pts[2::2]: d.ellipse(sc([(px + 2, py + 2), (px + 3.4, py + 3.4)]), fill=(110, 100, 126, 255))
    # grated daikon with chilli (momiji oroshi), a little cone
    d.polygon(sc([(86, 98), (104, 98), (95, 82)]), fill=(236, 140, 110, 255), outline=OL)
    d.ellipse(sc([(86, 94), (104, 102)]), fill=(240, 160, 130, 255), outline=OL)
    # spring onion rings scattered
    for _ in range(14):
        x, y = rnd.uniform(26, 96), rnd.uniform(36, 88)
        d.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), outline=(120, 190, 80, 255), width=lw(0.8))
    # a little dish of ponzu
    d.ellipse(sc([(86, 22), (112, 42)]), fill=(230, 226, 214, 255), outline=OL)
    d.ellipse(sc([(90, 26), (108, 38)]), fill=(150, 90, 40, 255))
    d.ellipse(sc([(94, 28), (100, 32)]), fill=(230, 180, 120, 255))
    return dsave(im, 'SignatureOldBogeyKawa')


def nabe_dish():
    rnd = random.Random(5404)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(6, 26), (124, 126)]), fill=(20, 14, 10, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    # the clay pot, earthenware brown, handles at the sides
    for s in (-1, 1):
        d.rounded_rectangle(sc([(64 + s * 58 - 6, 60), (64 + s * 58 + 6, 70)]), radius=2 * S, fill=(120, 74, 46, 255), outline=OL)
    d.ellipse(sc([(8, 30), (120, 116)]), fill=(132, 82, 52, 255), outline=OL, width=lw(1.4))
    d.ellipse(sc([(14, 34), (114, 104)]), fill=(96, 58, 36, 255), outline=OL)
    # the broth, cream, the liver melted into it
    d.ellipse(sc([(18, 38), (110, 100)]), fill=(240, 214, 170, 255))
    for _ in range(12):
        x, y = rnd.uniform(26, 100), rnd.uniform(44, 94)
        if ((x - 64) / 44) ** 2 + ((y - 69) / 29) ** 2 > 0.9: continue
        d.ellipse(sc([(x - 3, y - 1.4), (x + 3, y + 1.4)]), fill=(250, 196, 120, 200))
    # tofu blocks, leeks (green and white), napa, chunks of white flesh, slices of the liver
    for x, y in ((34, 60), (44, 82), (88, 58)):
        d.polygon(sc([(x - 7, y - 4), (x + 7, y - 6), (x + 8, y + 4), (x - 6, y + 6)]), fill=(250, 248, 238, 255), outline=OL)
    for x, y, a in ((60, 52, 0.3), (76, 86, -0.4), (96, 76, 1.2)):
        for k in range(3):
            px, py = x + math.cos(a) * k * 5, y + math.sin(a) * k * 5
            d.ellipse(sc([(px - 3, py - 2.4), (px + 3, py + 2.4)]), fill=(220, 236, 200, 255) if k else (90, 160, 70, 255), outline=(60, 100, 40, 255))
    for x, y in ((56, 72), (70, 64), (80, 74)):
        d.ellipse(sc([(x - 6, y - 4.4), (x + 6, y + 4.4)]), fill=(232, 160, 110, 255), outline=(150, 90, 50, 255))
        d.ellipse(sc([(x - 3, y - 2.6), (x + 1, y - 0.6)]), fill=(250, 210, 170, 255))
    d.polygon(sc([(24, 70), (36, 66), (34, 76)]), fill=(200, 226, 160, 255), outline=(90, 120, 60, 255))
    # steam
    st = dnew(); sd = ImageDraw.Draw(st)
    for x in (46, 66, 86):
        pts = [(x + math.sin(t * 0.7) * 4, 40 - t * 4) for t in range(9)]
        sd.line(sc(pts), fill=(255, 255, 255, 120), width=lw(3))
    im.alpha_composite(st.filter(ImageFilter.GaussianBlur(1.6 * S)))
    return dsave(im, 'SignatureOldBogey')


if __name__ == '__main__' or True:
    ei, et = east_view()
    ni, nt = north_view()
    e = outlined(ei, 0.6); e.alpha_composite(glow(224, et, 5.6))
    n = outlined(ni, 0.6); n.alpha_composite(glow(224, nt, 5.6))
    save_all('Fish_Pit_OldBogey', e, n)
    lure_trophy().save(os.path.join(T, 'Cesspit', 'PitOldBogeyLure.png'))
    kawa_dish(); nabe_dish()
