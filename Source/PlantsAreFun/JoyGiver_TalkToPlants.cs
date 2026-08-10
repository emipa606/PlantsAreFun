using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace PlantsAreFun;

public class JoyGiver_TalkToPlants : JoyGiver
{
    private static readonly Dictionary<int, int> LastChosenPlantByPawn = new();
    public override Job TryGiveJob(Pawn pawn)
    {
        if (pawn.Map == null)
        {
            return null;
        }

        var validPlants = GetCandidatePlantsInGrowAreas(pawn).ToList();

        if (validPlants.Count == 0)
        {
            return null;
        }

        var chosenPlant = GetPlantAvoidingLastChoice(pawn, validPlants);
        if (chosenPlant == null)
        {
            return null;
        }

        LastChosenPlantByPawn[pawn.thingIDNumber] = chosenPlant.thingIDNumber;
        return JobMaker.MakeJob(def.jobDef, chosenPlant);
    }

    public static bool IsValidPlantForJoy(Plant plant, Pawn pawn)
    {
        if (plant is not { Spawned: true } || plant.Destroyed)
        {
            return false;
        }

        if (plant.def?.plant == null || plant.def.plant.IsTree)
        {
            return false;
        }

        if (plant.Position.Fogged(plant.Map) || plant.IsForbidden(pawn) || !plant.IsPoliticallyProper(pawn))
        {
            return false;
        }

        if (!pawn.CanReach(plant, PathEndMode.Touch, Danger.None))
        {
            return false;
        }

        var edifice = plant.Position.GetEdifice(plant.Map);
        if (edifice is Building_PlantGrower grower)
        {
            if (grower.def.building?.sowTag == "Hydroponic")
            {
                return false;
            }
        }
        else if (edifice != null)
        {
            return false;
        }

        if (!plant.sown)
        {
            return true;
        }

        return SatisfiesPlantLineRules(plant, new Dictionary<IntVec3, bool>(), new HashSet<IntVec3>());
    }


    private static bool SatisfiesPlantLineRules(Plant plant, IDictionary<IntVec3, bool> cache, ISet<IntVec3> visiting)
    {
        var cell = plant.Position;
        if (cache.TryGetValue(cell, out var cached))
        {
            return cached;
        }

        if (!visiting.Add(cell))
        {
            return true;
        }

        var map = plant.Map;
        var def = plant.def;
        var surroundingPlants = new List<Plant>();
        var cardinalNeighbors = new List<Plant>();

        for (var i = 0; i < GenAdj.AdjacentCells.Length; i++)
        {
            var adjacent = cell + GenAdj.AdjacentCells[i];
            if (!adjacent.InBounds(map))
            {
                continue;
            }

            var neighbor = adjacent.GetPlant(map);
            if (neighbor == null || neighbor.Destroyed)
            {
                continue;
            }

            surroundingPlants.Add(neighbor);

            if (i < GenAdj.CardinalDirections.Length)
            {
                cardinalNeighbors.Add(neighbor);
            }
        }

        if (surroundingPlants.Count == 0)
        {
            visiting.Remove(cell);
            cache[cell] = true;
            return true;
        }

        if (surroundingPlants.Any(neighbor => neighbor.def != def) ||
            surroundingPlants.Count != cardinalNeighbors.Count || cardinalNeighbors.Count > 2)
        {
            visiting.Remove(cell);
            cache[cell] = false;
            return false;
        }

        var valid = cardinalNeighbors.All(neighbor => SatisfiesPlantLineRules(neighbor, cache, visiting));
        visiting.Remove(cell);
        cache[cell] = valid;
        return valid;
    }

    private static Plant GetPlantAvoidingLastChoice(Pawn pawn, IList<Plant> plants)
    {
        if (plants.Count == 0)
        {
            return null;
        }

        if (!LastChosenPlantByPawn.TryGetValue(pawn.thingIDNumber, out var lastPlantId))
        {
            return GetClosestPlantByPath(pawn, plants);
        }

        var alternatives = plants.Where(plant => plant != null && plant.thingIDNumber != lastPlantId).ToList();
        if (alternatives.Count > 0)
        {
            var alternative = GetClosestPlantByPath(pawn, alternatives);
            if (alternative != null)
            {
                return alternative;
            }
        }

        return GetClosestPlantByPath(pawn, plants);
    }

    private static Plant GetClosestPlantByPath(Pawn pawn, IList<Plant> plants)
    {
        Plant closest = null;
        var bestPathCost = float.MaxValue;

        foreach (var plant in plants)
        {
            if (plant == null || plant.Destroyed || plant.Map != pawn.Map)
            {
                continue;
            }

            using var path = pawn.Map.pathFinder.FindPathNow(pawn.Position, plant, pawn, peMode: PathEndMode.Touch);
            if (!path.Found)
            {
                continue;
            }

            if (path.TotalCost >= bestPathCost)
            {
                continue;
            }

            bestPathCost = path.TotalCost;
            closest = plant;
        }

        return closest;
    }

    private static IEnumerable<Plant> GetCandidatePlantsInGrowAreas(Pawn pawn)
    {
        var map = pawn.Map;
        var candidates = new HashSet<Plant>();

        foreach (var zone in map.zoneManager.AllZones.OfType<Zone_Growing>())
        {
            var zonePlants = new List<Plant>();
            var skipZone = false;

            foreach (var cell in zone.Cells)
            {
                var plant = cell.GetPlant(map);
                if (plant == null)
                {
                    continue;
                }

                if (!IsValidPlantForJoy(plant, pawn))
                {
                    skipZone = true;
                    break;
                }

                zonePlants.Add(plant);
            }

            if (skipZone)
            {
                continue;
            }

            foreach (var plant in zonePlants)
            {
                candidates.Add(plant);
            }
        }

        foreach (var building in map.listerBuildings.allBuildingsColonist)
        {
            if (building is not Building_PlantGrower grower || grower.def == ThingDefOf.HydroponicsBasin)
            {
                continue;
            }

            var growerPlants = new List<Plant>();
            var skipGrower = false;

            foreach (var plant in grower.PlantsOnMe)
            {
                if (!IsValidPlantForJoy(plant, pawn))
                {
                    skipGrower = true;
                    break;
                }

                growerPlants.Add(plant);
            }

            if (skipGrower)
            {
                continue;
            }

            foreach (var plant in growerPlants)
            {
                candidates.Add(plant);
            }
        }

        return candidates;
    }
}