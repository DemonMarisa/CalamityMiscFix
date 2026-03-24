using CalamityMod;
using CalamityMod.Projectiles.Summon;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace CalamityMiscFix.Core.GlobalInstance.Projectiles
{
    public class CMFGlobalProj : GlobalProjectile
    {
        public override bool InstancePerEntity => true;
        public override void OnSpawn(Projectile projectile, IEntitySource source)
        {
            if (projectile.type == ModContent.ProjectileType<AngelicAllianceArchangel>())
            {
                int damage = 0;
                foreach (Projectile proj in Main.ActiveProjectiles)
                {
                    if (proj.type == ModContent.ProjectileType<AngelicAllianceArchangel>())
                        continue;
                    if (proj.minionSlots <= 0f || !proj.CountsAsClass<SummonDamageClass>())
                        continue;
                    if (!proj.minion)
                        continue;
                    if (damage < proj.damage)
                        damage = proj.damage;
                }
                projectile.originalDamage = damage / 10;
            }
        }
    }
}
