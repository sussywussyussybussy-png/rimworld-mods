# contact sheet: python sheet.py out.png name1 name2 ...  (looks in staged and live Features, folders take first file)
import sys, os, glob
from PIL import Image, ImageDraw
dirs=[r'D:/SteamLibrary/steamapps/common/RimWorld/Mods/OpenSeas/Source/staged/files/Textures/OpenSeas/Cesspit/Features', r'D:/SteamLibrary/steamapps/common/RimWorld/Mods/OpenSeas/Textures/OpenSeas/Cesspit/Features']
names=sys.argv[2:]; n=len(names); cols=min(8,n); rows=(n+cols-1)//cols
sh=Image.new('RGBA',(cols*140,rows*156),(70,90,100,255)); d=ImageDraw.Draw(sh)
for i,nm in enumerate(names):
    f=None
    for dd in dirs:
        if os.path.exists(os.path.join(dd,nm+'.png')): f=os.path.join(dd,nm+'.png'); break
        g=sorted(glob.glob(os.path.join(dd,nm,'*.png')))
        if g: f=g[0]; break
    x,y=(i%cols)*140+6,(i//cols)*156+4
    if f: im=Image.open(f).convert('RGBA').resize((128,128)); sh.alpha_composite(im,(x,y))
    d.text((x,y+130),nm[:20],fill=(255,255,255,255))
sh.save(sys.argv[1])
