using CalamityMiscFix.Content.Configs;
using CalamityMod.Items.Weapons.Magic;
using CalamityMod.Projectiles.Magic;
using CalamityMod.Projectiles.Ranged;
using LAP.Core.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityMiscFix.Content.Fix.ProjectilesFix
{
    public class ArtAttackFix : ModSystem
    {
        public override void Load()
        {
            if (!CMFConfigs.Instance.FixProj)
                return;
            MethodInfo ai = typeof(ArtAttackStar).GetMethod(nameof(ArtAttackStar.DoShapeHitAreaChecks));
            MonoModHooks.Add(ai, ArtAttackStar_DoShapeHitAreaChecks);
        }
        public static void ArtAttackStar_DoShapeHitAreaChecks(ArtAttackStar self, List<Vector2> cleanOldPositions, int shapeEndPoint)
        {
            float damageFactor = MathHelper.Lerp(1f, ArtAttack.MaxDamageBoostFactor, Utils.GetLerpValue(0f, ArtAttack.MaxDamageBoostTime, self.Time, true));
            int damage = (int)(self.Projectile.damage * damageFactor);
            Vector2 topLeft = new Vector2(float.MaxValue, float.MaxValue);
            Vector2 bottomRight = new Vector2(float.MinValue, float.MinValue);
            // 只遍历到shapeEndPoint，避免计算无效点
            for (int j = 0; j < shapeEndPoint; j++)
            {
                topLeft = Vector2.Min(topLeft, cleanOldPositions[j]);
                bottomRight = Vector2.Max(bottomRight, cleanOldPositions[j]);
            }
            // 创建包围盒
            Vector2 center = (topLeft + bottomRight) * 0.5f;
            Vector2 area = new Vector2(Math.Abs(bottomRight.X - topLeft.X), Math.Abs(bottomRight.Y - topLeft.Y));
            Rectangle shapeRectangle = Utils.CenteredRectangle(center, area);
            foreach (var n in Main.ActiveNPCs)
            {
                if (!n.CanBeChasedBy())
                    continue;
                if (!shapeRectangle.Intersects(n.Hitbox))
                    continue;
                // 射线法判断点是否在多边形内，PnPoly算法
                bool enemyIsInShape = IsPointInPolygon(n.Center, cleanOldPositions, shapeEndPoint);
                if (enemyIsInShape)
                {
                    SoundEngine.PlaySound(SoundID.DD2_LightningBugZap, n.Center);
                    self.CreateDustExplosionEffect(n.Center);
                    if (Main.myPlayer == self.Projectile.owner)
                    {
                        Projectile.NewProjectile(self.Projectile.GetSource_FromThis(), n.Center, Vector2.Zero, ModContent.ProjectileType<ArtAttackStrike>(), damage, 0f, self.Projectile.owner, n.whoAmI);
                    }
                }
            }
        }
        // 从点向右发射射线，计算与多边形边的交点个数。奇数=在内部，偶数=在外部。
        private static bool IsPointInPolygon(Vector2 point, List<Vector2> polygon, int pointCount)
        {
            bool inside = false;
            int j = pointCount - 1; // 是上一条边的顶点索引
            for (int i = 0; i < pointCount; i++)
            {
                // 检查射线是否穿过边 (polygon[i] 到 polygon[j])
                // 点的Y坐标在边的Y坐标范围之间，点的X坐标在交点的左侧
                if ((polygon[i].Y > point.Y) != (polygon[j].Y > point.Y) && 
                    point.X < (polygon[j].X - polygon[i].X) * (point.Y - polygon[i].Y) / (polygon[j].Y - polygon[i].Y) + polygon[i].X)
                {
                    inside = !inside; // 每次穿过，状态取反
                }
                j = i; // 保存当前点作为下一次循环的上一个点
            }
            return inside;
        }
    }
}
