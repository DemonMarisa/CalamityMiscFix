using CalamityMiscFix.Content.Configs;
using LAP.Core.Utilities;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;

namespace CalamityMiscFix.Core.ILEditingManger.Draw
{
    public class PlayerTrailManager : ModSystem
    {
        /*
        public static bool CanDrawAfterImage = false;
        public override void Load()
        {
            if (!CMFConfigs.Instance.FixCustomTrail)
                return;
            On_Main.DrawPlayers_AfterProjectiles += DrawPlayers_AfterProjectiles;
        }
        public override void Unload()
        {
            if (!CMFConfigs.Instance.FixCustomTrail)
                return;
            On_Main.DrawPlayers_AfterProjectiles -= DrawPlayers_AfterProjectiles;
        }
        public static void DrawPlayers_AfterProjectiles(On_Main.orig_DrawPlayers_AfterProjectiles orig, Main self)
        {
            Player player = Main.LocalPlayer;

            if (player.dead || player.mount.Active || player.sleeping.isSleeping)
            {
                orig(self);
                return;
            }

            CanDrawAfterImage = true;

            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, RasterizerState.CullCounterClockwise, null, Main.GameViewMatrix.TransformationMatrix);

            Main.PlayerRenderer.DrawPlayer(Main.Camera, player, player.position, 0, player.Center);

            Main.spriteBatch.End();

            CanDrawAfterImage = false;

            orig(self);
        }
        */
    }
}
