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
            base.CompTickRare();
            if (this.hasBeenTriggered) return;
            Predicate<Thing> predicate = null;
            if (this.Props.onlyHumanlike)
            {
                predicate = delegate (Thing t)
                {
                    Pawn? pawn = t as Pawn;
                    return pawn != null && pawn.RaceProps.Humanlike;
                };
            }
            Thing thing = null;
            if (thing == null && this.Props.radius > 0f)
            {
                thing = GenClosest.ClosestThingReachable(this.parent.Position, this.parent.Map, ThingRequest.ForGroup(ThingRequestGroup.Pawn), PathEndMode.OnCell, TraverseParms.For(TraverseMode.NoPassClosedDoors, Danger.Deadly, false, false, false, true, false), this.Props.radius, predicate, null, 0, -1, false, RegionType.Set_Passable, false, false);
            }
            if (thing != null)
            {
                this.Trigger(thing);
            }
        }

        protected void Trigger(Thing initiator)
        {
            if (this.hasBeenTriggered) return;
            this.hasBeenTriggered = true;
            Effecter effecter = new Effecter(EffecterDefOf.ActivatorProximityTriggered);
            effecter.Trigger(this.parent, TargetInfo.Invalid, -1);
            effecter.Cleanup();
            Messages.Message("TFClusterSensorAlerted".Translate(),new LookTargets(((Building)this.parent)), MessageTypeDefOf.ThreatBig, null, false);
            //Spawn threat responses
            IEnumerable<Building> buildings = this.parent.MapHeld.listerBuildings.allBuildingsNonColonist.Where((Building b) => b.def == InternalDefOf.tfFleshClusterCore);
            Building? core = buildings.First();
            if (core != null)
            {
                int coreTier = ((tfBuilding_FleshmassCore)core).FleshCoreTier;
                IntRange defenseSpawns = new IntRange(1, coreTier);
                List<PawnFlyer> flyers = new List<PawnFlyer>();
                List<IntVec3> flyerCells = new List<IntVec3>();
                List<PawnKindDef> defensePawns = [PawnKindDefOf.Fingerspike,PawnKindDefOf.Fingerspike,PawnKindDefOf.Fingerspike,InternalDefOf.tfSpiker,InternalDefOf.tfSpiker];
                List<Building> potentialSpawnPoints = this.parent.MapHeld.listerBuildings.AllBuildingsNonColonistOfDef(InternalDefOf.FleshClusterIntestinalBuilding).Concat(this.parent.MapHeld.listerBuildings.AllBuildingsNonColonistOfDef(InternalDefOf.tfFleshClusterCore)).ToList();
                foreach (PawnKindDef p in defensePawns.Take(defenseSpawns.RandomInRange))
                {
                    Building nxtBuilding = potentialSpawnPoints.RandomElement();
                    IntVec3 nextSpawnPos = nxtBuilding.Position;
                    CellRect cellRect = GenAdj.OccupiedRect(nextSpawnPos, Rot4.North, nxtBuilding.def.Size).ContractedBy(2);
                    IntVec3 randomCell = cellRect.RandomCell;
                    PawnGenerationRequest pgr = new(p, Faction.OfEntities);
                    Pawn requestedPawn = PawnGenerator.GeneratePawn(pgr);
                    GenSpawn.Spawn(requestedPawn, nextSpawnPos, this.parent.MapHeld, WipeMode.Vanish);
                    IntVec3 iv3;
                    CellFinder.TryFindRandomCellNear(randomCell, this.parent.MapHeld, (nxtBuilding.def.size.x / 2) + (nxtBuilding.def == InternalDefOf.tfFleshClusterCore ? 5 : nxtBuilding.def.size.x / 2),
                        ((IntVec3 cell) => !cell.Fogged(this.parent.MapHeld) && cell.Walkable(this.parent.MapHeld) && !cell.Impassable(this.parent.MapHeld)),
                        out iv3, -1);
                    requestedPawn.rotationTracker.FaceCell(iv3);
                    flyers.Add(PawnFlyer.MakeFlyer(ThingDefOf.PawnFlyer_Stun, requestedPawn, iv3, null, null, false, new UnityEngine.Vector3?(randomCell.ToVector3() + new UnityEngine.Vector3(0f, 0f, -1f)), null, default(LocalTargetInfo)));
                    flyerCells.Add(randomCell);
                    requestedPawn.lord = LordMaker.MakeNewLord(Faction.OfEntities, new LordJob_FleshbeastAssault(), this.parent.MapHeld, null);
                    SoundDefOf.Pawn_Fleshbeast_EmergeFromPitGate.PlayOneShot(nxtBuilding);
                    Task.Delay(coreTier);
                }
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
                return "detection radius".Translate().CapitalizeFirst() + ": " + this.Props.radius.ToString("F0");
            }
        }

        public override void PostExposeData()
        {
            Scribe_Values.Look<int>(ref this.ticksUntilEnabled, "ticksUntilEnabled", 0, false);
            Scribe_Values.Look<bool>(ref this.hasBeenTriggered, "hasBeenTriggered", false, false);
        }

        private int ticksUntilEnabled;
        private bool hasBeenTriggered;
        private const float MaxDistActivationByOther = 40f;
    }
}
