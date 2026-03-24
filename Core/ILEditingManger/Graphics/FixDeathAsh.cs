using CalamityMiscFix.Content.Configs;
using CalamityMod.Particles;
using System;
using System.Reflection;
using Terraria;
using Terraria.ModLoader;

namespace CalamityMiscFix.Core.ILEditingManger.Graphics
{
    public class FixDeathAsh : ModSystem
    {
        public override void Load()
        {
            if (!CMFConfigs.Instance.FixDeathAsh && CalamityMiscFix.FirstFractalFIxInCalamity is null)
                return;
            MethodInfo targetMethod = typeof(DeathAshParticle).GetMethod(nameof(DeathAshParticle.DrawAll));
            MonoModHooks.Add(targetMethod, DrawAll_Hook);
        }
        public static void DrawAll_Hook(Action orig)
        {
            orig();
            Main.spriteBatch.PrepRenderState();
        }
    }
}
