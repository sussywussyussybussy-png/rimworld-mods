# The night versions' defs (round 2, PitNightShift.cs), into staged/files/Defs/CesspitNight.xml. Each is a copy of its
# day def (same size, passability, fill) with the night texture, a night label and description, and a light.
#   python defs_night.py
import re, glob, os
DEFS = os.path.join(os.path.dirname(__file__), '..', '..', 'staged', 'files', 'Defs')
# day, night, label, glow radius, glow colour (or None), description
NIGHT = [
    ("BigWheel", "BigWheelLit", "big wheel, lit", 9, "(255,214,130,0)", "The big wheel of the drowned fairground at night, every bulb along its rim and its spokes lit. It turns, very slowly, with nobody in the cars. There is nothing down here to make the light, and nothing to turn it, and it goes round all the same until the morning."),
    ("PrizeStall", "PrizeStallLit", "prize stall, lit", 4, "(255,214,130,0)", "A prize stall of the drowned fairground with its string of bulbs lit along the awning, the china dogs and the goldfish bowls shining on the shelves. Roll up, the empty stall says, in the dark. Everybody wins."),
    ("ShowmansWagon", "ShowmansWagonLit", "showman's wagon, lit", 4, "(255,200,110,0)", "A showman's wagon of the drowned fairground with lamplight in its windows at night, as if somebody were home and getting ready for the evening. Nobody answers a knock. Through the glass the kettle is on the stove."),
    ("LanternPane", "LanternPaneLit", "lantern, lit", 12, "(255,246,214,0)", "The lantern room of the drowned lighthouse at night, the great lamp lit behind the brass lattice. There is no oil left in the tanks and nobody to trim the wick. It lights at dusk regardless, and the beam goes out over the water nobody sails."),
    ("TeaShutter", "TeaShutterOpen", "tea room, open", 4, "(255,214,130,0)", "The station tea room at night, its shutter rolled up and the counter lamplit: cups set out upside down on their saucers, the urn on, the buns under glass. Open for the last train. It is the only time it opens."),
    ("MusicStand", "MusicStandLit", "music stand, lamp lit", 3, "(255,214,130,0)", "A music stand on the drowned bandstand at night, a little brass lamp clipped to the top and lit over the music, which is open at a waltz. The pages turn by themselves at the end of every line."),
    ("IronLamppost", "IronLamppostLit", "lamppost, lit", 7, "(255,220,150,0)", "An iron lamppost at night, its gas mantle lit and hissing softly. Nobody came round with the pole to light it. They come on along the drowned streets at dusk, one after another, and go out one after another at dawn."),
    ("MotorCar", "MotorCarLit", "motor car, headlamps on", 5, "(255,236,190,0)", "A motor car never collected from the drowned garage, its headlamps on at night and its engine quite cold. Some of them do this. The same ones, every night, as if they were waiting to be driven home."),
    ("Narrowboat", "NarrowboatLit", "narrowboat, lamps lit", 4, "(255,200,110,0)", "A narrowboat moored on the drowned canal with lamplight in every porthole at night and a lamp lit on the stern. Through the glass, the cabin is laid for supper for two, and the brass is polished."),
    ("HouseHearth", "HouseHearthLit", "hearth, fire lit", 5, "(255,150,60,0)", "A hearth in a house of the drowned town with a fire in it at night, a good one, banked up, the pot on its hook beginning to steam. No one has been in. The chair in front of it is still pulled up close."),
    ("GreatEgg", "GreatEggGlow", "great egg, glowing", 4, "(220,240,180,0)", "The great egg at night, lit from inside with a pale green light, so that the shape curled inside the shell can be seen plainly. It is bigger than it was. Now and then it moves."),
    ("SunkDinghy", "SunkDinghyLantern", "sunk dinghy, lantern lit", 4, "(255,210,120,0)", "A dinghy sunk in the ship graveyard with a storm lantern standing in it at night, lit. Nobody rows it. In the morning the lantern is gone and there are wet footprints in the silt going nowhere."),
    ("HorrorsCurtain", "HorrorsCurtainOpen", "curtain, drawn back", 0, None, "The black curtain over the chamber of horrors in the drowned waxworks, drawn back at night and tied with its gold cords, as if for a private view. Beyond it it is dark. Two eyes in the dark do not blink."),
    ("CoatPegs", "CoatPegsEmpty", "coat pegs, empty", 0, None, "The coat pegs of the drowned school at night, every peg empty: the coats, the satchels, the caps all gone, as if the children had come for them at home time. A scarf has been dropped on the floor. In the morning they are all back."),
]
src = {}
for f in glob.glob(os.path.join(DEFS, '*.xml')):
    if f.endswith('CesspitNight.xml'): continue
    t = open(f, encoding='utf-8').read()
    for m in re.finditer(r'<ThingDef ParentName="OS_PitFeatureBase">.*?</ThingDef>', t, re.S):
        d = re.search(r'<defName>OS_PitFeature_(\w+)</defName>', m.group(0))
        if d: src[d.group(1)] = m.group(0)
out = ['<?xml version="1.0" encoding="utf-8"?>', '<Defs>', '  <!-- round 2 of the perfect cesspit: the night versions (PitNightShift.cs); made by tools/cesspit-art/defs_night.py -->']
for day, night, label, rad, col, desc in NIGHT:
    b = src[day].replace('\r\n', '\n')
    b = b.replace('<defName>OS_PitFeature_%s</defName>' % day, '<defName>OS_PitFeature_%s</defName>' % night)
    b = re.sub(r'<label>[^<]*</label>', '<label>%s</label>' % label, b, 1)
    b = re.sub(r'<description>.*?</description>', '<description>%s</description>' % desc.replace("&", "&amp;"), b, 1, re.S)
    b = re.sub(r'<texPath>[^<]*</texPath>', '<texPath>OpenSeas/Cesspit/Features/%s</texPath>' % night, b, 1)
    b = re.sub(r'<graphicClass>[^<]*</graphicClass>', '<graphicClass>Graphic_Single</graphicClass>', b, 1)
    if rad:
        li = '      <li Class="CompProperties_Glower">\n        <glowRadius>%d</glowRadius>\n        <glowColor>%s</glowColor>\n      </li>\n' % (rad, col)
        if 'CompProperties_Glower' in b: b = re.sub(r'      <li Class="CompProperties_Glower">.*?</li>\n', li, b, 1, re.S)
        elif '<comps>' in b: b = b.replace('<comps>\n', '<comps>\n' + li, 1)
        else: b = b.replace('</ThingDef>', '  <comps>\n' + li + '    </comps>\n  </ThingDef>')
    out.append('  ' + b)
out.append('</Defs>')
p = os.path.join(DEFS, 'CesspitNight.xml'); open(p, 'w', encoding='utf-8').write('\n'.join(out) + '\n')
import xml.dom.minidom; xml.dom.minidom.parse(p); print('xml ok', len(NIGHT))
