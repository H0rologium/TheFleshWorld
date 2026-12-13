using RimWorld;
using System.Text;
using Verse;
using Verse.AI.Group;
using Verse.Noise;
using Verse.Sound;

namespace TheFlesh.FleshCluster
{
    public class tfBuilding_FleshmassCore : Building
    {
        #region fields
        
        /// <summary>
        /// Cortier of 0 is only when the building spawns in. assuming normal logic, the building will automatically skip to at least tier 1
        /// after a short delay. 
        /// </summary>
        private int coreTier = 0;
        private int propagationSpawnsThisTier = 0;
        private Lord defendCoreLord;
        [Unsaved(false)]
        private List<Pawn> cachedLordPawns;
        private const int SKIPS_MAX = 3;
        private const int MAX_TIER = 5;
        private const float AUTO_MAX_WEALTH_FLOOR = 1000000f;
        private const int PROP_BUILDING_SPAWNRADIUS_MULT = 8;
        private const int PROP_CORE_PAWN_SPAWN_RADIUS_CELLS = 5;
        private readonly IntRange propBuildingSpawnCount = new IntRange(1, 3);

        public int FleshCoreTier {  get { return coreTier; } }
        public int FleshCoreMAXTier { get { return MAX_TIER; } }
        //public int CurrentTierPropagationSpawns { get { return propagationSpawnsThisTier;}  }
        
        public Lord DefendCoreLord
        {
            get
            {
                if (this.defendCoreLord == null)
                {
                    this.defendCoreLord = LordMaker.MakeNewLord(base.Faction, new LordJob_DefendFleshClusterCore(this), base.Map, null);
                }
                return this.defendCoreLord;
            }
        }

        private static class FleshCoreSpawnGroups
        {
            public static readonly List<ThingDef[]> tieredSpawnBuildings = [Array.Empty<ThingDef>(),
            [ThingDefOf.FleshmassSpitter, InternalDefOf.FleshClusterSensorNode],
            [ThingDefOf.FleshmassSpitter, InternalDefOf.FleshClusterSensorNode, InternalDefOf.FleshClusterSensorNode,InternalDefOf.FleshClusterShriekingPillar,InternalDefOf.FleshClusterShriekingPillar,InternalDefOf.FleshClusterGestator,InternalDefOf.FleshClusterGestator]];
            public static readonly List<PawnKindDef[]> tieredSpawnPawns = [Array.Empty<PawnKindDef>(),
            [PawnKindDefOf.Toughspike, PawnKindDefOf.Toughspike, PawnKindDefOf.Toughspike, PawnKindDefOf.Fingerspike, PawnKindDefOf.Fingerspike, InternalDefOf.tfSpiker],
            [InternalDefOf.tfBloater,InternalDefOf.tfBloater,InternalDefOf.tfBloater,InternalDefOf.tfBloater]];

            public static readonly List<ThingDef[]> randomPropBuildingSpawnsPerTier = [Array.Empty<ThingDef>(),
            [InternalDefOf.FleshClusterShriekingPillar,ThingDefOf.Fleshbulb,InternalDefOf.FleshClusterSensorNode],
            []];
            public static readonly List<PawnKindDef[]> randomPropPawnSpawnsPerTier = [Array.Empty<PawnKindDef>(),
            [PawnKindDefOf.Fingerspike],
            [InternalDefOf.tfSpiker,InternalDefOf.tfSpiker,InternalDefOf.tfNewborn,InternalDefOf.tfNewborn,PawnKindDefOf.Toughspike,PawnKindDefOf.Toughspike]];

        }


        /// <summary>
        /// As the core propagates and tiers up, it can afflict increasingly worse afflictions upon the colony.
        /// Do not call when tier is 0.
        /// </summary>
        private static class Propagation_Affliction
        {
            private delegate void Afflict_Callbacks(Map map, int tier);

            public static void TryAffliction(int tier, Map map)
            {
                //Afflictions by increasing roughness
                IntRange roughness = tier == 1 ? IntRange.Zero : new IntRange(0, tier - 1);
                Afflict_Callbacks afflictions = Afflict_Animal;
                afflictions += Afflict_Weather;
                afflictions += Afflict_WildMenInfected;
                //As tiers go up the minimum 'worst' affliction should be raised
                Delegate[] randAffliction = afflictions.GetInvocationList();
                randAffliction[Math.Clamp(roughness.RandomInRange,tier-1, randAffliction.Length)].DynamicInvoke([map,tier]);
            }

            private static void Afflict_Animal(Map map, int tier)
            {
                float cpMult = tier * 150f;
                Pawn animal = map.mapPawns.AllPawnsSpawned.Where((Pawn p) => p.IsAnimal 
                    && TheFleshTools.isInfectible(p)
                    && p.kindDef.combatPower <= cpMult
                    && IncidentWorker_AnimalInsanityMass.AnimalUsable(p)
                ).RandomElement();
                if (animal == null) return;
                Messages.Message("TFClusterAnimalInfectMessage".Translate(), MessageTypeDefOf.NegativeHealthEvent, true);
                Hediff infection = TheFleshTools.TryInfectPawn(animal);
                infection.Severity = 0.94f;
            }

