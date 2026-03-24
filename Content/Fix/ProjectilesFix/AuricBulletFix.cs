using CalamityMiscFix.Content.Configs;
using CalamityMod;
using CalamityMod.Particles;
using CalamityMod.Projectiles;
using CalamityMod.Projectiles.Ranged;
using LAP.Core.Utilities;
using Microsoft.Xna.Framework;
using System.Reflection;
using Terraria;
using Terraria.ModLoader;

namespace CalamityMiscFix.Content.Fix.ProjectilesFix
{
    public class AuricBulletFix : ModSystem
    {
        public override void Load()
        {
            if (!CMFConfigs.Instance.FixProj)
                return;
            MethodInfo sd = typeof(AuricBullet).GetMethod(nameof(AuricBullet.SetDefaults));
            MonoModHooks.Add(sd, AuricBullet_SetDefaults);
            MethodInfo ai = typeof(AuricBullet).GetMethod(nameof(AuricBullet.AI));
            MonoModHooks.Add(ai, AuricBullet_AI);
        }
        public static void AuricBullet_SetDefaults(AuricBullet self)
        {
            self.Projectile.width = 5;
            self.Projectile.height = 5;
            self.Projectile.friendly = true;
            self.Projectile.DamageType = DamageClass.Ranged;
            self.Projectile.penetrate = 1;
            self.Projectile.timeLeft = 150;
            self.Projectile.extraUpdates = 15;
            self.Projectile.tileCollide = false;
            self.Projectile.ArmorPenetration = 50;
            self.Projectile.alpha = 255;
        }
        public static void AuricBullet_AI(AuricBullet self)
        {
            if (self.Projectile.LAP().FirstFrame)
            {
                self.Heat = 10;
            }
            Player Owner = Main.player[self.Projectile.owner];

            Vector3 DustLight = new Vector3(0.255f, 0.230f, 0.000f);
            Lighting.AddLight(self.Projectile.Center, DustLight * 2);

            self.Projectile.rotation = self.Projectile.velocity.ToRotation() + MathHelper.ToRadians(90f);
            if (self.Projectile.timeLeft < 595)
                CalamityUtils.HomeInOnNPC(self.Projectile, true, 250f, 7.5f, 10f);
            if (!LAPUtilities.OutOffScreen(self.Projectile.Center, 0.5f) && self.Projectile.timeLeft < 599 && self.Projectile.timeLeft % 2 == 0)
            {
                int positionVariation = self.Projectile.timeLeft < 590 ? 17 : 7;
                LineParticle spark = new LineParticle(self.Projectile.Center + Main.rand.NextVector2Circular(positionVariation, positionVariation), -self.Projectile.velocity * Main.rand.NextFloat(0.3f, 1.1f), false, 4, 1.45f, Main.rand.NextBool(self.Heat) ? self.Projectile.timeLeft < 570 ? Color.Goldenrod : Color.OrangeRed : self.Projectile.timeLeft > 590 ? Color.Red : Color.DarkGoldenrod);
                GeneralParticleHandler.SpawnParticle(spark);
            }
            if (Main.rand.NextBool(7))
            {
                Dust dust = Dust.NewDustPerfect(self.Projectile.Center + Main.rand.NextVector2Circular(10, 10), Main.rand.NextBool() ? 311 : 292, -self.Projectile.velocity.RotatedByRandom(0.4f) * Main.rand.NextFloat(0.1f, 0.6f));
                dust.noGravity = true;
                dust.scale = Main.rand.NextFloat(0.7f, 1.1f);
            }
        }
    }
}
