using HarmonyLib;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace StopGarrisonDonation
{
    // 🎯 正确继承官方的入口基类：MBSubModuleBase
    public class SubModule : MBSubModuleBase
    {
        // 🎯 严格重写（override）它的初始化加载方法
        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();

            // 创建 Harmony 实例并执行全自动Patch
            var harmony = new Harmony("com.zhangsan.bannerlord.stopgarks");
            harmony.PatchAll();
        }
    }
}