            private static void Afflict_Weather(Map map, int tier)
            {

            }

            private static void Afflict_WildMenInfected(Map map, int tier)
            {

            }
        }

        #endregion

        #region utils
        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look<int>(ref this.coreTier, "clusterTier", 0, false);
            Scribe_Values.Look<int>(ref this.propagationSpawnsThisTier, "propSpawnsThisTier", 0, false);
            Scribe_References.Look<Lord>(ref this.defendCoreLord, "defendCoreLord", false);
        }

        public bool AttemptPropagation()
        {
            IntRange randAffliction = new IntRange(0, 10);
            if (randAffliction.RandomInRange == this.coreTier)
            {
                Propagation_Affliction.TryAffliction(this.coreTier, base.Map);
            }
            //Extra goodies for tiers
            switch (this.coreTier)
            {
                case 3:
                case 4:
                case MAX_TIER:
                    Propagate_SpawnProtectiveWalls(this);
                    break;
                case 0:
                    Propagate_SpawnProtectiveWalls(this);
                    Propagate_DeterminePowerFromWealth();
                    return true;
                default:
                    return true;
            }
            ThingDef[] propBuildings = FleshCoreSpawnGroups.randomPropBuildingSpawnsPerTier[this.coreTier];
            PawnKindDef[] propPawns = FleshCoreSpawnGroups.randomPropPawnSpawnsPerTier[this.coreTier];
            Propagate_TrySpawnBuildingsFor(propBuildings.Take(propBuildingSpawnCount.RandomInRange).ToArray());
            Propagate_TrySpawnPawnsFor(propPawns.Take(this.coreTier).ToArray());
            this.propagationSpawnsThisTier++;
            Propagate_CheckTierReadiness();
            return true;
        }

        public override void PreSwapMap()
        {
            base.PreSwapMap();
            this.cachedLordPawns = new List<Pawn>();
            if (this.defendCoreLord != null)
            {
                this.cachedLordPawns.AddRange(this.defendCoreLord.ownedPawns);
            }
        }

