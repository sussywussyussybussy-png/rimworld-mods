# The bone carp redrawn (16 Dec; the user: "bone carp dont look like skeletons"). It was a pale carp barred grey where
# its ribs lie, and read as a plain striped carp. Now it is a carp as clear as water, like a glass catfish, so that what
# anyone sees of it is its skeleton swimming: a white skull with a great dark eye socket and the eye shining in it, the
# jaw bones and two whisker barbels, the gill cover an arc of bone, the spine a chain of vertebrae with the ribs hung
# down off it and the fine spines up, and every fin only its rays, white, in a ghost of fin; round it all the faint
# outline of the body, glassy, a little blue. East: from the side. North: from above, the skull with its two sockets, the
# spine down the middle, the ribs out either side, the pectoral rays fanned, the tail fan at the bottom.
#   python art_bonecarp.py <OpenSeas Textures>
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_redraw573.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_redraw568.py')", repr(os.path.join(here, 'art_redraw568.py')))
exec(src[src.index("import sys"):src.index("save_all('Fish_Pit_MothJelly'")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops

BONE, BONED, BONEL = (238, 232, 212, 255), (160, 150, 128, 255), (255, 252, 240, 255)
GHOST, GHOSTE = (190, 220, 230, 70), (220, 240, 246, 170)
FINM = (210, 230, 236, 50)


def bone_line(d, pts, w):
    d.line(sc(pts), fill=OL, width=lw(w + 1.6), joint='curve')
    d.line(sc(pts), fill=BONE, width=lw(w), joint='curve')


def ray_fin(d, root, tips, membrane=True):
    # a fin that is only its rays: a ghost of membrane, white rays from the root out to each tip
    if membrane: d.polygon(sc([root] + tips), fill=FINM)
    for t in tips:
        mx, my = (root[0] + t[0]) / 2, (root[1] + t[1]) / 2
        bone_line(d, [root, (mx, my), t], 1.1)


def vertebrae(d, spine, r):
    for k, (x, y) in enumerate(spine):
        rr = r * (1 - 0.55 * k / float(len(spine)))
        d.ellipse(sc([(x - rr * 1.15, y - rr), (x + rr * 1.15, y + rr)]), fill=BONE, outline=OL, width=lw(0.8))
        d.line(sc([(x - rr * 0.4, y - rr * 0.4), (x + rr * 0.3, y - rr * 0.4)]), fill=BONEL, width=lw(0.8))


def east_view():
    rnd = random.Random(16001)
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(46, 114), (80, 110), (120, 108), (156, 110), (178, 114)], 12)
    ws = [10, 22, 30, 32, 28, 20, 10]
    top, bot, body = body_of(spine, ws, 0.14)
    # the ghost of the body, glassy
    d.polygon(sc(body), fill=GHOST)
    d.line(sc(body + [body[0]]), fill=GHOSTE, width=lw(1.6))
    # fins: tail fan, dorsal, pelvic, anal, pectoral: rays only
    ray_fin(d, (48, 114), [(16, 82), (22, 96), (30, 108), (28, 114), (30, 120), (22, 132), (16, 146)])
    ray_fin(d, (96, 84), [(98, 66), (106, 62), (116, 62), (126, 66), (134, 74), (138, 82)])
    ray_fin(d, (112, 134), [(104, 154), (110, 156), (116, 154)])
    ray_fin(d, (78, 128), [(66, 146), (72, 148), (80, 146), (86, 140)])
    # the spine and its ribs, hung down; the fine spines up
    sp = [(x, y - 2) for x, y in spline([(52, 113), (90, 108), (130, 106), (150, 107)], 14)]
    for k, (x, y) in enumerate(sp):
        if 3 <= k <= 11:
            h = 16 + 8 * math.sin(math.pi * (k - 3) / 8.0)
            bone_line(d, [(x, y), (x - 2, y + h * 0.5), (x - 6, y + h)], 1.6)
        if k >= 1:
            bone_line(d, [(x, y), (x - 3, y - 9 - 4 * math.sin(math.pi * k / 14.0))], 1.0)
    vertebrae(d, sp[::-1], 3.6)
    # the skull: braincase, a great dark socket with the eye shining in it, jaws, gill cover
    sk = blob(166, 104, 20, 16, 60)
    d.polygon(sc(sk), fill=BONE, outline=OL)
    d.polygon(sc([(176, 112), (194, 114), (190, 120), (172, 122)]), fill=BONE, outline=OL)       # the lower jaw
    d.polygon(sc([(170, 100), (192, 104), (194, 110), (174, 110)]), fill=BONE, outline=OL)        # the snout
    d.line(sc([(176, 112), (192, 112)]), fill=BONED, width=lw(1.0))
    d.ellipse(sc([(162, 92), (180, 108)]), fill=(28, 30, 40, 255), outline=OL)                      # the socket
    eye(d, 171, 100, 4.2, (90, 170, 200, 255))
    d.arc(sc([(138, 90), (162, 128)]), 300, 70, fill=OL, width=lw(3.2))                            # the gill cover
    d.arc(sc([(138, 90), (162, 128)]), 300, 70, fill=BONE, width=lw(1.8))
    for k in range(3): d.line(sc([(156 - k * 5, 98 + k * 2), (152 - k * 5, 112 + k * 2)]), fill=BONED, width=lw(0.9))
    ray_fin(d, (150, 116), [(130, 128), (132, 134), (138, 138)])                                    # the pectoral
    # whisker barbels
    for k in (0, 1):
        bone_line(d, [(190, 116 + k * 3), (198, 124 + k * 4), (194, 134 + k * 4)], 0.9)
    return im


