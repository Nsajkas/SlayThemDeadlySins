using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace SlayThemDeadlySins.SlayThemDeadlySinsCode.Enchantments;

public class OverrideMaxUpgradeLevelAttribute
{
    public static readonly SavedSpireField<CardModel, bool> InfiniteUpgradesFlag = new (() => false, "infinite_upgrades_flag");
}

public class SearingAttribute
{
    public static readonly SavedSpireField<CardModel, bool> HasSearingEnchant = new (() => false, "has_searing_enchant");
    public static readonly SavedSpireField<CardModel, int> TimesUpgraded = new (() => 0, "searing_counter");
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


[HarmonyPatch(typeof(CardModel), "OnUpgrade", MethodType.Normal)]
public class OverridenOnUpgrade
{
    [HarmonyPostfix]
    public static void SignalSearingOnUpgrade(CardModel __instance)
    {
        if (SearingAttribute.HasSearingEnchant.Get(__instance))
        {
            MainFile.Logger.Info("Searing OnCardUpgrade triggered");
            Searing.OnCardUpgraded(__instance);
        }
    }
}

public class Searing : SlayThemDeadlySinsEnchantment
{
    public override bool CanEnchant(CardModel card)
    {
        return base.CanEnchant(card) && (card.Type == CardType.Attack && card.CurrentUpgradeLevel == card.MaxUpgradeLevel);
    }
    
    protected override void OnEnchant()
    {
        OverrideMaxUpgradeLevelAttribute.InfiniteUpgradesFlag.Set(Card, true);
        SearingAttribute.HasSearingEnchant.Set(Card, true);
        SearingAttribute.TimesUpgraded.Set(Card, 0);
        MainFile.STDSLogInfo(Card.Title + " Enchanted with Searing");
    }
    
    public override int EnchantPlayCount(int originalPlayCount)
    {
        return originalPlayCount + SearingAttribute.TimesUpgraded.Get(Card);
    }
    
    //TODO: stress-test. Static method means no way to check owner.
    public static void OnCardUpgraded(CardModel cardInstance)
    {
        MainFile.Logger.Info("Searing OnUpgraded procced for whatever reason");
        int timesUpgraded = SearingAttribute.TimesUpgraded.Get(cardInstance);
        timesUpgraded++;
        SearingAttribute.TimesUpgraded.Set(cardInstance, timesUpgraded);
        cardInstance.EnergyCost.SetCustomBaseCost(cardInstance.EnergyCost.Canonical + timesUpgraded);
    }
}