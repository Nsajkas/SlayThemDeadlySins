using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace SlayThemDeadlySins.SlayThemDeadlySinsCode.Enchantments;

public class OverrideMaxUpgradeLevelAttribute
{
    public static readonly SavedSpireField<CardModel, bool> InfiniteUpgradesFlag = new (() => false, "infinite_upgrades_flag");
}

[HarmonyPatch(typeof(CardModel), nameof(CardModel.MaxUpgradeLevel),  MethodType.Getter)]
public class OverridenMaxUpgradeLevel
{
    private const int MAX_UPGRADELEVEL = 999999999;
    [HarmonyPrefix]
    public static bool OverrideMaxUpgradeLevel(CardModel __instance, ref int __result)
    {
        if (OverrideMaxUpgradeLevelAttribute.InfiniteUpgradesFlag.Get(__instance))
        {
            MainFile.Logger.Info("Searing OverrideMaxUpgradeLevel triggered");
            __result = MAX_UPGRADELEVEL;
            return false;
        }
        return true;
    }
}

public class Searing : SlayThemDeadlySinsEnchantment
{
    public override bool ShowAmount => false;
    
    public override bool CanEnchant(CardModel card)
    {
        return base.CanEnchant(card) && card.Type == CardType.Attack;
    }
    
    protected override void OnEnchant()
    {
        OverrideMaxUpgradeLevelAttribute.InfiniteUpgradesFlag.Set(Card, true);
        MainFile.STDSLogInfo(Card.Title + " Enchanted with Searing");
    }
}