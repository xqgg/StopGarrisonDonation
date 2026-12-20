using HarmonyLib;
using System.Runtime.CompilerServices;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace StopGarrisonDonation
{
    // 🎯 正确继承官方的入口基类：MBSubModuleBase
    public class SubModule : MBSubModuleBase
    {
        // 🎯 严格重写（override）它的初始化加载方法
        // 禁止内联：Release 优化 + BLSE 动态 patch 栈帧会干扰无参 PatchAll 的栈帧推断
        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();

            // 创建 Harmony 实例并执行全自动Patch
            // 显式传入程序集：无参 PatchAll() 靠 new StackTrace() 反推调用方程序集，
            // 在 BLSE 的 patch 调用链 + Release 优化下会拿到 null ReflectedType 抛 NRE。
            var harmony = new Harmony("com.zhangsan.bannerlord.stopgarks");
            harmony.PatchAll(typeof(SubModule).Assembly);
        }
    }
}
