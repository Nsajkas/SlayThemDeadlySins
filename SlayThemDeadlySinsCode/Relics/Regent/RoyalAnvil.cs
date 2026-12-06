using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Saves.Runs;
using SlayThemDeadlySins.SlayThemDeadlySinsCode.Relics;

namespace SlayThemDeadlySins.SlayThemDeadlySinsCode.Relics;

[Pool(typeof(RegentRelicPool))]
public class RoyalAnvil() : SlayThemDeadlySinsRelic
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;
    public override bool ShowCounter => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromCard<SovereignBlade>(), HoverTipFactory.Static(StaticHoverTip.Forge)
    ];

    private int _timesTriggered;
    
    [SavedProperty]
    public int TimesTriggered
    {
        get => _timesTriggered;
        set
        {
            AssertMutable();
            _timesTriggered = value;
            InvokeDisplayAmountChanged();
        }
    }

    public override int DisplayAmount => TimesTriggered;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Counts", 4)];

    public override async Task AfterForge(decimal amount, Player forger, AbstractModel? source)
    {
        TimesTriggered++;
        if (TimesTriggered >= DynamicVars["Counts"].IntValue)
        {
            Flash();
            SovereignBlade sovereignBlade = forger.Creature.CombatState.CreateCard<SovereignBlade>(forger);
            sovereignBlade.CreatedThroughForge = false;
            CardPileAddResult combat = await CardPileCmd.AddGeneratedCardToCombat((CardModel) sovereignBlade, PileType.Hand, forger);
            TimesTriggered = 0;
        }
    }
}