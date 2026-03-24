using CalamityMiscFix.Content.Configs;
using CalamityMod.Buffs.DamageOverTime;
using System.Reflection;
using Terraria;
using Terraria.ModLoader;

namespace CalamityMiscFix.Core.ILEditingManger.Graphics
{
    public class BanMiracleBlight : ModSystem
    {
        public override void Load()
        {
            if (!CMFConfigs.Instance.BanMiracleBlight)
                return;
            MethodInfo targetMethod = typeof(MiracleBlight).GetMethod(nameof(MiracleBlight.DrawForNPC), BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            MonoModHooks.Add(targetMethod, DrawForNPC_Hook);
        }
        public static void DrawForNPC_Hook(On_Main.orig_DrawNPC orig, Main self, int iNPCIndex, bool behindTiles)
        {
            orig(self, iNPCIndex, behindTiles);
        }
    }
}
