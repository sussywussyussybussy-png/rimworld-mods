using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    // AMBERGRIS TRADERS (AmbergrisOffers, CompAmbergris, CompUseEffect_Perfume; OS_Ambergris, OS_Perfume,
    // OS_Perfume_Make, OS_Perfumed). Ambergris is what the Devil Whale leaves when it passes in peace
    // (Leviathan.cs). A trader who is on the map, or a trade ship in orbit, notices ambergris lying in the
    // colony: a letter says they will pay well over its price (two and a half times its market value) for
    // all of it, until the next day. While the offer stands each stack of ambergris has an order, "Sell all
    // the ambergris", which takes every stack on the map that is not forbidden and puts the silver down
    // where the stack was. The offer lapses if the trader leaves. After an offer, taken or not, no trader
    // makes another for fifteen days. Two lumps also make a bottle of perfume at a crafting spot; using a
    // bottle gives the wearer some recreation and a good mood for six days, and uses the bottle up.
    public class AmbergrisOffers : MapComponent
    {
        public const string AmberName = "OS_Ambergris";
        const int Day = 60000;
        const float Over = 2.5f;

        public int offerUntil = -1;         // the offer stands until this tick; -1 for none
        public int nextOffer;               // no new offer before this tick
        public string offerFrom = "";       // the trader's name, for the order and the messages
        // THE COUNTED CIRCLE TOLD (Leviathan.cs): the factions whose people have been told of the counted circle,
        // by their load ids; whether the offer that stands is from one of them; and the faction of the trader last found
        public List<string> toldFactions = new List<string>();
        public bool offerTold;
        Faction traderFaction;
        const float ToldOver = 1.1f;
        const int ToldSooner = 7 * Day;
        // THE TRADER'S OWN TALE (Leviathan.cs): no word from a trader before this tick, and the trader last asked
        public int nextTale;
        string taleAsked = "";
        static readonly string[] taleWhere = { "off the northern shoals", "a day's sail to the east", "in the deep water to the south", "past the western reef", "where the cold current turns", "off the cape, close in" };
        static readonly string[] taleWay = { "heading this way", "in no hurry, but turning toward this shore", "following the storms, as they do", "and one of them had left the circle" };

        void TraderTale()
        {
            int now = Find.TickManager.TicksGame;
            if (now < nextTale || toldFactions == null || toldFactions.Count == 0) return;
            if (OpenSeasMod.Settings.leviathan <= 0f || !Sea.IsSeaMap(map)) return;
            OceanWorld ow = OceanWorld.Get;
            if (ow != null && ow.leviathanSlain) return;
            LeviathanSea sea = map.GetComponent<LeviathanSea>();
            if (sea == null || sea.kinWord || sea.WhaleAbout) return;
            string who = TraderHere();
            if (who == null || traderFaction == null || !toldFactions.Contains(traderFaction.GetUniqueLoadID())) return;
            if (who == taleAsked) return;               // this trader has been asked already
            taleAsked = who;
            if (!Rand.Chance(0.34f)) return;
            sea.kinWord = true;
            nextTale = now + 10 * Day;
            Find.LetterStack.ReceiveLetter("Word of the kin",
                who + " brings word back. Their people were told at your bar of the kin that circle off the iron's shore, and they have kept an eye out since: the kin were last seen " + taleWhere[Rand.Range(0, taleWhere.Length)] + ", " + taleWay[Rand.Range(0, taleWay.Length)] + "."
                + "\n\nThe next Devil Whale is likelier to come with any storm until one does.",
                LetterDefOf.NeutralEvent, LookTargets.Invalid);
        }

        // A visitor of this faction has been told. True the first time for that faction.
        public static bool Tell(Map map, Faction f)
        {
            AmbergrisOffers o = For(map);
            if (o == null || f == null || f == Faction.OfPlayer) return false;
            if (o.toldFactions == null) o.toldFactions = new List<string>();
            string id = f.GetUniqueLoadID();
            if (o.toldFactions.Contains(id)) return false;
            o.toldFactions.Add(id);
            return true;
        }

        public AmbergrisOffers(Map map) : base(map) { }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref offerUntil, "osAmberUntil", -1);
            Scribe_Values.Look(ref nextOffer, "osAmberNext");
            Scribe_Values.Look(ref offerFrom, "osAmberFrom", "");
            Scribe_Values.Look(ref offerTold, "osAmberTold");
            Scribe_Values.Look(ref nextTale, "osAmberNextTale");
            Scribe_Values.Look(ref taleAsked, "osAmberTaleAsked", "");
            Scribe_Collections.Look(ref toldFactions, "osAmberToldFactions", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && toldFactions == null) toldFactions = new List<string>();
        }

        public static AmbergrisOffers For(Map map) { return map == null ? null : map.GetComponent<AmbergrisOffers>(); }

        public bool OfferOn { get { return offerUntil >= 0 && Find.TickManager.TicksGame <= offerUntil; } }

        // Every stack of ambergris on the map that may be sold.
        List<Thing> Lumps()
        {
            List<Thing> list = new List<Thing>();
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(AmberName);
            if (def == null) return list;
            List<Thing> all = map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
                if (all[i] != null && all[i].Spawned && !all[i].IsForbidden(Faction.OfPlayer) && !all[i].Position.Fogged(map)) list.Add(all[i]);
            return list;
        }

        public int Price()
        {
            List<Thing> lumps = Lumps();
            float sum = 0f;
            for (int i = 0; i < lumps.Count; i++) sum += lumps[i].MarketValue * lumps[i].stackCount;
            return Mathf.RoundToInt(sum * Over * (offerTold ? ToldOver : 1f));
        }

        // The name of a trader who is here now: one on foot first, then a ship in orbit. Null if there is none.
        string TraderHere()
        {
            traderFaction = null;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p == null || p.trader == null || p.trader.traderKind == null || p.Downed || p.Faction == null) continue;
                if (p.Faction == Faction.OfPlayer || p.HostileTo(Faction.OfPlayer)) continue;
                traderFaction = p.Faction;
                return p.LabelShort + " of " + p.Faction.Name;
            }
            if (map.passingShipManager != null)
                for (int i = 0; i < map.passingShipManager.passingShips.Count; i++)
                {
                    TradeShip ship = map.passingShipManager.passingShips[i] as TradeShip;
                    if (ship != null) return ship.name;
                }
            return null;
        }

        public override void MapComponentTick()
        {
            if (Find.TickManager.TicksGame % 2500 != 77) return;
            try { Check(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the ambergris traders: " + e, 81223539); }
            try { TraderTale(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the trader's own tale: " + e, 81223682); }
        }

        void Check()
        {
            int now = Find.TickManager.TicksGame;
            if (offerUntil >= 0)
            {
                if (now > offerUntil) { offerUntil = -1; Messages.Message(offerFrom + "'s offer for the ambergris has lapsed.", MessageTypeDefOf.NeutralEvent, false); }
                else if (TraderHere() == null) { offerUntil = -1; Messages.Message(offerFrom + " has gone, and the offer for the ambergris with them.", MessageTypeDefOf.NeutralEvent, false); }
                return;
            }
            if (now < nextOffer - ToldSooner) return;
            List<Thing> lumps = Lumps();
            if (lumps.Count == 0) return;
            string who = TraderHere();
            if (who == null) return;
            bool told = traderFaction != null && toldFactions != null && toldFactions.Contains(traderFaction.GetUniqueLoadID());
            if (now < nextOffer && !told) return;
            offerTold = told;
            offerFrom = who;
            offerUntil = now + Day;
            nextOffer = now + 15 * Day;
            int n = 0;
            for (int i = 0; i < lumps.Count; i++) n += lumps[i].stackCount;
            Find.LetterStack.ReceiveLetter("An offer for the ambergris",
                who + " has seen the ambergris in the colony and wants it: " + Price() + " silver for all " + n + (n == 1 ? " lump" : " lumps") + ", which is " + (told ? "two and three quarter" : "two and a half") + " times what it would fetch anywhere else."
                + (told ? "\n\nTheir people were told at your bar of the kin that circle off the iron's shore, and they came asking after the whale; they have put a tenth on the price for the telling." : "")
                + "\n\nThe offer stands for a day, or until they leave. Select the ambergris and use \"Sell all the ambergris\" to take it. Forbidden stacks are kept back. Nobody will make an offer like it again for fifteen days.",
                LetterDefOf.PositiveEvent, new LookTargets(lumps[0]));
        }

        // The order on a stack: everything that may be sold goes, and the silver is put down where this stack was.
        public void Sell(Thing from)
        {
            if (!OfferOn) return;
            List<Thing> lumps = Lumps();
            if (lumps.Count == 0) return;
            int silver = Price();
            IntVec3 at = from != null && from.Spawned ? from.Position : lumps[0].Position;
            for (int i = lumps.Count - 1; i >= 0; i--) lumps[i].Destroy(DestroyMode.Vanish);
            while (silver > 0)
            {
                Thing coins = ThingMaker.MakeThing(ThingDefOf.Silver);
                coins.stackCount = Mathf.Min(silver, ThingDefOf.Silver.stackLimit);
                silver -= coins.stackCount;
                GenPlace.TryPlaceThing(coins, at, map, ThingPlaceMode.Near);
            }
            offerUntil = -1;
            Messages.Message(offerFrom + " has taken the ambergris and paid for it.", new LookTargets(at, map), MessageTypeDefOf.PositiveEvent, false);
        }
    }

    // On ambergris: the order to sell while an offer stands, and a line saying so.
    public class CompAmbergris : ThingComp
    {
        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            foreach (Gizmo g in base.CompGetGizmosExtra()) yield return g;
            AmbergrisOffers o = AmbergrisOffers.For(parent.MapHeld);
            if (o == null || !o.OfferOn || !parent.Spawned) yield break;
            Command_Action sell = new Command_Action();
            sell.defaultLabel = "Sell all the ambergris (" + o.Price() + " silver)";
            sell.defaultDesc = o.offerFrom + " will pay two and a half times its price for every lump of ambergris in the colony that is not forbidden. The silver is put down here.";
            sell.icon = parent.def.uiIcon;
            sell.action = delegate { o.Sell(parent); };
            yield return sell;
        }

        public override string CompInspectStringExtra()
        {
            AmbergrisOffers o = AmbergrisOffers.For(parent.MapHeld);
            if (o == null || !o.OfferOn) return null;
            return "Wanted by " + o.offerFrom + " at two and a half times its price.";
        }
    }

    // A bottle of perfume, put on.
    public class CompUseEffect_Perfume : CompUseEffect
    {
        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            if (usedBy == null) return;
            bool poured = false;
            try
            {
                // AMBERGRIS ON THE WATER (Leviathan.cs): at sea with the whale passing, the bottle goes on the water
                Map sea = Decks.Root(usedBy.Map) ?? usedBy.Map;
                LeviathanSea whale = LeviathanSea.For(sea);
                poured = whale != null && whale.PourScent(usedBy);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] perfume on the water: " + e, 81223585); }
            if (!poured)
            try
            {
                ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_Perfumed");
                if (th != null && usedBy.needs != null && usedBy.needs.mood != null) usedBy.needs.mood.thoughts.memories.TryGainMemory(th);
                if (usedBy.needs != null && usedBy.needs.joy != null) usedBy.needs.joy.CurLevel = Mathf.Min(1f, usedBy.needs.joy.CurLevel + 0.35f);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the perfume: " + e, 81223540); }
            if (parent.stackCount > 1) parent.SplitOff(1).Destroy(DestroyMode.Vanish);
            else parent.Destroy(DestroyMode.Vanish);
        }
    }
}
