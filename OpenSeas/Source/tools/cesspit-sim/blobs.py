# Finds solid blocks of Wall in a harness image: sys.argv[1] = png, prints blobs with >10 fully-walled cells.
import sys
from PIL import Image
im = Image.open(sys.argv[1]).convert('RGB'); px = im.load()
H = (im.size[1]) // 4
W = (im.size[0] - 260) // 4
WALL = (60, 58, 70)
def col(x, z): return px[x * 4 + 1, (H - 1 - z) * 4 + 1]
allw = set((x, z) for x in range(W) for z in range(H) if col(x, z) == WALL)
done = set(); blobs = []
for c in allw:
    if c in done: continue
    comp = {c}; st = [c]; done.add(c)
    while st:
        x, z = st.pop()
        for dx, dz in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            n = (x + dx, z + dz)
            if n in allw and n not in done: done.add(n); comp.add(n); st.append(n)
    inner = [(x, z) for (x, z) in comp if all((x + dx, z + dz) in comp for dx, dz in ((1, 0), (-1, 0), (0, 1), (0, -1)))]
    if len(inner) > 10:
        blobs.append((len(inner), min(p[0] for p in inner), max(p[0] for p in inner), min(p[1] for p in inner), max(p[1] for p in inner)))
print(sys.argv[1].split('/')[-1], len(blobs), sorted(blobs, reverse=True)[:6])
