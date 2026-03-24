using System.ComponentModel;
using Terraria.Localization;
using Terraria.ModLoader.Config;

namespace CalamityMiscFix.Content.Configs
{
    public class CMFConfigs : ModConfig
    {
        public static CMFConfigs Instance;
        public override ConfigScope Mode => ConfigScope.ServerSide;
        public override bool AcceptClientChanges(ModConfig pendingConfig, int whoAmI, ref NetworkText message) => true;

        [BackgroundColor(211, 211, 211, 192)]
        [DefaultValue(true)]
        [ReloadRequired]
        public bool FixDashDir { get; set; }

        [BackgroundColor(211, 211, 211, 192)]
        [DefaultValue(true)]
        [ReloadRequired]
        public bool FixAcid { get; set; }

        [BackgroundColor(211, 211, 211, 192)]
        [DefaultValue(true)]
        [ReloadRequired]
        public bool BanOutScreenAbyssProjSpawn { get; set; }

        [BackgroundColor(211, 211, 211, 192)]
        [DefaultValue(true)]
        [ReloadRequired]
        public bool BanMiracleBlight { get; set; }

        [BackgroundColor(211, 211, 211, 192)]
        [DefaultValue(true)]
        [ReloadRequired]
        public bool FixExoSky { get; set; }

        [BackgroundColor(211, 211, 211, 192)]
        [DefaultValue(true)]
        [ReloadRequired]
        public bool FixDeathAsh { get; set; }

        [BackgroundColor(211, 211, 211, 192)]
        [DefaultValue(true)]
        [ReloadRequired]
        public bool FixProj { get; set; }
        [BackgroundColor(211, 211, 211, 192)]
        [DefaultValue(true)]
        [ReloadRequired]
        public bool BanGrandadKockBack { get; set; }
    }
}
