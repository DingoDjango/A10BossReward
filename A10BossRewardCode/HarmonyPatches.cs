using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace A10BossReward.A10BossRewardCode
{
    internal static class HarmonyPatches
    {
        internal static void InitializeHarmony()
        {
            Harmony harmony = new($"Dingo.Harmony.{MainFile.ModId}");

            harmony.Patch(
                original: AccessTools.Method(typeof(RewardsSet), nameof(RewardsSet.WithRewardsFromRoom)),
                prefix: new HarmonyMethod(typeof(HarmonyPatches), nameof(WithRewardsFromRoomPrefix))
            );
        }

        private static readonly MethodInfo GenerateRewardsForMethod = AccessTools.Method(typeof(RewardsSet), "GenerateRewardsFor", new[] { typeof(Player), typeof(AbstractRoom) });

        private static bool WithRewardsFromRoomPrefix(RewardsSet __instance, AbstractRoom room, ref RewardsSet __result)
        {
            if (!IsFirstDoubleBossFight(__instance.Player.RunState))
            {
                return true; // Return to original method in all cases but double boss
            }

            __instance.EmptyForRoom(room);
            if (room is CombatRoom combatRoom)
            {
                __instance.Rewards.AddRange((List<Reward>?)GenerateRewardsForMethod.Invoke(__instance, new object[] { __instance.Player, combatRoom }));

                if (combatRoom.ExtraRewards.TryGetValue(__instance.Player, out List<Reward>? extra)
                    && extra is not null)
                {
                    __instance.Rewards.AddRange(extra);
                }

                __result = __instance;
            }

            return false;
        }

        internal static bool IsFirstDoubleBossFight(IRunState runState)
        {
            if (runState.Map.SecondBossMapPoint == null)
            {
                return false;
            }

            MapCoord? coord = runState.CurrentMapCoord;
            return coord == runState.Map.BossMapPoint.coord;
        }
    }
}
