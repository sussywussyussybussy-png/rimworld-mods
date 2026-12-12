# Art for the bone choir and the mirror floor (rounds 1555-1556), in CesspitArt's style: flat colour, dark outline,
# light from the upper left. Run from OpenSeas/: python3 Source/AudioGen/cloud/PitArt_ChoirMirror.py mirrorgaze
import sys, os; sys.path.insert(0, os.path.dirname(__file__)); from CesspitArt import *


def _eye(d, cx, cy, w, h, white, iris, pupil, lid, flip=False):
    # an almond eye centred on (cx, cy): the white, the iris, the pupil, a glint, a lid line
    pts = []
    for k in range(0, 33):
        t = k / 32.0
        x = cx - w + 2 * w * t
        y = h * (1 - (2 * t - 1) ** 2)
        pts.append((x, cy - y))
    for k in range(32, -1, -1):
        t = k / 32.0
        x = cx - w + 2 * w * t
        y = h * (1 - (2 * t - 1) ** 2) * 0.8
        pts.append((x, cy + y))
    if flip: pts = [(x, 2 * cy - y) for (x, y) in pts]
    d.polygon(pts, fill=white, outline=OUTLINE)
    r = h * 0.62
    d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=iris, outline=OUTLINE, width=2)
    r2 = r * 0.5
    d.ellipse([cx - r2, cy - r2, cx + r2, cy + r2], fill=pupil)
    gy = cy - r * 0.45 if not flip else cy + r * 0.45
    d.ellipse([cx - r * 0.55 - 3, gy - 3, cx - r * 0.55 + 3, gy + 3], fill=(255, 255, 255, 255))
    d.line(pts[:33], fill=lid, width=4)


def mirrorgaze():
    # round 1556: the look-into-the-mirror-floor button: an oval of the silver mirror floor, an eye above its surface
    # line looking down, and the same eye below it looking back up, a little paler
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    silver, deep = (196, 212, 226, 255), (150, 168, 186, 255)
    d.ellipse([8, 60, 120, 122], fill=deep, outline=OUTLINE, width=4)                                    # the floor
    d.ellipse([14, 64, 114, 116], fill=silver)
    for (a, b) in (((24, 80), (46, 70)), ((22, 92), (36, 86)), ((84, 108), (104, 98))):                  # shine streaks
        d.line([a, b], fill=(244, 250, 255, 255), width=3)
    _eye(d, 64, 88, 30, 14, (226, 232, 238, 255), (120, 150, 176, 255), (40, 50, 62, 255), (110, 124, 140, 255), flip=True)   # the reflection
    _eye(d, 64, 38, 34, 22, (246, 242, 232, 255), (76, 120, 150, 255), (22, 28, 34, 255), OUTLINE)      # the eye, looking down
    im.save(OUT + 'PitMirrorGaze.png')


if __name__ == '__main__':
    for n in sys.argv[1:]: globals()[n]()
