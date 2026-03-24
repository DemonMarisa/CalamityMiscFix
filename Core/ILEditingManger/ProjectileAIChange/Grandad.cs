using CalamityMiscFix.Content.Configs;
using CalamityMod;
using CalamityMod.Dusts;
using CalamityMod.NPCs.PrimordialWyrm;
using CalamityMod.Particles;
using CalamityMod.Projectiles.Melee;
using Microsoft.Xna.Framework;
using System.Reflection;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;

namespace CalamityMiscFix.Core.ILEditingManger.ProjectileAIChange
{
    public class Grandad : ModSystem
    {
        public override void Load()
        {
            if (!CMFConfigs.Instance.BanGrandadKockBack)
                return;
            MethodInfo originalMethod = typeof(GrandDadHoldout).GetMethod(nameof(GrandDadHoldout.OnHitNPC));
            MonoModHooks.Add(originalMethod, BanGrandadKockBackBoss);
        }
        public static void BanGrandadKockBackBoss(GrandDadHoldout orig, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if ((target.life <= 0 && target.realLife == -1) && orig.Projectile.numHits > 0)
                orig.Projectile.numHits -= 1;
            if (damageDone <= 2)
                orig.armoredHits++;

            if (Main.zenithWorld && orig.Projectile.numHits == 0 && target.type != ModContent.NPCType<PrimordialWyrmHead>() && Main.rand.NextBool(5))
            {
                SoundStyle fire3 = new("CalamityMod/Sounds/Item/GFBScreams/Scream", 8);
                SoundEngine.PlaySound(fire3 with { Volume = 0.8f }, orig.Projectile.Center);
            }
            if (orig.Projectile.numHits == 0)
            {
                orig.Owner.SetScreenshake(6.5f);
                SoundStyle fire = new("CalamityMod/Sounds/NPCHit/ThanatosHitOpen1");
                SoundEngine.PlaySound(fire with { Volume = 0.75f, Pitch = -0.1f }, orig.Projectile.Center);
                SoundStyle fire2 = new("CalamityMod/Sounds/Item/FinalDawnSlash");
                SoundEngine.PlaySound(fire2 with { Volume = 0.65f, Pitch = Main.rand.NextFloat(-0.2f, -0.3f) }, orig.Projectile.Center);
            }

            int heal = (int)(MathHelper.Clamp(20 - orig.Projectile.numHits * 12, 1, 20));
            if (orig.Projectile.numHits < 10)
            {
                orig.Owner.DoLifestealDirect(target, heal, 0.5f);
            }

            if (orig.Projectile.numHits < 3)
            {
                Particle spark = new VoidSparkParticle(target.Center, (orig.Owner.Center - orig.Owner.Calamity().mouseWorld).SafeNormalize(Vector2.UnitY) * (-45 + orig.Projectile.numHits * 5), false, (int)(16 - orig.Projectile.numHits * 3), 0.6f - orig.Projectile.numHits * 0.15f, Color.DodgerBlue, 0.45f);
                GeneralParticleHandler.SpawnParticle(spark);
            }

            for (int i = 0; i < MathHelper.Clamp(10 - orig.Projectile.numHits * 2, 2, 10); i++)
            {
                Particle spark2 = new SparkParticle(target.Center, ((orig.Owner.Center - orig.Owner.Calamity().mouseWorld).SafeNormalize(Vector2.UnitY) * -35).RotatedByRandom(0.7) * Main.rand.NextFloat(0.2f, 1f), false, 55, Main.rand.NextFloat(0.4f, 1.5f), Main.rand.NextBool(4) ? Color.DodgerBlue : Color.Blue);
                GeneralParticleHandler.SpawnParticle(spark2);
                Dust dust = Dust.NewDustPerfect(target.Center, ModContent.DustType<VoidDust>(), ((orig.Owner.Center - orig.Owner.Calamity().mouseWorld).SafeNormalize(Vector2.UnitY) * -35).RotatedByRandom(0.7) * Main.rand.NextFloat(0.2f, 1f), 0, default, Main.rand.NextFloat(1.55f, 2.2f));
                dust.noGravity = true;
                dust.color = Main.rand.NextBool() ? Color.DodgerBlue : Color.Blue;
            }
        }
    }
}
