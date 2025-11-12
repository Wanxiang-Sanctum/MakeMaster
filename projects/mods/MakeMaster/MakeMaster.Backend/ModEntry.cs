using GameData.Domains;
using HarmonyLib;
using TaiwuModdingLib.Core.Plugin;
using Redzen.Random;
using GameData.Domains.Taiwu;

namespace MakeMaster
{

    [PluginConfig("MakeMaster", "dai", "0.0.1")]
    public class MakeMaster : TaiwuRemakeHarmonyPlugin
    {
        Harmony harmony;
        public static bool upgrade; // 升级
        public static bool noMaterial; // 不消耗引子
        public static bool noResource; // 不消耗资源
        public static bool noTool; // 不消耗工具耐久
        public static bool isTaiwuMakingItem = false; // 是否是太吾在制作物品
        public override void Dispose()
        {
            if (harmony != null)
            {
                harmony.UnpatchSelf();
            }
        }
        public override void OnModSettingUpdate()
        {
            // DomainManager.Mod.GetSetting(ModIdStr, "BreakBaseChane", ref BreakBaseChane);
            DomainManager.Mod.GetSetting(ModIdStr, "upgrade", ref upgrade);
            DomainManager.Mod.GetSetting(ModIdStr, "noMaterial", ref noMaterial);
            DomainManager.Mod.GetSetting(ModIdStr, "noResource", ref noResource);
            DomainManager.Mod.GetSetting(ModIdStr, "noTool", ref noTool);
        }
        public override void Initialize()
        {
            harmony = Harmony.CreateAndPatchAll(typeof(MakeMaster));
        }

        // 1. 对这个函数进行 prefix 和 postfix 修补
        // 前缀用于在制作开始时设置标志，后缀用于在制作结束时清除标志 isTaiwuMakingItem
        // startMakeArguments.CharId == DomainManager.Taiwu.GetTaiwuCharId() 表示是太吾在制作物品
        // public GameData.Domains.Building.MakeItemData GameData.Domains.Building.BuildingDomain.StartMakeItem(GameData.Common.DataContext context, GameData.Domains.Building.StartMakeArguments startMakeArguments)
        [HarmonyPrefix]
        [HarmonyPatch(typeof(GameData.Domains.Building.BuildingDomain), "StartMakeItem", new Type[] { typeof(GameData.Common.DataContext), typeof(GameData.Domains.Building.StartMakeArguments) })]
        public static void BuildingDomain_StartMakeItem_Prefix(GameData.Domains.Building.StartMakeArguments startMakeArguments)
        {
            if (startMakeArguments.CharId == DomainManager.Taiwu.GetTaiwuCharId())
            {
                isTaiwuMakingItem = true;
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(GameData.Domains.Building.BuildingDomain), "StartMakeItem", new Type[] { typeof(GameData.Common.DataContext), typeof(GameData.Domains.Building.StartMakeArguments) })]
        public static void BuildingDomain_StartMakeItem_Postfix()
        {
            isTaiwuMakingItem = false;
        }

        // 2. 判断是否是太吾在制作物品，如果是，则设置在这个 RemoveItem 时什么都不做（需要开启 noMaterial）
        // public void GameData.Domains.Taiwu.TaiwuDomain.RemoveItem(GameData.Common.DataContext context, GameData.Domains.Item.ItemKey itemKey, int amount, sbyte itemSourceType, bool deleteItem, bool offLine = false)
        [HarmonyPrefix]
        [HarmonyPatch(typeof(GameData.Domains.Taiwu.TaiwuDomain), "RemoveItem", new Type[] { typeof(GameData.Common.DataContext), typeof(GameData.Domains.Item.ItemKey), typeof(int), typeof(sbyte), typeof(bool), typeof(bool) })]
        public static bool TaiwuDomain_RemoveItem_Prefix()
        {
            if (isTaiwuMakingItem && noMaterial)
            {
                return false; // 跳过原方法执行
            }
            return true; // 执行原方法
        }

        // 3. 判断是否是太吾在制作物品，如果是，则设置在这个 ConsumeResource 时什么都不做（需要开启 noResource）
        // public void GameData.Domains.Building.BuildingDomain.ConsumeResource(GameData.Common.DataContext context, sbyte resourceType, int delta)
        [HarmonyPrefix]
        [HarmonyPatch(typeof(GameData.Domains.Building.BuildingDomain), "ConsumeResource", new Type[] { typeof(GameData.Common.DataContext), typeof(sbyte), typeof(int) })]
        public static bool BuildingDomain_ConsumeResource_Prefix()
        {
            if (isTaiwuMakingItem && noResource)
            {
                return false; // 跳过原方法执行
            }
            return true; // 执行原方法
        }

        // 4. 判断是否是太吾在制作物品，如果是，则设置在这个 ReduceToolDurability 时什么都不做（需要开启 noTool）
        // public void GameData.Domains.Item.ItemDomain.ReduceToolDurability(GameData.Common.DataContext context, int charId, GameData.Domains.Item.ItemKey toolKey, int reduceValue, sbyte itemSourceType)
        [HarmonyPrefix]
        [HarmonyPatch(typeof(GameData.Domains.Item.ItemDomain), "ReduceToolDurability", new Type[] { typeof(GameData.Common.DataContext), typeof(int), typeof(GameData.Domains.Item.ItemKey), typeof(int), typeof(sbyte) })]
        public static bool ItemDomain_ReduceToolDurability_Prefix()
        {
            if (isTaiwuMakingItem && noTool)
            {
                return false; // 跳过原方法执行
            }
            return true; // 执行原方法
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(GameData.Domains.Building.BuildingDomain), "GetBuildingEffectForMake")]
        public static void Character_BuildingDomain_GetBuildingEffectForMake_HarmonyPrefix(ref (int, bool) __result)
        {
            if (MakeMaster.upgrade)
            {
                __result.Item2 = true;
            }
        }
    }
}