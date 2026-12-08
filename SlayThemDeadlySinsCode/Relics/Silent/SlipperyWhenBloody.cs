using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using SlayThemDeadlySins.SlayThemDeadlySinsCode.Relics;

namespace SlayThemDeadlySins.SlayThemDeadlySinsCode.Relics;

[Pool(typeof(SilentRelicPool))]
public class SlipperyWhenBloody() : SlayThemDeadlySinsRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Uncommon;
    
    private int _timesTriggered = 0;
    private int _damageThisCombat = 0;
    
    [SavedProperty]
    public int TimesTriggered
    {
        get => _timesTriggered;
        set
        {
            AssertMutable();
            _timesTriggered = value;
        }
    }
    
    [SavedProperty]
    public int DamageThisCombat
    {
        get => _damageThisCombat;
        set
        {
            AssertMutable();
            _damageThisCombat = value;
            
            SetRelicStatus();
            InvokeDisplayAmountChanged();
        }
    }

    public override bool ShowCounter => Status != RelicStatus.Disabled;
    public override int DisplayAmount
    {
        get
        {
            return DynamicVars["Treshold"].IntValue + TimesTriggered*DynamicVars["Increase"].IntValue - DamageThisCombat; 
        }
    }
    

    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Treshold", 10), new IntVar("Increase", 5)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<DexterityPower>()];

    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        if(room is not CombatRoom)
            return;
        PowerCmd.Apply<DexterityPower>(new ThrowingPlayerChoiceContext(), Owner.Creature, TimesTriggered,
            Owner.Creature, null);
        SetRelicStatus();
    }

    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props,
        Creature? dealer, CardModel? cardSource)
    {
        if(Owner.RunState.CurrentRoom is not CombatRoom || target != Owner.Creature || result.UnblockedDamage <= 0)
            return;
        DamageThisCombat += result.UnblockedDamage;
    }

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        if (IsHpLostTresholdTimesProcs())
        {
            Flash();
            TimesTriggered++;
        }
        DamageThisCombat = 0;
    }

    private bool IsHpLostTresholdTimesProcs()
    {
        return DamageThisCombat == (DynamicVars["Treshold"].IntValue + TimesTriggered*DynamicVars["Increase"].IntValue);
    }

    private void SetRelicStatus()
    {
        if (IsHpLostTresholdTimesProcs())
            Status = RelicStatus.Active;
        else if (DamageThisCombat > DynamicVars["Treshold"].IntValue + TimesTriggered*DynamicVars["Increase"].IntValue)
            Status = RelicStatus.Disabled;
        else
            Status = RelicStatus.Normal;
    }
}