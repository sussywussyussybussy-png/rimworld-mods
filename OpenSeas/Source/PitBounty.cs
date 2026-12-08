// BANK'S BOUNTIES (round 583). Once Bank has come (PitImagine), every few days Bank asks for one creature of the
// cesspit from a place the colony has already been (CesspitDive.seen): a letter names it, where it lives and by day or
// night, what Bank will pay and how long Bank will wait. Killed by the colony (any colonist, animal or turret of
// ours) before then, it is paid for: silver beside Bank (or beside whoever killed it, if Bank is not about), and Bank
// is so pleased they can Imagine again at once. If the time runs out Bank gives up on it and asks for something else
// a few days later. The bounty stands in the Pit Log's window. Rare visitors are never asked for (they come when they
// come). Not tested in the game. C# 5.
//
// Round 584: harder ones pay more (a creature that hunts divers, double; one that is only out at night, half again).
// And THE RARE VISITOR'S BOUNTY: when a dive's layer has its rare visitor (PitBiomes.Rares), Bank hears of it at
// once (nobody knows how) and offers a great deal for it, beside the ordinary bounty, for as long as that layer lasts.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class PitBounty : GameComponent
    {
        public const int Wait = 420000;             // seven days to bring it in
        public const int Gap = 180000;              // three days before the next one
        public const int First = 60000;             // a day after Bank comes

        public string want;                          // the creature (fish defName), or null
        public int until, next = -1, reward, paid;
        public string rareWant;                      // the rare visitor Bank wants, this dive only (round 584)
        public int rareReward;

        public PitBounty(Game g) { }
        public static PitBounty Get { get { return Current.Game == null ? null : Current.Game.GetComponent<PitBounty>(); } }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref want, "osBountyWant");
            Scribe_Values.Look(ref until, "osBountyUntil", 0);
            Scribe_Values.Look(ref next, "osBountyNext", -1);
            Scribe_Values.Look(ref reward, "osBountyReward", 0);
            Scribe_Values.Look(ref paid, "osBountyPaid", 0);
            Scribe_Values.Look(ref rareWant, "osBountyRareWant");
            Scribe_Values.Look(ref rareReward, "osBountyRareReward", 0);
        }

        static Pawn Bank()
        {
            PitImagine im = PitImagine.Get;
            Pawn b = im == null ? null : im.bank;
            return b != null && !b.Dead && b.Faction == Faction.OfPlayer ? b : null;
        }

        public override void GameComponentTick()
        {
            if (Find.TickManager.TicksGame % 2500 != 1337) return;
            try { Check(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Bank's bounties: " + e, 81223982); }
        }

        void Check()
        {
            Pawn bank = Bank();
            if (bank == null) return;
            int now = Find.TickManager.TicksGame;
            Rare(bank);
            if (next < 0) { next = now + First; return; }
            if (want != null)
            {
                if (now < until) return;
                ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(want);
                Find.LetterStack.ReceiveLetter("Bank gives up", "Nobody brought Bank the " + (d == null ? want : d.label) + ". Bank shrugs: there will be other fish. They will think of something else to ask for in a few days.",
                    LetterDefOf.NeutralEvent, bank);
                want = null;
                next = now + Gap;
                return;
            }
            if (now < next) return;
            Post(bank);
        }

        // what Bank asks for: a creature of a place the colony has been in (not a rare visitor), at random
        void Post(Pawn bank)
        {
            CesspitDive dive = CesspitDive.Get;
            var can = new List<string>();
            var where = new Dictionary<string, PitBiome>();
            if (dive != null && dive.seen != null)
                for (int i = 0; i < dive.seen.Count; i++)
                {
                    PitBiome b = PitBiomes.Named(dive.seen[i]);
                    if (b == null) continue;
                    foreach (string[] r in new string[][] { b.day, b.night })
                        for (int j = 0; j < r.Length; j++)
                            if (!can.Contains(r[j]) && DefDatabase<ThingDef>.GetNamedSilentFail(r[j]) != null) { can.Add(r[j]); where[r[j]] = b; }
                }
            int now = Find.TickManager.TicksGame;
            if (can.Count == 0) { next = now + Gap; return; }
            string pick = can.RandomElement();
            ThingDef fish = DefDatabase<ThingDef>.GetNamedSilentFail(pick);
            PitBiome home = where[pick];
            FishInfo info = FishKinds.OfFish(fish);
            float size = info != null ? info.size : 0.5f;
            int depth = home.Stratum ? 10 : home.depth;
            bool hunts = PitCreatures.Sight(pick, false) > 0f || PitCreatures.Sight(pick, true) > 0f;
            bool nightOnly = Array.IndexOf(home.night, pick) >= 0 && Array.IndexOf(home.day, pick) < 0;
            float hard = (hunts ? 2f : 1f) * (nightOnly ? 1.5f : 1f);
            reward = Mathf.Clamp(Mathf.RoundToInt((fish.BaseMarketValue * 4f + size * 60f + depth * 25f) * hard / 10f) * 10, 60, 1800);
            want = pick;
            until = now + Wait;
            Find.LetterStack.ReceiveLetter("Bank wants " + Find.ActiveLanguageWorker.WithIndefiniteArticle(fish.label),
                "Bank has been thinking about " + Find.ActiveLanguageWorker.WithIndefiniteArticle(fish.label) + ". They will not say why. They want one, killed by the colony, within seven days, and will pay "
                + reward + " silver for it" + (hard > 1f ? " (more than usual: " + (hunts ? "it is dangerous" : "") + (hunts && nightOnly ? ", and " : "") + (nightOnly ? "it is only out at night" : "") + ")" : "") + ".\n\nIt lives " + PitBiomes.WhereWords(home, pick) + "." + (hunts ? " It hunts divers: go armed." : "")
                + "\n\n" + fish.description, LetterDefOf.PositiveEvent, bank);
        }

        // THE RARE VISITOR'S BOUNTY: offered when a layer with its rare visitor is there, withdrawn when it is gone
        void Rare(Pawn bank)
        {
            CesspitDive dive = CesspitDive.Get;
            string now = dive == null || dive.layer == null ? null : PitBiomes.RareNow(dive.layer);
            if (rareWant != null && rareWant != now)
            {
                ThingDef gone = DefDatabase<ThingDef>.GetNamedSilentFail(rareWant);
                Messages.Message("The " + (gone == null ? rareWant : gone.label) + " is gone, and Bank's offer with it. Bank sighs.", bank, MessageTypeDefOf.NeutralEvent, false);
                rareWant = null;
            }
            if (now == null || rareWant == now || !dive.rareCome) return;
            ThingDef fish = DefDatabase<ThingDef>.GetNamedSilentFail(now);
            if (fish == null) return;
            rareWant = now;
            rareReward = Mathf.Clamp(Mathf.RoundToInt(fish.BaseMarketValue * 4f / 50f) * 50, 400, 1600);
            Find.LetterStack.ReceiveLetter("Bank has heard something",
                "Somehow Bank knows there is " + Find.ActiveLanguageWorker.WithIndefiniteArticle(fish.label) + " down there this time, and they want it more than anything: " + rareReward
                + " silver, if the colony kills it before the layer is gone. Nobody knows how Bank knew.\n\n" + fish.description, LetterDefOf.PositiveEvent, bank);
        }

        // from FishPawn.Kill
        public void Killed(FishPawn f, DamageInfo? dinfo)
        {
            if (f == null || f.Fish == null) return;
            bool rare = rareWant != null && f.Fish.defName == rareWant;
            if (!rare && (want == null || f.Fish.defName != want)) return;
            Thing by = dinfo.HasValue ? dinfo.Value.Instigator : null;
            if (by == null || by.Faction != Faction.OfPlayer) return;
            Pawn bank = Bank();
            if (bank == null) return;
            int pay = rare ? rareReward : reward;
            Thing at = bank.Spawned ? (Thing)bank : by.Spawned ? by : null;
            if (at != null)
            {
                Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver);
                silver.stackCount = pay;
                GenPlace.TryPlaceThing(silver, at.Position, at.Map, ThingPlaceMode.Near);
            }
            PitImagine im = PitImagine.Get;
            if (im != null) im.readyAt = Find.TickManager.TicksGame;
            paid++;
            Find.LetterStack.ReceiveLetter("Bank is delighted", (by is Pawn ? ((Pawn)by).LabelShort : "The colony") + " has killed the " + f.Fish.label + " Bank wanted. Bank pays " + pay
                + " silver" + (at == null ? " (or would, but there is nobody about to hand it to)" : "") + ", and is so pleased they can Imagine again at once." + (paid > 1 ? " (Bounties paid so far: " + paid + ".)" : ""),
                LetterDefOf.PositiveEvent, at == null ? new LookTargets(f) : new LookTargets(at));
            if (rare) { rareWant = null; return; }
            want = null;
            next = Find.TickManager.TicksGame + Gap;
        }

        // a line for the Pit Log's window
        public string Line()
        {
            string r = null;
            if (rareWant != null)
            {
                ThingDef rd = DefDatabase<ThingDef>.GetNamedSilentFail(rareWant);
                r = "Bank wants the " + (rd == null ? rareWant : rd.label) + " that is down there now: " + rareReward + " silver, this dive only.";
            }
            if (want == null) return r;
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(want);
            int left = until - Find.TickManager.TicksGame;
            return (r == null ? "" : r + "\n") + "Bank wants " + (d == null ? want : Find.ActiveLanguageWorker.WithIndefiniteArticle(d.label)) + ": " + reward + " silver, " + Mathf.Max(0, left).ToStringTicksToPeriod() + " left.";
        }
    }
}
