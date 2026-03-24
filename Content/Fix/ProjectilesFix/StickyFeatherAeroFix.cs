using CalamityMiscFix.Content.Configs;
using CalamityMod.Projectiles.Typeless;
using System.Reflection;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityMiscFix.Content.Fix.ProjectilesFix
{
    public class StickyFeatherAeroFix : ModSystem
    {
        public override void Load()
        {
            if (!CMFConfigs.Instance.FixProj)
                return;
            MethodInfo ai = typeof(StickyFeatherAero).GetMethod(nameof(StickyFeatherAero.SetDefaults));
            MonoModHooks.Add(ai, StickyFeatherAero_SetDefaults);
        }
        public static void StickyFeatherAero_SetDefaults(StickyFeatherAero self)
        {
            self.Projectile.width = 10;
            self.Projectile.height = 10;
            self.Projectile.friendly = true;
            self.Projectile.tileCollide = false;
            self.Projectile.timeLeft = 360;
            self.Projectile.penetrate = 3;
            self.Projectile.alpha = 255;
            self.Projectile.aiStyle = ProjAIStyleID.Nail;
            self.AIType = ProjectileID.NailFriendly;
            self.Projectile.usesLocalNPCImmunity = true;
            self.Projectile.localNPCHitCooldown = 10;
        }
    }
}