        public override void PostSwapMap()
        {
            base.PostSwapMap();
            Lord lord = this.defendCoreLord;
            if (lord != null)
            {
                lord.RemovePawns(this.cachedLordPawns);
            }
            this.cachedLordPawns.RemoveAll((Pawn p) => !p.Spawned);
            this.defendCoreLord = null;
            this.DefendCoreLord.AddPawns(this.cachedLordPawns, true);
            this.cachedLordPawns = null;
        }

        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);
            if (!respawningAfterLoad && !base.BeingTransportedOnGravship)
            {
                if (base.Faction != Faction.OfEntities)
                {
                    this.SetFaction(Faction.OfEntities, null);
                }
            }
        }

        #endregion
        public override string GetInspectString()
        {

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("TFCoreTierLBL".Translate(this.FleshCoreTier));
            sb.Append(base.GetInspectString());
            return sb.ToString();
        }

        #region Propagation and Spawning Logic
        /// <summary>
        /// Call this to check if the core is ready to tier up.
        /// </summary>
        private void Propagate_CheckTierReadiness()
        {

        }
        private void Propagate_TriggerNextTier(bool isSilent = false)
        {
            if (this.coreTier < this.FleshCoreMAXTier)
            {
                if (!isSilent) Propagate_SendOverheadMessage("TFCoreTierUp".Translate());
                coreTier++;
                Propagate_TrySpawnTieredThingsFor(this.FleshCoreTier);
            }
            else
            {
                Log.Error("[TheFlesh]: Attempted to increase tiers, but we are already at the max tier!!");
            }
        }

        private void Propagate_SendOverheadMessage(string msg)
        {
            var looktarget = new LookTargets(this);
            Messages.Message(msg,looktarget,MessageTypeDefOf.NegativeEvent,false);
        }

        /// <summary>
        /// Checks to see if a given cell passes the requirements to propagate a fleshy building to.
        /// </summary>
        /// <param name="cell">The cell to check</param>
        /// <returns>True if a non-player-owned cell that is within map bounds and has a Light terrain affordance.</returns>
        private bool Propagate_IsValidCellToPropagateTo(IntVec3 cell)
        {
            bool flag = true;
            Building possibleEdifice = cell.GetEdifice(this.Map);
            flag = !cell.Impassable(this.Map);
            if (!cell.InBounds(this.Map)) flag = false;
            if (possibleEdifice != null && (possibleEdifice.Faction == Faction.OfPlayer || possibleEdifice.Faction == base.Faction)) flag = false;
            if (!cell.GetTerrain(this.Map).affordances.Contains(TerrainAffordanceDefOf.Light)) flag = false;
            return flag;
        }

        private void Propagate_TrySpawnTieredThingsFor(int tier)
        {
            ThingDef[] buildingsToSpawn = FleshCoreSpawnGroups.tieredSpawnBuildings.ElementAt(coreTier);
            PawnKindDef[] pawnsToSpawn = FleshCoreSpawnGroups.tieredSpawnPawns.ElementAt(coreTier);
            Propagate_TrySpawnBuildingsFor(buildingsToSpawn);
            Propagate_TrySpawnPawnsFor(pawnsToSpawn);
        }

        private void Propagate_TrySpawnBuildingsFor(ThingDef[] buildings)
        {
            int iter = 0;
            int ADDITIONAL_SPAWN_OFFSET = 2;
            while (buildings.Length > iter)
            {
                Thing nxt = ThingMaker.MakeThing(buildings[iter]);
                iter++;
                nxt.SetFaction(Faction.OfEntities);
                IntVec3 coreCell = this.Position;
                IntVec3 nearestViable;
                if (CellFinder.TryFindRandomCellNear(coreCell,this.Map,((PROP_BUILDING_SPAWNRADIUS_MULT*this.FleshCoreTier)+ADDITIONAL_SPAWN_OFFSET), ((IntVec3 c) => Propagate_IsValidCellToPropagateTo(c)),out nearestViable))
                {
                    GenSpawn.Spawn(nxt,nearestViable,this.Map,WipeMode.VanishOrMoveAside);
                }
                Task.Delay(Rand.Range(50,100));//Delay sound AND next building spawn, both for performance and to look a little better 
                Propagate_CreateEffectsForBuildingSpawn(nearestViable);
            }
        }

        private void Propagate_TrySpawnPawnsFor(PawnKindDef[] pawns)
        {
            List<PawnFlyer> flyers = new List<PawnFlyer>();
            List<IntVec3> flyerCells = new List<IntVec3>();
            CellRect cellRect = GenAdj.OccupiedRect(base.Position, Rot4.North, InternalDefOf.tfFleshClusterCore.size).ContractedBy(2);
            int iter = 0;
            while (pawns.Length > iter)
            {
                IntVec3 randomCell = cellRect.RandomCell;
                PawnGenerationRequest pgr = new(pawns[iter], base.Faction); 
                Pawn requestedPawn = PawnGenerator.GeneratePawn(pgr);
                GenSpawn.Spawn(requestedPawn,base.Position,base.Map,WipeMode.Vanish);
                this.defendCoreLord.AddPawn(requestedPawn);
                IntVec3 iv3;
                CellFinder.TryFindRandomCellNear(base.Position, base.Map, InternalDefOf.tfFleshClusterCore.size.x / 2 + PROP_CORE_PAWN_SPAWN_RADIUS_CELLS,
                    ((IntVec3 cell) => !cell.Fogged(base.Map) && cell.Walkable(base.Map) && !cell.Impassable(base.Map)),
                    out iv3, -1);
                requestedPawn.rotationTracker.FaceCell(iv3);
                flyers.Add(PawnFlyer.MakeFlyer(ThingDefOf.PawnFlyer_Stun, requestedPawn, iv3, null,null,false,new UnityEngine.Vector3?(randomCell.ToVector3()+new UnityEngine.Vector3(0f,0f,-1f)),null,default(LocalTargetInfo)));
                flyerCells.Add(randomCell);
                iter++;
            }
        }

        /// <summary>
        /// Creates a flesh splatter and noise at a spawn position.
        /// </summary>
        /// <param name="pos">Source cell to spawn effects from</param>
        private void Propagate_CreateEffectsForBuildingSpawn(IntVec3 pos, int count = 10)
        {
            FilthMaker.TryMakeFilth(pos,base.Map,ThingDefOf.Filth_TwistedFlesh,count,FilthSourceFlags.Unnatural,true);
            SoundDefOf.FleshmassBirth.PlayOneShot(new TargetInfo(pos,base.Map));
        }

        private void Propagate_SpawnProtectiveWalls(Building defendSRC)
        {
            IEnumerable<IntVec3> cells = GenAdj.CellsAdjacent8Way(defendSRC);
            for (int celli = 0; celli < cells.Count(); celli++)
            {
                IntVec3 nxtCell = cells.ElementAt(celli);
                if (!Propagate_IsValidCellToPropagateTo(nxtCell)) continue;
                ThingDef fleshMass = ThingDefOf.Fleshmass;
                GenSpawn.Spawn(fleshMass,nxtCell,defendSRC.Map,WipeMode.VanishOrMoveAside);
            }
            Propagate_CreateEffectsForBuildingSpawn(defendSRC.Position,40);
        }

        /// <summary>
        /// Runs only on the first time that the core propagates. This method checks to see if the core can skip waiting on certain tiers (multiplies speed) based on wealth.
        /// </summary>
        private void Propagate_DeterminePowerFromWealth()
        {
            //Every wealth interval should increase our threat factor
            float playerWealth = this.Map.wealthWatcher.WealthTotal;
            int skips = (playerWealth >= AUTO_MAX_WEALTH_FLOOR) ? this.FleshCoreMAXTier : Math.Clamp((int)Math.Floor(playerWealth / 70000f),1,SKIPS_MAX);
            while (skips > 0)
            {
                skips--;
                Task.Delay(400);
                Propagate_TriggerNextTier(true);
            }
        }


        #endregion
    }
}
