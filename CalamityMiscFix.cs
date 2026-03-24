using Terraria.ModLoader;

namespace CalamityMiscFix
{
	// Please read https://github.com/tModLoader/tModLoader/wiki/Basic-tModLoader-Modding-Guide#mod-skeleton-contents for more information about the various files in a mod.
	public class CalamityMiscFix : Mod
	{
        public static CalamityMiscFix Instance;
        public static Mod FirstFractalFIxInCalamity;
        public override void Load()
        {
            Instance = this;
            FirstFractalFIxInCalamity = null;
            ModLoader.TryGetMod("CalamityMod", out FirstFractalFIxInCalamity);
        }
        public override void Unload()
        {
        }
    }
}
