using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using SlayThemDeadlySins.SlayThemDeadlySinsCode.Enchantments;
using SlayThemDeadlySins.SlayThemDeadlySinsCode.Relics;

namespace SlayThemDeadlySins.SlayThemDeadlySinsCode.Relics.Ckitten;

[Pool(typeof(SharedRelicPool))]
public class RedHotBlacksmithTongs() : SlayThemDeadlySinsAncientRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Ancient;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromEnchantment<Searing>();
    
    public override bool HasUponPickupEffect => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(3)];
    
    protected override bool RelicAllowedToSpawn(Player owner)
    {
        IReadOnlyList<CardModel> cards = owner.Deck.Cards;

        return (cards.Count((CardModel c) => c.Type == CardType.Attack) > 0);
    }

    public override async Task AfterObtained()
    {
        var prefs = new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt, 0, DynamicVars.Cards.IntValue)
            { Cancelable = false, RequireManualConfirmation = true };

        Searing canonoicalEnchancement = ModelDb.Enchantment<Searing>();
        foreach (CardModel item in await CardSelectCmd.FromDeckForEnchantment(Owner, canonoicalEnchancement, DynamicVars.Cards.IntValue, prefs))
        {
            CardCmd.Enchant(canonoicalEnchancement.ToMutable(), item, 1m);
            CardCmd.Preview(item);
        }
    }
}