using HarmonyLib;
using MCM.Abstractions.Base.Global;
using System.Diagnostics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CampaignBehaviors;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;

namespace StopGarrisonDonation
{
    [HarmonyPatch(typeof(GarrisonTroopsCampaignBehavior))]
    public class LeaveTroopsPatch
    {
        [HarmonyPatch("LeaveTroopsToGarrison")]
        [HarmonyPrefix]
        public static bool Prefix(MobileParty mobileParty, Settlement settlement, int numberOfTroopsToLeave, bool archersAreHighPriority)
        {
            // 基础空指针检查，规避运行时异常
            if (settlement == null || mobileParty == null || mobileParty.LeaderHero == null)
            {
                return true;
            }

            var settings = AttributeGlobalSettings<MyModSettings>.Instance;
            if (settings == null)
            {
                return true;
            }

            // 策略一：全局无条件拦截
            if (settings.DisableGlobally)
            {
#if DEBUG
                Debug.WriteLine($"[StopGarrisonDonation - DEBUG] 触发全局拦截。部队: {mobileParty.Name}, 目标定居点: {settlement.Name}");
#endif
                return false;
            }

            // 策略二：基于定居点所有权的定向拦截
            if (settings.ProtectPlayerOnly && settlement.OwnerClan == Clan.PlayerClan)
            {
#if DEBUG
                Debug.WriteLine($"[StopGarrisonDonation - DEBUG] 触发玩家领地拦截。部队: {mobileParty.Name}, 玩家定居点: {settlement.Name}");
#endif
                return false;
            }

            // 策略三：基于部队家族归属的定向拦截
            if (settings.OnlyForPlayerClan && mobileParty.LeaderHero.Clan == Clan.PlayerClan)
            {
#if DEBUG
                Debug.WriteLine($"[StopGarrisonDonation - DEBUG] 触发玩家家族部队拦截。自军队: {mobileParty.Name}, 目标定居点: {settlement.Name}");
#endif
                return false;
            }

            return true;
        }
    }
}
