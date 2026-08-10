using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace PlantsAreFun;

public class JobDriver_TalkToPlants : JobDriver
{
    private const TargetIndex PlantInd = TargetIndex.A;
    private static readonly Dictionary<Texture2D, Texture2D> HalfSizeIconCache = new();

    private Plant TargetPlant => job.GetTarget(PlantInd).Thing as Plant;

    public override bool TryMakePreToilReservations(bool errorOnFailed)
    {
        return true;
    }

    protected override IEnumerable<Toil> MakeNewToils()
    {
        AddEndCondition(() =>
        {
            var plant = TargetPlant;
            if (plant == null || plant.Destroyed || !plant.Spawned || plant.IsForbidden(pawn) ||
                !pawn.CanReach(plant, PathEndMode.Touch, Danger.None))
            {
                return JobCondition.Incompletable;
            }

            return JobCondition.Ongoing;
        });

        yield return Toils_Goto.GotoThing(PlantInd, PathEndMode.Touch);

        var talkToPlant = ToilMaker.MakeToil("TalkToPlants");
        talkToPlant.defaultCompleteMode = ToilCompleteMode.Delay;
        talkToPlant.defaultDuration = job.def.joyDuration;
        talkToPlant.socialMode = RandomSocialMode.Off;
        talkToPlant.handlingFacing = true;
        talkToPlant.tickAction = delegate
        {
            if (TargetPlant == null || TargetPlant.Destroyed)
            {
                EndJobWith(JobCondition.Incompletable);
                return;
            }

            pawn.rotationTracker.FaceTarget(TargetPlant);
            pawn.GainComfortFromCellIfPossible(1);
            JoyUtility.JoyTickCheckEnd(pawn, 1);

            if (pawn.skills != null && pawn.skills.GetSkill(SkillDefOf.Plants).Level >= 12 &&
                pawn.IsHashIntervalTick(200))
            {
                DoExtraCare(TargetPlant);
            }


            if (!pawn.IsHashIntervalTick(500))
            {
                return;
            }

            var symbol = TargetPlant?.def?.uiIcon ?? BaseContent.BadTex;
            MoteMaker.MakeSpeechBubble(pawn, GetHalfSizeIcon(symbol));
        };

        yield return talkToPlant;
    }

    private static Texture2D GetHalfSizeIcon(Texture2D source)
    {
        if (source == null)
        {
            return BaseContent.BadTex;
        }

        if (HalfSizeIconCache.TryGetValue(source, out var cached) && cached != null)
        {
            return cached;
        }

        var width = source.width;
        var height = source.height;
        var innerWidth = Mathf.Max(1, Mathf.RoundToInt(width * 0.5f));
        var innerHeight = Mathf.Max(1, Mathf.RoundToInt(height * 0.5f));
        var offsetX = (width - innerWidth) / 2;
        var offsetY = (height - innerHeight) / 2;

        var readable = GetReadableCopy(source);
        var padded = new Texture2D(width, height, TextureFormat.ARGB32, false);
        var clearPixels = new Color32[width * height];
        padded.SetPixels32(clearPixels);

        for (var y = 0; y < innerHeight; y++)
        {
            var v = (y + 0.5f) / innerHeight;
            for (var x = 0; x < innerWidth; x++)
            {
                var u = (x + 0.5f) / innerWidth;
                padded.SetPixel(offsetX + x, offsetY + y, readable.GetPixelBilinear(u, v));
            }
        }

        padded.Apply();
        Object.Destroy(readable);

        HalfSizeIconCache[source] = padded;
        return padded;
    }

    private static Texture2D GetReadableCopy(Texture2D source)
    {
        var renderTexture = RenderTexture.GetTemporary(source.width, source.height, 0);
        var previous = RenderTexture.active;

        Graphics.Blit(source, renderTexture);
        RenderTexture.active = renderTexture;

        var readable = new Texture2D(source.width, source.height, TextureFormat.ARGB32, false);
        readable.ReadPixels(new Rect(0, 0, source.width, source.height), 0, 0);
        readable.Apply();

        RenderTexture.active = previous;
        RenderTexture.ReleaseTemporary(renderTexture);

        return readable;
    }

    private static void DoExtraCare(Plant plant)
    {
        if (plant == null || plant.Destroyed)
        {
            return;
        }

        if (plant.HitPoints < plant.MaxHitPoints)
        {
            plant.HitPoints++;
            return;
        }

        if (plant.sown && plant.Growth < 0.99f)
        {
            plant.Growth += 0.002f;
        }
    }
}