using CalamityMiscFix.Content.Configs;
using CalamityMod;
using CalamityMod.Projectiles.Environment;
using CalamityMod.Tiles.Abyss;
using LAP.Core.Utilities;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace CalamityMiscFix.Core.ILEditingManger.AbyssTiles
{
    public class SteamGeyser1Change : ModSystem
    {
        public override void Load()
        {
            if (!CMFConfigs.Instance.BanOutScreenAbyssProjSpawn)
                return;
            MethodInfo originalMethod = typeof(SteamGeyser1).GetMethod(nameof(SteamGeyser1.NearbyEffects));
            MonoModHooks.Add(originalMethod, NearbyEffects_Hook);
        }
        public static void NearbyEffects_Hook(SteamGeyser1 self, int i, int j, bool closer)
        {
            Tile t = CalamityUtils.ParanoidTileRetrieval(i, j);
            Vector2 spawnPosition = new(i * 16f + 24f, j * 16f - 4f);

            if (!LAPUtilities.OutOffScreen(spawnPosition, 0f) && !Main.gamePaused && t.TileFrameX % 36 == 0 && t.TileFrameY % 36 == 0 && Collision.CanHitLine(spawnPosition, 1, 1, spawnPosition - Vector2.UnitY * 100f, 1, 1))
            {
                float positionInterpolant = (i + j) * 0.041f % 1f;
                Vector2 smokeVelocity = -Vector2.UnitY.RotatedByRandom(0.11f) * MathHelper.Lerp(4.8f, 8.1f, positionInterpolant);
                smokeVelocity.X += (float)Math.Cos(MathHelper.TwoPi * positionInterpolant) * 1.1f;
                smokeVelocity.Y -= Main.rand.Next(3, 6);
                if (self.steamTimer >= 180 && Main.rand.NextBool(3))
                    Projectile.NewProjectile(new EntitySource_WorldEvent(), spawnPosition, smokeVelocity, ModContent.ProjectileType<HotSteam>(), Main.expertMode ? 15 : 23, 0f);
            }
        }
    }
}
