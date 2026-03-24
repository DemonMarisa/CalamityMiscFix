using CalamityMiscFix.Content.Configs;
using CalamityMod;
using CalamityMod.CalPlayer;
using CalamityMod.Projectiles.Enemy;
using CalamityMod.Tiles.Abyss;
using CalamityMod.World;
using LAP.Core.Utilities;
using Microsoft.Xna.Framework;
using System.Reflection;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace CalamityMiscFix.Core.ILEditingManger.AbyssTiles
{
    public class SulphurousSandChange : ModSystem
    {
        public override void Load()
        {
            if (!CMFConfigs.Instance.BanOutScreenAbyssProjSpawn)
                return;
            MethodInfo originalMethod = typeof(SulphurousSand).GetMethod(nameof(SulphurousSand.RandomUpdate));
            MonoModHooks.Add(originalMethod, RandomUpdate_Hook);
        }
        public static void RandomUpdate_Hook(SulphurousSand self, int i, int j)
        {
            int tileLocationY = j - 1;
            if (Main.tile[i, tileLocationY] != null)
            {
                if (!Main.tile[i, tileLocationY].HasTile)
                {
                    Vector2 world = new(i * 16f, j * 16f);

                    if (!LAPUtilities.OutOffScreen(world, 0f) && !CalamityPlayer.areThereAnyDamnBosses && Main.tile[i, tileLocationY].LiquidAmount == 255 && Main.tile[i, tileLocationY - 1].LiquidAmount == 255 &&
                        Main.tile[i, tileLocationY - 2].LiquidAmount == 255 && !Main.tile[i, tileLocationY - 2].HasTile && Main.netMode != NetmodeID.MultiplayerClient)
                    {
                        Projectile.NewProjectile(new EntitySource_WorldEvent(), (float)(i * 16 + 16), (float)(tileLocationY * 16 + 16), 0f, -0.1f, ModContent.ProjectileType<SulphuricAcidBubble>(), 0, 2f, Main.myPlayer);
                    }

                    if (i < 250 || i > Main.maxTilesX - 250)
                    {
                        if (Main.rand.NextBool(400))
                        {
                            if (Main.tile[i, tileLocationY].LiquidAmount == 255)
                            {
                                int ambientObjectDetectRadius = 7;
                                int ambientObjectMax = 6;
                                int ambientObjectAmt = 0;
                                for (int l = i - ambientObjectDetectRadius; l <= i + ambientObjectDetectRadius; l++)
                                {
                                    for (int m = tileLocationY - ambientObjectDetectRadius; m <= tileLocationY + ambientObjectDetectRadius; m++)
                                    {
                                        if (Main.tile[l, m].HasTile && Main.tile[l, m].TileType == 81)
                                            ambientObjectAmt++;
                                    }
                                }
                                if (ambientObjectAmt < ambientObjectMax && Main.tile[i, tileLocationY - 1].LiquidAmount == 255 &&
                                    Main.tile[i, tileLocationY - 2].LiquidAmount == 255 && Main.tile[i, tileLocationY - 3].LiquidAmount == 255 &&
                                    Main.tile[i, tileLocationY - 4].LiquidAmount == 255)
                                {
                                    WorldGen.PlaceTile(i, tileLocationY, 81, true, false, -1, 0);
                                    if (Main.netMode == NetmodeID.Server && Main.tile[i, tileLocationY].HasTile)
                                        NetMessage.SendTileSquare(-1, i, tileLocationY, 1, TileChangeType.None);
                                }
                            }
                            else if (Main.tile[i, tileLocationY].LiquidAmount == 0)
                            {
                                int ambientObjectDetectRadius = 7;
                                int ambientObjectMax = 6;
                                int ambientObjectAmt = 0;
                                for (int l = i - ambientObjectDetectRadius; l <= i + ambientObjectDetectRadius; l++)
                                {
                                    for (int m = tileLocationY - ambientObjectDetectRadius; m <= tileLocationY + ambientObjectDetectRadius; m++)
                                    {
                                        if (Main.tile[l, m].HasTile && Main.tile[l, m].TileType == 324)
                                            ambientObjectAmt++;
                                    }
                                }
                                if (ambientObjectAmt < ambientObjectMax)
                                {
                                    WorldGen.PlaceTile(i, tileLocationY, 324, true, false, -1, Main.rand.Next(2));
                                    if (Main.netMode == NetmodeID.Server && Main.tile[i, tileLocationY].HasTile)
                                        NetMessage.SendTileSquare(-1, i, tileLocationY, 1, TileChangeType.None);
                                }
                            }
                        }
                    }
                }
            }

            int vineLength = WorldGen.genRand.Next((int)Main.rockLayer, (int)(Main.rockLayer + (double)Main.maxTilesY * 0.143));
            int nearbyVineCount = 0;
            for (int x = i - 15; x <= i + 15; x++)
            {
                for (int y = j - 15; y <= j + 15; y++)
                {
                    if (WorldGen.InWorld(x, y))
                    {
                        if (CalamityUtils.ParanoidTileRetrieval(x, y).HasTile &&
                            CalamityUtils.ParanoidTileRetrieval(x, y).TileType == (ushort)ModContent.TileType<SulphurousVines>())
                        {
                            nearbyVineCount++;
                        }
                    }
                }
            }

            if (Main.tile[i, j + 1] != null && nearbyVineCount < 5 && j >= SulphurousSea.VineGrowTopLimit)
            {
                if (!Main.tile[i, j + 1].HasTile && Main.tile[i, j + 1].TileType != (ushort)ModContent.TileType<SulphurousVines>())
                {
                    if (Main.tile[i, j + 1].LiquidAmount == 255 &&
                        Main.tile[i, j + 1].LiquidType != LiquidID.Lava)
                    {
                        bool canGrowVine = false;
                        for (int k = vineLength; k > vineLength - 10; k--)
                        {
                            if (Main.tile[i, k].BottomSlope)
                            {
                                canGrowVine = false;
                                break;
                            }
                            if (Main.tile[i, k].HasTile && !Main.tile[i, k].BottomSlope)
                            {
                                canGrowVine = true;
                                break;
                            }
                        }
                        if (canGrowVine)
                        {
                            int vineX = i;
                            int vineY = j + 1;
                            Main.tile[vineX, vineY].TileType = (ushort)ModContent.TileType<SulphurousVines>();
                            Main.tile[vineX, vineY].Get<TileWallWireStateData>().HasTile = true;
                            WorldGen.SquareTileFrame(vineX, vineY, true);
                            if (Main.netMode == NetmodeID.Server)
                                NetMessage.SendTileSquare(-1, vineX, vineY, 3, TileChangeType.None);
                        }
                        Main.tile[i, j].Get<TileWallWireStateData>().Slope = SlopeType.Solid;
                        Main.tile[i, j].Get<TileWallWireStateData>().IsHalfBlock = false;
                    }
                }
            }
        }
    }
}
