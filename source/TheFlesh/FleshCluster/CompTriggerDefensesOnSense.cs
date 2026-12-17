using RimWorld;
using Verse;
using Verse.AI;
using Verse.AI.Group;
using Verse.Noise;
using Verse.Sound;

namespace TheFlesh.FleshCluster
{
    public class CompTriggerDefensesOnSense : ThingComp
    {
        public CompProperties_TriggerDefensesOnSense Props
        {
            get
            {
                return (CompProperties_TriggerDefensesOnSense)this.props;
            }
        }

        public bool Enabled
        {
            get
            {
                return this.ticksUntilEnabled <= 0;
            }
        }
        private int ticksUntilEnabled = 1;
        private bool hasBeenTriggered;

        public override void Initialize(Verse.CompProperties props)
        {
            base.Initialize(props);
            this.ticksUntilEnabled = this.Props.enableAfterTicks;
            this.hasBeenTriggered = false;
        }

        public override void CompTick()
        {
            base.CompTick();
            if (!this.parent.Spawned)
            {
                return;
            }
            if (this.Enabled && Find.TickManager.TicksGame % 250 == 0)
            {
                this.CompTickRare();
            }
            if (this.ticksUntilEnabled > 0)
            {
                this.ticksUntilEnabled -= 250;
            }
        }
        
        public override void CompTickRare()
        {
            if (this.hasBeenTriggered || !this.parent.Spawned)
                return;

            foreach (IntVec3 cell in GenRadial.RadialCellsAround(this.parent.Position,this.Props.radius,true))
            {
                if (!cell.InBounds(this.parent.Map)) continue;
                foreach (Thing thing in cell.GetThingList(this.parent.Map))
                {
                    if (thing is Pawn pawn)
                    {
                        if (this.Props.onlyHumanlike && !pawn.RaceProps.Humanlike)
                            continue;

                        Trigger(pawn);
                        return;
                    }
                }
            }
        }

        protected void Trigger(Thing initiator)
        {
            if (this.hasBeenTriggered) return;
            this.hasBeenTriggered = true;
            IEnumerable<Building> buildings = this.parent.MapHeld.listerBuildings.allBuildingsNonColonist.Where((Building b) => b.def == InternalDefOf.tfFleshClusterCore);
            Building? core = buildings.First();
            if (core == null) return;
            Messages.Message("TFClusterSensorAlerted".Translate(), new LookTargets(((Building)this.parent)), MessageTypeDefOf.ThreatBig, null, false);
            int coreTier = ((tfBuilding_FleshmassCore)core).FleshCoreTier;
            IntVec3 nextSpawnPos = core.Position;
            IntRange defenseSpawns = new IntRange(1, coreTier);
            PawnFlyer flyer = new PawnFlyer();
            IntVec3 flyerCell = new IntVec3();
            List<PawnKindDef> defensePawns = [PawnKindDefOf.Fingerspike,PawnKindDefOf.Fingerspike,PawnKindDefOf.Fingerspike,InternalDefOf.tfSpiker,InternalDefOf.tfSpiker];
            List<Building> potentialSpawnPoints = this.parent.MapHeld.listerBuildings.AllBuildingsNonColonistOfDef(InternalDefOf.FleshClusterIntestinalBuilding).Concat(this.parent.MapHeld.listerBuildings.AllBuildingsNonColonistOfDef(InternalDefOf.tfFleshClusterCore)).ToList();
            foreach (PawnKindDef p in defensePawns.Take(defenseSpawns.RandomInRange))
            {
                CellRect cellRect = GenAdj.OccupiedRect(nextSpawnPos, Rot4.North, core.def.Size).ContractedBy(2);
                flyerCell = cellRect.RandomCell;
                PawnGenerationRequest pgr = new(p, Faction.OfEntities);
                Pawn requestedPawn = PawnGenerator.GeneratePawn(pgr);
                IntVec3 iv3;
                CellFinder.TryFindRandomCellNear(flyerCell, this.parent.MapHeld, (core.def.size.x / 2) + (core.def == InternalDefOf.tfFleshClusterCore ? 5 : core.def.size.x / 2),
                    ((IntVec3 cell) => !cell.Fogged(this.parent.MapHeld) && cell.Walkable(this.parent.MapHeld) && !cell.Impassable(this.parent.MapHeld)),
                    out iv3, -1);
                flyer = PawnFlyer.MakeFlyer(InternalDefOf.tfFleshbeastEmergenceFlyer, requestedPawn, iv3, null, null, false, new UnityEngine.Vector3?(flyerCell.ToVector3() + new UnityEngine.Vector3(0f, 0f, -1f)), null, default(LocalTargetInfo));
                GenSpawn.Spawn(flyer, flyerCell, this.parent.MapHeld, WipeMode.Vanish);
                LordMaker.MakeNewLord(Faction.OfEntities, new LordJob_FleshbeastAssault(), this.parent.MapHeld, new List<Pawn> { requestedPawn });
                SoundDefOf.Pawn_Fleshbeast_EmergeFromPitGate.PlayOneShot(core);
            }
        }

        public override string CompInspectStringExtra()
        {
            if (!this.Enabled)
            {
                return "SendSignalOnCountdownCompTime".Translate(this.ticksUntilEnabled.ToStringTicksToPeriod(true, false, true, false, false)).Resolve();
            }
            else
            {
                return "TFClusterSensorRadiusLabel".Translate().CapitalizeFirst() + ": " + this.Props.radius.ToString("F0");
            }
        }

        public override void PostExposeData()
        {
            Scribe_Values.Look<int>(ref this.ticksUntilEnabled, "ticksUntilEnabled", 0, false);
            Scribe_Values.Look<bool>(ref this.hasBeenTriggered, "hasBeenTriggered", false, false);
        }

    }
}