def north_view():
    rnd = random.Random(16002)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    spine = spline([(cx, 30), (cx + 2, 70), (cx - 2, 112), (cx + 2, 150), (cx, 176)], 12)
    pts = [(y, x) for x, y in spine]                    # body_of works along x: build it sideways, then swap back
    top, bot, body = body_of(pts, [8, 20, 24, 22, 16, 10, 6], 0.14)
    body = [(y, x) for x, y in body]
    d.polygon(sc(body), fill=GHOST)
    d.line(sc(body + [body[0]]), fill=GHOSTE, width=lw(1.6))
    ray_fin(d, (cx, 174), [(cx - 30, 210), (cx - 18, 206), (cx - 8, 200), (cx, 198), (cx + 8, 200), (cx + 18, 206), (cx + 30, 210)])
    for s in (-1, 1):
        ray_fin(d, (cx + s * 14, 66), [(cx + s * 40, 70), (cx + s * 42, 80), (cx + s * 38, 90), (cx + s * 30, 94)])
        ray_fin(d, (cx + s * 8, 122), [(cx + s * 24, 132), (cx + s * 24, 138), (cx + s * 18, 142)])
    sp = spline([(cx + 1, 56), (cx - 2, 100), (cx + 1, 140), (cx, 170)], 16)
    for k, (x, y) in enumerate(sp):
        if 2 <= k <= 11:
            w = 12 + 7 * math.sin(math.pi * (k - 2) / 9.0)
            for s in (-1, 1): bone_line(d, [(x, y), (x + s * w * 0.6, y + 2), (x + s * w, y + 6)], 1.4)
    vertebrae(d, sp[::-1], 3.4)
    # the skull from above: wide at the back, the snout forward, two sockets
    sk = blob(cx, 40, 17, 22, 60)
    d.polygon(sc(sk), fill=BONE, outline=OL)
    d.polygon(sc([(cx - 9, 26), (cx - 6, 12), (cx + 6, 12), (cx + 9, 26)]), fill=BONE, outline=OL)
    for s in (-1, 1):
        d.ellipse(sc([(cx + s * 10 - 6, 28), (cx + s * 10 + 6, 42)]), fill=(28, 30, 40, 255), outline=OL)
        eye(d, cx + s * 11, 35, 3.4, (90, 170, 200, 255))
        bone_line(d, [(cx + s * 5, 14), (cx + s * 12, 8), (cx + s * 18, 10)], 0.9)
    d.line(sc([(cx, 46), (cx, 58)]), fill=BONED, width=lw(1.2))
    return im


e = outlined(east_view(), 0.6)
n = outlined(north_view(), 0.6)
save_all('Fish_Pit_BoneCarp', e, n)
