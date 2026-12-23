using UnityEngine;
using Verse;

namespace Lilly.ResourcePodGenerate
{
    public sealed class ResourcePodGenerateMod : Mod
    {
        internal static ResourcePodGenerateSettings CurrentSettings { get; private set; }

        private string marketMinBuffer = "10000";
        private string marketMaxBuffer = "1000000";
        private string stackMinBuffer = "100";
        private string stackMaxBuffer = "10000";
        private string maxStacksBuffer = "100";

        public ResourcePodGenerateMod(ModContentPack content) : base(content)
        {
            CurrentSettings = GetSettings<ResourcePodGenerateSettings>();
            if (CurrentSettings != null)
            {
                marketMinBuffer = CurrentSettings.marketValueMin.ToString();
                marketMaxBuffer = CurrentSettings.marketValueMax.ToString();
                stackMinBuffer = CurrentSettings.stackCountMin.ToString();
                stackMaxBuffer = CurrentSettings.stackCountMax.ToString();
                maxStacksBuffer = CurrentSettings.maxStacksPerPod.ToString();
            }
        }

        public override string SettingsCategory()
        {
            return "Resource Pod Generate";
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            if (CurrentSettings == null)
                return;

            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);

            listing.Label("총 시장 가치 / Total market value");
            listing.Label("최소 / Minimum");
            listing.TextFieldNumeric(ref CurrentSettings.marketValueMin, ref marketMinBuffer);
            listing.Label("최대 / Maximum");
            listing.TextFieldNumeric(ref CurrentSettings.marketValueMax, ref marketMaxBuffer);

            listing.GapLine();
            listing.Label("각 항목의 스택 수량 / Stack count per entry");
            listing.Label("최소 / Minimum");
            listing.TextFieldNumeric(ref CurrentSettings.stackCountMin, ref stackMinBuffer);
            listing.Label("최대 / Maximum");
            listing.TextFieldNumeric(ref CurrentSettings.stackCountMax, ref stackMaxBuffer);

            listing.GapLine();
            listing.Label("포드 안의 항목 최대 개수 / Maximum entries in each pod");
            listing.TextFieldNumeric(ref CurrentSettings.maxStacksPerPod, ref maxStacksBuffer);
            listing.Label("여기서 항목은 포드에 들어가는 별도의 아이템 스택을 뜻합니다. 포드 생성 사건의 개수가 아닙니다.");
            listing.Label("An entry is one separate item stack inside a pod, not the number of pod incidents.");

            CurrentSettings.Normalize();

            listing.GapLine();
            if (listing.ButtonText("기본값 복원 / Reset to defaults"))
            {
                CurrentSettings.ResetDefaults();
                marketMinBuffer = CurrentSettings.marketValueMin.ToString();
                marketMaxBuffer = CurrentSettings.marketValueMax.ToString();
                stackMinBuffer = CurrentSettings.stackCountMin.ToString();
                stackMaxBuffer = CurrentSettings.stackCountMax.ToString();
                maxStacksBuffer = CurrentSettings.maxStacksPerPod.ToString();
            }

            listing.End();
        }
    }
}
