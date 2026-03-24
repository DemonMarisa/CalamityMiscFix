using CalamityMiscFix.Content.Configs;
using CalamityMod.Projectiles.Environment;
using CalamityMod.Tiles.Ores;
using LAP.Core.Utilities;
using Microsoft.Xna.Framework;
using System.Reflection;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityMiscFix.Core.ILEditingManger.AbyssTiles
{
    public class ScoriaOreChange : ModSystem
    {
        public override void Load()
        {
            if (!CMFConfigs.Instance.BanOutScreenAbyssProjSpawn)
                return;
            MethodInfo originalMethod = typeof(ScoriaOre).GetMethod(nameof(ScoriaOre.NearbyEffects));
            MonoModHooks.Add(originalMethod, NearbyEffects_Hook);
        }
        public static void NearbyEffects_Hook(ScoriaOre self, int i, int j, bool closer)
        {
            Vector2 world = new(i * 16f, j * 16f);
            if (LAPUtilities.OutOffScreen(world, 0f))
                return;

            Tile up = Main.tile[i, j - 1];
            Tile up2 = Main.tile[i, j - 2];

            if (Main.rand.NextBool(30) && !up.HasTile && !up2.HasTile)
            {
                Dust dust;
                dust = Main.dust[Dust.NewDust(new Vector2(i * 16f, j * 16f), 16, 16, DustID.Flare, 0f, -10f, 47, new Color(255, 255, 255), 1.0465117f)];
                dust.noGravity = true;
                dust.fadeIn = 1.2209302f;

                dust = Main.dust[Dust.NewDust(new Vector2(i * 16f, j * 16f), 16, 16, DustID.Smoke, 0f, -1.9069767f, 195, new Color(255, 255, 255), 1f)];
                dust.noGravity = false;
                dust.fadeIn = 1.4209302f;
            }

            if (Main.gamePaused)
                return;

            if (Main.rand.NextBool(400))
            {
                int tileLocationY = j + 1;
                if (Main.tile[i, tileLocationY] != null)
                {
                    if (!Main.tile[i, tileLocationY].HasTile)
                    {
                        if (Main.netMode != NetmodeID.MultiplayerClient)
                            Projectile.NewProjectile(new EntitySource_WorldEvent(), (float)(i * 16 + 16), (float)(tileLocationY * 16 + 16), 0f, 0.1f, ModContent.ProjectileType<LavaChunk>(), 25, 2f, Main.myPlayer);
                    }
                }
            }
        }
    }
}
