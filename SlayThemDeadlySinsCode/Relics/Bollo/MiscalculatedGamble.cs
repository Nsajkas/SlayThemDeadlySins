using BaseLib.Cards;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Runs;
using SlayThemDeadlySins.SlayThemDeadlySinsCode.Cards;
using SlayThemDeadlySins.SlayThemDeadlySinsCode.Relics;

namespace SlayThemDeadlySins.SlayThemDeadlySins.images.relics;

[Pool(typeof(SharedRelicPool))]
public class MiscalculatedGamble() : SlayThemDeadlySinsAncientRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Ancient; //Bollo 

    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Chance", 13M)];
    //TODO: find a way to add a HoverTip for Purge as well
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<CalculatedGamble>(), HoverTipFactory.FromKeyword(BaseLibKeywords.Purge)];
        //HoverTipFactory.FromCardWithCardHoverTips<CalculatedGamble>();
        
    
        
    private CardModel CreatePurgingCalculatedGambleFromOriginal(CardModel original)
    {
        CardModel cardModel = Owner.RunState.CreateCard<CalculatedGamble>(Owner);
        cardModel.AddKeyword(BaseLibKeywords.Purge);
        if (original.IsUpgraded && cardModel.IsUpgradable)
        {
            CardCmd.Upgrade(cardModel);
        }
        if (original.Enchantment != null)
        {
            EnchantmentModel enchantmentModel = (EnchantmentModel)original.Enchantment.MutableClone();
            if (enchantmentModel.CanEnchant(cardModel))
            {
                CardCmd.Enchant(enchantmentModel, cardModel, enchantmentModel.Amount);
            }
        }
        return cardModel;
    }

    public override bool TryModifyCardRewardOptions(Player player, List<CardCreationResult> cardRewardOptions, CardCreationOptions creationOptions)
    {
        if (player != Owner)
        {
            return false;
        }

        foreach (CardCreationResult option in cardRewardOptions)
        {
            var chanceNum = this.Owner.RunState.Rng.Niche.NextInt(DynamicVars["Chance"].IntValue);
            if (chanceNum == 0)
            {
                Flash();
                CardModel original = option.Card;
                CardModel cardModel = CreatePurgingCalculatedGambleFromOriginal(original);
                option.ModifyCard(cardModel, this);
            }
        }
        return true;
    }
}