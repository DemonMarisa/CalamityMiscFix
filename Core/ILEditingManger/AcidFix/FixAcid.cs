using CalamityMiscFix.Content.Configs;
using CalamityMod;
using CalamityMod.CalPlayer;
using CalamityMod.Events;
using System.Reflection;
using Terraria;
using Terraria.GameContent.Events;
using Terraria.ModLoader;

namespace CalamityMiscFix.Core.ILEditingManger.AcidFix
{
    internal class FixAcid : ModSystem
    {
        public override void Load()
        {
            if (!CMFConfigs.Instance.FixAcid)
                return;
            MethodInfo originalMethod = typeof(AcidRainEvent).GetMethod(nameof(AcidRainEvent.TryStartEvent));
            MonoModHooks.Add(originalMethod, TryStartEvent_Hook);
        }
        public static void TryStartEvent_Hook(bool forceRain = false)
        {
            if (AcidRainEvent.AcidRainEventIsOngoing || (!NPC.downedBoss1 && !Main.hardMode && !DownedBossSystem.downedAquaticScourge) || BossRushEvent.BossRushActive)
                return;

            int playerCount = Main.CurrentFrameFlags.ActivePlayersCount;

            if (playerCount > 0)
            {
                // LanternNight
                LanternNight.GenuineLanterns = false;
                LanternNight.ManualLanterns = false;
                AcidRainEvent.AcidRainEventIsOngoing = true;
                AcidRainEvent.AccumulatedKillPoints = AcidRainEvent.NeededEnemyKills;

                // Make it rain normally
                if (forceRain)
                {
                    Main.raining = true;
                    Main.cloudBGActive = 1f;
                    Main.numCloudsTemp = Main.maxClouds;
                    Main.numClouds = Main.numCloudsTemp;
                    Main.windSpeedCurrent = 0.72f;
                    Main.windSpeedTarget = Main.windSpeedCurrent;
                    Main.weatherCounter = 60 * 60 * 10; // 10 minutes of rain. Remember, once the rain goes away, so does the invasion.
                    Main.rainTime = Main.weatherCounter;
                    Main.maxRaining = 0.89f;
                    CalamityNetcode.SyncWorld();
                }
                AcidRainEvent.HasTriedToSummonOldDuke = false;
                AcidRainEvent.TimeSinceLastAcidRainKill = 0; // Reset the kill cooldown, just in case.
            }

            AcidRainEvent.UpdateInvasion();
            AcidRainEvent.BroadcastEventText("Mods.CalamityMod.Events.AcidRainStart"); // A toxic downpour falls over the wasteland seas!
        }
    }
}
