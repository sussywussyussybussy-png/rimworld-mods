// The things around God (Defs\God.xml).
//   nautilus horn  - the King of Herrings brings it (Envoy.cs): after the third message it carries, or when it is
//                    killed. A pawn blows into it, and he comes.
//   God's watch    - what he leaves: worn on the wrist. Its wearer can stop time and go on moving through it, for as
//                    long as they like (everything else simply does not tick; GodTime).
//   God's will     - what he leaves: his will, signed and sealed. Lying on the ground it can be right-clicked at any
//                    time: "-> call god". He comes without a fight and grants what he is asked (AI Minds).
using System;
using System.Collections.Generic;
using HarmonyLib;
using LudeonTK;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class GodItems
    {
        public const string Horn = "OS_NautilusHorn", Watch = "OS_GodWatch", Will = "OS_GodsWill";
        static ThingDef watchDef, willDef;
        static bool looked;

        static void Look()
        {
            if (looked) return;
            looked = true;
            watchDef = DefDatabase<ThingDef>.GetNamedSilentFail(Watch);
            willDef = DefDatabase<ThingDef>.GetNamedSilentFail(Will);
        }

        public static bool IsLoot(ThingDef d) { return d != null && (d.defName == Horn || d.defName == Watch || d.defName == Will); }

        public static void Patch(Harmony h, List<string> notes)
        {
            GodTime.Patch(h, notes);
            GodAudio.Patch(h);
            h.Patch(AccessTools.Method(typeof(ReachabilityImmediate), "CanReachImmediate",
                new[] { typeof(IntVec3), typeof(LocalTargetInfo), typeof(Map), typeof(PathEndMode), typeof(Pawn) }), null,
                new HarmonyMethod(typeof(GodItems), "Reach_Post"));
            System.Reflection.MethodInfo block = AccessTools.Method(typeof(PawnUtility), "AnyPawnBlockingPathAt");
            if (block != null) h.Patch(block, null, new HarmonyMethod(typeof(GodItems), "Blocking_Post"));
            else notes.Add("God: NO PawnUtility.AnyPawnBlockingPathAt (his body may block paths)");
            notes.Add("God: above");
        }

        // Melee: anywhere on a hand or along the snout counts as touching him.
        static void Reach_Post(IntVec3 start, LocalTargetInfo target, Map map, ref bool __result)
        {
            if (__result || !target.HasThing) return;
            GodPart p = target.Thing as GodPart;
            if (p == null || !p.Spawned) return;
            GodSea s = GodSea.For(map);
            if (s == null || !s.active) return;
            for (int i = 0; i < 9; i++)
                if (s.Covers(p, start + GenAdj.AdjacentCellsAndInside[i])) { __result = true; return; }
        }

        // A pawn entered in cells other than its own (God's body, the anomalies' long and big bodies) only blocks
        // the way in the cell it really stands in: elsewhere it is something to hit, not a wall of people.
        static void Blocking_Post(IntVec3 c, Pawn forPawn, ref bool __result)
        {
            if (!__result || forPawn == null || forPawn.Map == null || !c.InBounds(forPawn.Map)) return;
            List<Thing> l = c.GetThingList(forPawn.Map);
            bool extraOnly = false;
            for (int i = 0; i < l.Count; i++)
            {
                Pawn q = l[i] as Pawn;
                if (q == null || q == forPawn) continue;
                if (q.Position == c) return;                 // someone really standing there: as the game decided
                extraOnly = true;
            }
            if (extraOnly) __result = false;
        }

        public static void StripRanks()
        {
            foreach (string dn in new[] { "OS_GodHead", "OS_GodHand" })
            {
                ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(dn);
                if (d == null || d.comps == null) continue;
                d.comps.RemoveAll(cp => cp != null && cp.GetType().Name == "CompProperties_MobRank");
                if (d.inspectorTabs != null) d.inspectorTabs.RemoveAll(t => t != null && t.FullName != null && t.FullName.StartsWith("IsekaiLeveling"));
                if (d.inspectorTabsResolved != null) d.inspectorTabsResolved.RemoveAll(t => t != null && t.GetType().FullName.StartsWith("IsekaiLeveling"));
            }
        }

        public static bool WearsWatch(Pawn p)
        {
            Look();
            if (p == null || watchDef == null || p.apparel == null) return false;
            List<Apparel> w = p.apparel.WornApparel;
            for (int i = 0; i < w.Count; i++) if (w[i].def == watchDef) return true;
            return false;
        }

        // ---- the horn: from the King of Herrings. If he is dead and it was somehow never given, it washes up at home.
        public static void WashUpHorn(GodWorld w)
        {
            if (w.hornGiven || Find.TickManager.TicksGame % 2500 != 1234) return;
            EnvoyWorld f = EnvoyWorld.Get;
            if (f == null || !f.slain) return;
            Map map = Find.AnyPlayerHomeMap;
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(Horn);
            if (map == null || d == null) return;
            IntVec3 at = DropCellFinder.TradeDropSpot(map);
            Thing placed;
            if (!GenPlace.TryPlaceThing(ThingMaker.MakeThing(d), at, map, ThingPlaceMode.Near, out placed) || placed == null) return;
            w.hornGiven = true;
            placed.SetForbidden(false, false);
            Find.LetterStack.ReceiveLetter("A shell the messenger was carrying",
                "Something the King of Herrings had with it has found its way to you: the shell of a nautilus, as long as an arm, bored through at the tip like a horn.\n\n"
                + "It is warm. If you hold it to your ear you do not hear the sea. You hear a clock.\n\nSomeone could blow into it.",
                LetterDefOf.NeutralEvent, new LookTargets(placed));
        }

        public static void DropLoot(Map map, IntVec3 at, bool first)
        {
            var dropped = new List<Thing>();
            string list = "";
            // what he leaves of himself: the shell, let go of nearly all its size, with what he had on him inside it
            LeviathanCarcass body = Carcass.Open(map, at, "God", Rand.Range(0f, Mathf.PI * 2f), false);
            if (body != null) at = body.Position;
            string[] defs = first ? new[] { Watch, Will, "Gold" } : new[] { "Gold" };
            foreach (string n in defs)
            {
                ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(n);
                if (d == null) continue;
                Thing t = ThingMaker.MakeThing(d);
                if (n == "Gold") t.stackCount = Mathf.Min(d.stackLimit, first ? 500 : 150);
                Thing placed;
                if (Carcass.Place(t, at, map, out placed) && placed != null)
                {
                    if (!(placed is LeviathanCarcass)) placed.SetForbidden(false, false);
                    if (!dropped.Contains(placed)) dropped.Add(placed);
                    list += "\n  - " + (placed is LeviathanCarcass ? d.label : placed.LabelNoCount);
                }
            }
            bool lies = Carcass.IsOpen;
            Carcass.Close();
            Find.LetterStack.ReceiveLetter(first ? "God is dead" : "God is dead, again",
                (first ? (lies ? "He is gone, and the map is still here. Where he lay there is his shell, and it has let go of nearly all its size: it is no bigger now than a hall. Inside it is what he had on him:"
                                : "He is gone, and the map is still here. Where he lay there is no body, only what he had on him:")
                       : "It went the same way. He left less this time:")
                + list + (first ? "\n\nThe watch still runs. The other thing is a document, signed and sealed, and it has your colony's name in it." : "")
                + (lies ? "\n\nThe shell will not rot and nothing will move it. Select it and carve it, or break it open, when you are ready. There is flesh in it. Whether anyone should eat it is your affair." : ""),
                LetterDefOf.PositiveEvent, new LookTargets(dropped));
        }

        // ---- God's will, on the ground: right-click it with nothing selected
        public static void OnGUI()
        {
            Event e = Event.current;
            if (e == null || e.type != EventType.MouseDown || e.button != 1) return;
            if (Current.ProgramState != ProgramState.Playing || Find.CurrentMap == null || RimWorld.Planet.WorldRendererUtility.WorldRendered) return;
            if (Find.Selector.NumSelected > 0 && Find.Selector.SelectedPawns.Count > 0) return;      // with pawns selected, their own menu carries the option
            if (Mouse.IsInputBlockedNow) return;
            Look();
            if (willDef == null) return;
            IntVec3 c = UI.MouseCell();
            if (!c.InBounds(Find.CurrentMap)) return;
            List<Thing> l = c.GetThingList(Find.CurrentMap);
            for (int i = 0; i < l.Count; i++)
            {
                if (l[i].def != willDef) continue;
                CompGodsWill comp = l[i].TryGetComp<CompGodsWill>();
                if (comp == null) return;
                Find.WindowStack.Add(new FloatMenu(new List<FloatMenuOption>(comp.Options())));
                e.Use();
                return;
            }
        }

        [DebugAction("Open Seas", "God: drop the nautilus horn here", false, false, false, false, false, 0, false, actionType = DebugActionType.ToolMap, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevHorn() { DevDrop(Horn); }

        [DebugAction("Open Seas", "God: drop his watch and his will here", false, false, false, false, false, 0, false, actionType = DebugActionType.ToolMap, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevLoot() { DevDrop(Watch); DevDrop(Will); }

        static void DevDrop(string def)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(def);
            if (d != null) GenPlace.TryPlaceThing(ThingMaker.MakeThing(d), UI.MouseCell(), Find.CurrentMap, ThingPlaceMode.Near);
        }
    }

    // Blowing into the nautilus shell.
    public class CompUseEffect_BlowNautilus : CompUseEffect
    {
        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            if (usedBy == null || usedBy.MapHeld == null) return;
            Map map = usedBy.MapHeld;
            try { map = Decks.Root(map); } catch (Exception) { }
            GodSea g = GodSea.For(map);
            if (g == null) return;
            if (g.active) { Messages.Message("The shell makes no sound. He is already here.", usedBy, MessageTypeDefOf.RejectInput, false); return; }
            GodWorld w = GodWorld.Get;
            g.Summon(usedBy, w != null && w.slain);
        }
    }

    // His watch, on a colonist's wrist.
    public class CompGodWatch : ThingComp
    {
        public override IEnumerable<Gizmo> CompGetWornGizmosExtra()
        {
            foreach (Gizmo g in base.CompGetWornGizmosExtra()) yield return g;
            Apparel ap = parent as Apparel;
            Pawn wearer = ap != null ? ap.Wearer : null;
            if (wearer == null || !wearer.Spawned || wearer.Faction != Faction.OfPlayer) yield break;
            bool mine = GodTime.stopped && GodTime.stopper == wearer;
            var cmd = new Command_Toggle
            {
                defaultLabel = mine ? "Let time run" : "Stop time",
                defaultDesc = "Press the crown. Everything stops where it is: people, animals, machines, bullets in the air, fire. " + wearer.LabelShort
                    + " alone goes on moving through it, for as long as you like. Press it again and the hour goes on as if nothing had happened.",
                icon = parent.def.uiIcon,
                isActive = delegate { return GodTime.stopped && GodTime.stopper == wearer; },
                toggleAction = delegate { GodTime.Stop(wearer, !(GodTime.stopped && GodTime.stopper == wearer)); }
            };
            if (wearer.Downed) cmd.Disable(wearer.LabelShort + " cannot reach the crown.");
            else if (GodTime.stopped && !mine) cmd.Disable("Time is already stopped.");
            yield return cmd;
        }
    }

    // His will.
    public class CompGodsWill : ThingComp
    {
        public IEnumerable<FloatMenuOption> Options()
        {
            Map map = parent.MapHeld;
            if (map == null) yield break;
            try { map = Decks.Root(map); } catch (Exception) { }
            GodSea g = GodSea.For(map);
            if (g == null) yield break;
            if (!g.active)
                yield return new FloatMenuOption("-> call god", delegate { g.Summon(null, true); });
            else if (g.stage == GodSea.Stage.Docile)
                yield return new FloatMenuOption("-> send god away", delegate { g.Leave("Then I am done here. Do call again."); });
            else
                yield return new FloatMenuOption("He is busy.", null);
        }

        public override IEnumerable<FloatMenuOption> CompFloatMenuOptions(Pawn selPawn)
        {
            foreach (FloatMenuOption o in base.CompFloatMenuOptions(selPawn)) yield return o;
            if (!parent.Spawned) yield break;
            foreach (FloatMenuOption o in Options()) yield return o;
        }

        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            foreach (Gizmo g in base.CompGetGizmosExtra()) yield return g;
            if (!parent.Spawned) yield break;
            yield return new Command_Action
            {
                defaultLabel = "Call God",
                defaultDesc = "Read the will aloud. He comes when it is read: not to fight, but to hear what you want of him.",
                icon = parent.def.uiIcon,
                action = delegate { Find.WindowStack.Add(new FloatMenu(new List<FloatMenuOption>(Options()))); }
            };
        }
    }
}
