using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace Lilly.ResourcePodGenerate
{
    [StaticConstructorOnStartup]
    internal static class ResourcePodGenerateBootstrap
    {
        static ResourcePodGenerateBootstrap()
        {
            new Harmony("Lilly.ResourcePodGeneratePatch")
                .PatchAll(Assembly.GetExecutingAssembly());
        }
    }

    [HarmonyPatch(
        typeof(ThingSetMaker_ResourcePod),
        "Generate",
        new Type[] { typeof(ThingSetMakerParams), typeof(List<Thing>) })]
    internal static class ResourcePodGeneratePatch
    {
        // Replace vanilla generation directly rather than editing IL constants
        // or writing to a guessed local-variable slot.
        private static bool Prefix(ThingSetMakerParams parms, List<Thing> outThings)
        {
            ResourcePodGenerateSettings settings = ResourcePodGenerateMod.CurrentSettings;
            if (settings == null || outThings == null)
                return true;

            settings.Normalize();
            int initialCount = outThings.Count;
            float remainingValue = Rand.Range(settings.marketValueMin, settings.marketValueMax);
            ThingDef thingDef = ThingSetMaker_ResourcePod.RandomPodContentsDef(false);

            while (thingDef != null &&
                   (outThings.Count == initialCount || remainingValue > thingDef.BaseMarketValue) &&
                   outThings.Count - initialCount < settings.maxStacksPerPod)
            {
                ThingDef stuff = GenStuff.RandomStuffByCommonalityFor(thingDef, TechLevel.Undefined);
                Thing thing = ThingMaker.MakeThing(thingDef, stuff);
                if (thing == null)
                    break;

                float unitMarketValue = thing.GetStatValue(StatDefOf.MarketValue, true, -1);
                if (unitMarketValue <= 0f)
                    break;

                int stackCount = Rand.Range(settings.stackCountMin, settings.stackCountMax);
                if (stackCount > thing.def.stackLimit)
                    stackCount = thing.def.stackLimit;

                if ((float)stackCount * unitMarketValue > remainingValue)
                    stackCount = Mathf.FloorToInt(remainingValue / unitMarketValue);

                if (stackCount <= 0)
                    stackCount = 1;

                thing.stackCount = stackCount;
                outThings.Add(thing);
                remainingValue -= (float)stackCount * unitMarketValue;

                if (outThings.Count - initialCount >= settings.maxStacksPerPod ||
                    remainingValue <= unitMarketValue)
                    break;

                // Choose a fresh candidate for every entry so a pod can contain
                // different eligible resources, as intended by this mod.
                thingDef = ThingSetMaker_ResourcePod.RandomPodContentsDef(false);
            }

            return false;
        }
    }
}
