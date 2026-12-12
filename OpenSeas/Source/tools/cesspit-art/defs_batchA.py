# Batch A defs: railway station, lighthouse, department store, planetarium. Written to a defs file of their own.
#   python defs_batchA.py "<...>/Source/staged/files/Defs/CesspitPlacesA.xml"
# Layer gensteps whose random <features> should be 0 (the layouts place them): Station, Lighthouse, Store, Planetarium
# -- done at merge, not here (LAYERS_TO_ZERO stays empty: that edits Cesspit.xml).
import runpy, os, sys
P = "PassThroughOnly"
ITEMS = [
    # the railway station
    ("StationClock", "station clock", "The great round clock of the drowned railway station on its green iron pillar, its face as white as a plate. It stopped at a quarter to, and everybody under it still looks up at it, now and then, out of habit.", 0.4, None, None, "(2.4,2.4)"),
    ("LuggageTrolley", "luggage trolley", "A porter's iron trolley with two big wheels, loaded with a trunk, a case and a hatbox, all labelled for the same place. It was waiting for a train. It is still waiting.", 0.4, P, None),
    ("TeaShutter", "tea room shutter", "The front of the station tea room with its roller shutter pulled down and padlocked, and a card hung on it: CLOSED UNTIL THE NEXT TRAIN. Through a gap at the bottom you can see the cake stand, still full.", 0.8, None, None),
    ("TeaTable", "tea room table", "A little round marble table in the station tea room with its chairs turned upside down on top of it, legs in the air, the way they are put when the floor is going to be swept. The sugar bowl has been left out.", 0.5, None, None),
    # the lighthouse
    ("LanternPane", "lantern pane", "A pane of the lighthouse lantern, thick glass in a bronze lattice gone green, warm to the hand. The great lamp behind it is still lit and still turning, and every so often the beam comes round and goes through you.", 0.6, None, "(255,230,160,0)"),
    ("Foghorn", "fog horn", "The lighthouse fog horn, a red trumpet as wide as a door on its iron housing, pointing out at the dark. On thick nights it still sounds, once, very low, and everything in the water goes still to hear it.", 0.7, None, None),
    ("OilCans", "oil store", "Cans of paraffin for the lamp, red and green, and a drum with a funnel on it, all full. The keeper kept the store full to the end. Each can is dated in chalk.", 0.6, None, None),
    ("KeepersDesk", "keeper's desk", "The lightkeeper's desk with the log open on it at the last night: WIND NIL. SEA CALM. LAMP LIT 6.14. The barometer over it has stuck at Fair. The tea in the mug is the same water as everything else.", 0.5, None, None),
    # the department store
    ("GlassCounter", "glass counter", "A counter of glass on a mahogany base, its brass edges worn bright: under the glass are gloves laid out in pairs, scent bottles, hat pins, all priced in a copperplate hand. The bell for service is on the top. Nobody answers it.", 0.6, None, None),
    ("CoatRail", "rail of coats", "A brass rail of coats on wooden hangers, tweed and camel and one in black with a velvet collar, each with its price on a string at the cuff. They sway together when the water moves, like people waiting for a bus.", 0.5, None, None),
    ("HatStand", "hat stand", "A bentwood hat stand in the millinery department, hung with a bowler, a boater and a cloche, as if three customers had taken them off to try something on and not come back for them.", 0.4, None, None),
    ("Mannequin", "mannequin", "A dressmaker's dummy in a blue frock with a price ticket pinned to it, no head, on a turned wooden stand. It has been turned to face the door. Nobody remembers turning it.", 0.4, None, None),
    ("GrandStair", "grand staircase", "The store's grand staircase, white marble with a red runner held down by brass rods, going up between its balustrades to a floor that is not there any more. Nobody uses it. Everyone takes the escalators, which only go down.", 0.9, None, None, "(4.4,4.4)", "(4,4)"),
    ("LiftGate", "lift gate", "The lift, its brass lattice gate drawn across, the car stopped a little below the floor so that you can see its carpet through the gate at the level of your knees. The dial over it points between floors.", 0.9, None, None),
    # the planetarium
    ("DomeSeats", "tip-up seats", "A row of tip-up seats in blue plush gone black, all facing up. One of them is down, as if somebody were sitting in it, watching the stars of a sky that never was.", 0.3, P, None),
    ("Orrery", "orrery", "A brass orrery on its table, a gilt sun in the middle and the planets going round it on their wires, slowly, by themselves. There are more planets on it than there ought to be. One of them is going the other way.", 0.6, None, None),
    ("ProjectorConsole", "lecturer's console", "The lecturer's sloping desk of dials and switches, a little green lamp still lit over a script whose last page says: AND NOW, IF YOU LOOK DIRECTLY OVERHEAD. The pointer is laid across it.", 0.6, None, None),
]
runpy.run_path(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'make_feature_defs.py'), init_globals={'ITEMS': ITEMS, 'LAYERS_TO_ZERO': []})
