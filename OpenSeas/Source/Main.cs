// Open Seas: the open ocean as its own thing. Swells that roll across deep water regardless of shores (bigger in
// storms) and push boats, rafts and swimming animals; rare tsunamis; sea weather (squalls, tropical storms,
// hurricanes, sea fog, glassy calm) and whirlpools / waterspouts; flotsam drifting in; sea life that now and then
// surfaces for a while before going back down; and swimmer's exhaustion in place of Waves' instant anesthesia.
// Every other mod is found by name, so any of them can be missing. C# 5; see build.sh.
using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class OpenSeasSettings : ModSettings
    {
        public float swells = 0.7f;          // 0 = no ocean swells at all (and no pushing); 1 = full
        public float tsunamis = 1f;          // frequency multiplier, 0 = never
        public float seaWeather = 1f;        // how often sea weather and events happen, 0 = never
        public float flotsam = 1f;           // drifting items, 0 = none
        public float surfacing = 1f;         // sea life surfacing, 0 = none
        public bool pushPawns = true;        // swells move swimming animals (fish never)
        public bool pushVehicles = true;     // swells move boats and rafts
        public bool exhaustion = true;       // swimmer's exhaustion instead of Waves' anesthesia
        public float leviathan = 1f;         // how often the Devil Whale can come in storms, 0 = never
        public float feeder = 1f;            // how often the Feeder comes (feeding, passing, hunting), 0 = never
        public float crab = 1f;              // how often the Beachcomber (the giant crab) visits the shore, 0 = never
        public float driller = 1f;           // how often the Driller bores through a sea floor the colony is on, 0 = never
        public float envoy = 1f;             // how often the King of Herrings comes, 0 = never
        public float fightMusic = 1f;        // volume of the Devil Whale fight music, 0 = off
        public float itemDrift = 1f;         // how strongly the open sea carries loose things, 0 = not at all
        public KeyCode parryKey = KeyCode.V;  // the parry key (None = off)

        public override void ExposeData()
        {
            Scribe_Values.Look(ref swells, "swells", 0.7f);
            Scribe_Values.Look(ref tsunamis, "tsunamis", 1f);
            Scribe_Values.Look(ref seaWeather, "seaWeather", 1f);
            Scribe_Values.Look(ref flotsam, "flotsam", 1f);
            Scribe_Values.Look(ref surfacing, "surfacing", 1f);
            Scribe_Values.Look(ref pushPawns, "pushPawns", true);
            Scribe_Values.Look(ref pushVehicles, "pushVehicles", true);
            Scribe_Values.Look(ref exhaustion, "exhaustion", true);
            Scribe_Values.Look(ref leviathan, "leviathan", 1f);
            Scribe_Values.Look(ref feeder, "feeder", 1f);
            Scribe_Values.Look(ref crab, "crab", 1f);
            Scribe_Values.Look(ref driller, "driller", 1f);
            Scribe_Values.Look(ref envoy, "envoy", 1f);
            Scribe_Values.Look(ref fightMusic, "fightMusic", 1f);
            Scribe_Values.Look(ref itemDrift, "itemDrift", 1f);
            Scribe_Values.Look(ref parryKey, "parryKey", KeyCode.V);
        }
    }

    public class OpenSeasMod : Mod
    {
        public static OpenSeasSettings Settings;
        public static bool ListeningForKey;

        public OpenSeasMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<OpenSeasSettings>();
            var h = new Harmony("local.openseas");
            var notes = new List<string>();
            Exhaustion.Patch(h, notes);
            Islands.Patch(h, notes);
            NoDraftedSwimOption.Patch(h, notes);
            SwimMoveOrders.Patch(h, notes);
            try { DeckLevels.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] keeping ships' decks to one level: " + e.Message); }
            try { SunkCrew.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] a sunken ship's people: " + e.Message); }
            try { SmoothSailing.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] ships under way with no path: " + e.Message); }
            try { InteriorPortals.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] ships' decks and Vehicle Interior Framework: " + e.Message); }
            try { DeckView.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] decks as one level: " + e.Message); }
            try { DeckBands.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] a stacked deck's cells: " + e.Message); }
            try { SeaLevelView.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] the sea's surface view: " + e.Message); }
            try { ShipCannons.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] ship cannons on any deck: " + e.Message); }
            SeaWeather.Patch(h, notes);
            Surfacing.Patch(h, notes);
            Diving.Patch(h, notes);
            LeviathanSea.Patch(h, notes);
            Favor.Patch(h, notes);
            WavesGuard.Patch(h, notes);
            FightMusic.Patch(h, notes);
            ItemDrift.Patch(h, notes);
            Parry.Patch(h, notes);
            Feeder.Patch(h, notes);
            Crab.Patch(h, notes);
            Driller.Patch(h, notes);
            Ripsaw.Patch(h, notes);
            Envoy.Patch(h, notes);
            Cooking.Patch(h, notes);
            Cesspit.Patch(h, notes);       // THE CESSPIT (Cesspit.cs): before the fish, so its terrain is there first
            FishKinds.Patch(h, notes);
            Specialties.Patch(h, notes);
            try { LiveFish.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] live fish: " + e.Message); }
            try { PitCatch.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] catching fish alive in the cesspit: " + e.Message); }
            try { Exclusive.Patch(h, notes); } catch (Exception e) { Log.Error("[Open Seas] Exclusive: " + e); }
            try { NetMelee.Patch(h, notes); } catch (Exception e) { Log.Error("[Open Seas] the hand net: " + e); }
            PitImagine.PatchRenames(h);
            try { PitPlanetarium.PatchMoon(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] moonlit gardens: " + e.Message); }
            try { PitMenagerie.PatchBars(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] eel bars in a cell: " + e.Message); }
            try { PitMusic.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] the cesspit's music: " + e.Message); }
            try { CantorMusic.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] the Cantor's music: " + e.Message); }
            try { PitStranded.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] fish thrown up on the cesspit's sand: " + e.Message); }
            FishGrade.Patch(h, notes);
            BarProgress.Patch(h, notes);
            Carey.Patch(h, notes);
            CareyGear.Patch(h, notes);
            PinionPaths.Patch(h, notes);
            try { MeleeAnimDecks.Patch(notes); } catch (Exception e) { Log.Warning("[Open Seas] Melee Animation on decks: " + e.Message); }
            CareyMusic.Patch(h);
            OceanFloorFix.Patch(h, notes);
            try { ShipFishing.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] ship fishing: " + e.Message); }
            try { CarrierLaunch.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] planes from ships' decks: " + e.Message); }
            try { SeatFire.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] shooting from seats: " + e.Message); }
            try { Patch_FishBodyDeSpawn.Patch(h, notes); } catch (Exception e) { Log.Warning("[Open Seas] big fish bodies: " + e.Message); }
            Log.Message("[Open Seas] " + string.Join("; ", notes.ToArray()) + ".");
        }

        public override string SettingsCategory() { return "Open Seas"; }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            var l = new Listing_Standard();
            l.ColumnWidth = (inRect.width - 34f) * 0.5f;        // two columns: the sea on the left, what lives in it on the right
            l.Begin(inRect);
            l.Label("Ocean swell intensity: " + Pct(Settings.swells) + (Settings.swells <= 0.001f ? " (off)" : ""), -1f, (TipSignal?)new TipSignal(
                "How big open-ocean swells are and how hard they hit. 0% turns them off entirely; 100% is the intended sea; up to 200% for a wilder one. Storms and hurricanes scale up from this baseline."));
            Settings.swells = Snap(l.Slider(Settings.swells, 0f, 2f));
            l.Label("Tsunamis: " + Pct(Settings.tsunamis) + (Settings.tsunamis <= 0.001f ? " (never)" : ""), -1f, (TipSignal?)new TipSignal("How often tsunamis happen at sea. 0% = never."));
            Settings.tsunamis = Snap(l.Slider(Settings.tsunamis, 0f, 2f));
            l.Label("Sea weather and events: " + Pct(Settings.seaWeather), -1f, (TipSignal?)new TipSignal("Squalls, tropical storms, hurricanes, sea fog, calm seas, whirlpools and waterspouts. 0% = never."));
            Settings.seaWeather = Snap(l.Slider(Settings.seaWeather, 0f, 2f));
            l.Label("Drifting flotsam: " + Pct(Settings.flotsam), -1f, (TipSignal?)new TipSignal("How often things drift in from the open sea. 0% = never."));
            Settings.flotsam = Snap(l.Slider(Settings.flotsam, 0f, 2f));
            l.Label("Sea life surfacing: " + Pct(Settings.surfacing), -1f, (TipSignal?)new TipSignal("How often sea creatures come up from below for a while. 0% = never."));
            Settings.surfacing = Snap(l.Slider(Settings.surfacing, 0f, 2f));
            l.NewColumn();
            l.Label("The Devil Whale: " + Pct(Settings.leviathan) + (Settings.leviathan <= 0.001f ? " (never)" : ""), -1f, (TipSignal?)new TipSignal("How likely the Devil Whale is to pass by during storms at sea. It is very rare at 100%. 0% = never."));
            Settings.leviathan = Snap(l.Slider(Settings.leviathan, 0f, 2f));
            l.Label("The Feeder: " + Pct(Settings.feeder) + (Settings.feeder <= 0.001f ? " (never)" : ""), -1f, (TipSignal?)new TipSignal("How often the Feeder comes: to eat bodies left in the sea (the bigger the body, the likelier), to pass beneath, and - very rarely - to hunt. 0% = never."));
            Settings.feeder = Snap(l.Slider(Settings.feeder, 0f, 2f));
            l.Label("The Beachcomber: " + Pct(Settings.crab) + (Settings.crab <= 0.001f ? " (never)" : ""), -1f, (TipSignal?)new TipSignal("How often the Beachcomber, the giant crab, comes up onto your shore: to comb the beach and trade, to dance in the evening, to shed his shell. He is harmless unless you hurt him. 0% = never."));
            Settings.crab = Snap(l.Slider(Settings.crab, 0f, 2f));
            l.Label("The Driller: " + Pct(Settings.driller) + (Settings.driller <= 0.001f ? " (never)" : ""), -1f, (TipSignal?)new TipSignal("How often the Driller bores across a sea floor your colony is on, sawing through whatever is in its line. At 100% about every five days, until it is killed. It never comes to the surface. 0% = never."));
            Settings.driller = Snap(l.Slider(Settings.driller, 0f, 2f));
            l.Label("The King of Herrings: " + Pct(Settings.envoy) + (Settings.envoy <= 0.001f ? " (never)" : ""), -1f, (TipSignal?)new TipSignal("How often the King of Herrings, the sea god's messenger, comes by (at sea or under it). It harms nobody unless it is attacked, and it will carry word for you. 0% = never."));
            Settings.envoy = Snap(l.Slider(Settings.envoy, 0f, 2f));
            l.Label("Leviathan music: " + Pct(Settings.fightMusic) + (Settings.fightMusic <= 0.001f ? " (off)" : ""), -1f, (TipSignal?)new TipSignal("Volume of the scores that play during a leviathan fight, and of the tune the Beachcomber dances to (scaled by the game's music volume). 0% = off, and the game's own music plays instead."));
            Settings.fightMusic = Snap(l.Slider(Settings.fightMusic, 0f, 1.5f));
            l.Label("Things drifting with the sea: " + Pct(Settings.itemDrift) + (Settings.itemDrift <= 0.001f ? " (off)" : ""), -1f, (TipSignal?)new TipSignal("How strongly the open sea carries loose items and corpses along with the swells and the current. Near the shore, Waves' drift ashore still takes over. 0% = things only drift ashore."));
            Settings.itemDrift = Snap(l.Slider(Settings.itemDrift, 0f, 2f));
            // The parry key: click, then press a key (or a side mouse button). Esc cancels; Backspace turns it off.
            string keyName = ListeningForKey ? "press a key... (Esc: cancel, Backspace: off)" : Settings.parryKey == KeyCode.None ? "off" : Settings.parryKey.ToString();
            if (l.ButtonTextLabeled("Parry key (inhabited or drafted pawns)", keyName)) ListeningForKey = !ListeningForKey;
            if (ListeningForKey) Listen();
            l.CheckboxLabeled("Swells hit and carry swimmers and animals", ref Settings.pushPawns, "People and animals in the open sea. Fish and other sea creatures ride the swell and are never pushed.");
            l.CheckboxLabeled("Swells move boats and rafts", ref Settings.pushVehicles);
            l.CheckboxLabeled("Swimmer's exhaustion (instead of Waves' anesthesia)", ref Settings.exhaustion,
                "A swimmer who runs out of energy struggles, slows down and starts slipping under, instead of being knocked out on the spot.");
            l.End();
        }

        static void Listen()
        {
            Event e = Event.current;
            if (e == null) return;
            if (e.type == EventType.KeyDown && e.keyCode != KeyCode.None)
            {
                if (e.keyCode == KeyCode.Escape) { }
                else if (e.keyCode == KeyCode.Backspace || e.keyCode == KeyCode.Delete) Settings.parryKey = KeyCode.None;
                else Settings.parryKey = e.keyCode;
                ListeningForKey = false;
                e.Use();
            }
            else if (e.type == EventType.MouseDown && e.button >= 2 && e.button <= 6)
            {
                Settings.parryKey = (KeyCode)((int)KeyCode.Mouse0 + e.button);
                ListeningForKey = false;
                e.Use();
            }
        }

        public override void WriteSettings() { ListeningForKey = false; base.WriteSettings(); }

        static string Pct(float f) { return Mathf.RoundToInt(f * 100f) + "%"; }
        static float Snap(float f) { return Mathf.Round(f * 20f) / 20f; }
    }
}
