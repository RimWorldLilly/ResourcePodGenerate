using System;
using Verse;

namespace Lilly.ResourcePodGenerate
{
    public sealed class ResourcePodGenerateSettings : ModSettings
    {
        internal float marketValueMin = 10000f;
        internal float marketValueMax = 1000000f;
        internal int stackCountMin = 100;
        internal int stackCountMax = 10000;
        internal int maxStacksPerPod = 100;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref marketValueMin, "resourcePodGenerateMin", 10000f);
            Scribe_Values.Look(ref marketValueMax, "resourcePodGenerateMax", 1000000f);
            Scribe_Values.Look(ref stackCountMin, "resourcePodGenerateStackMin", 100);
            Scribe_Values.Look(ref stackCountMax, "resourcePodGenerateStackMax", 10000);
            // Keep the old key so existing Mod Settings values are retained.
            Scribe_Values.Look(ref maxStacksPerPod, "resourcePodGeneratePodMax", 100);
            Normalize();
        }

        internal void Normalize()
        {
            if (float.IsNaN(marketValueMin) || float.IsInfinity(marketValueMin))
                marketValueMin = 10000f;
            if (float.IsNaN(marketValueMax) || float.IsInfinity(marketValueMax))
                marketValueMax = 1000000f;

            marketValueMin = Math.Max(1f, Math.Min(100000000f, marketValueMin));
            marketValueMax = Math.Max(marketValueMin, Math.Min(100000000f, marketValueMax));

            stackCountMin = Math.Max(1, Math.Min(1000000, stackCountMin));
            stackCountMax = Math.Max(stackCountMin, Math.Min(1000000, stackCountMax));
            maxStacksPerPod = Math.Max(1, Math.Min(10000, maxStacksPerPod));
        }

        internal void ResetDefaults()
        {
            marketValueMin = 10000f;
            marketValueMax = 1000000f;
            stackCountMin = 100;
            stackCountMax = 10000;
            maxStacksPerPod = 100;
        }
    }
}
