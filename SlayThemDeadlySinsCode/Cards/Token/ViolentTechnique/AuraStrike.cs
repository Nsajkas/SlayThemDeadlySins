using System.Diagnostics.CodeAnalysis;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
using SlayThemDeadlySins.SlayThemDeadlySinsCode.Cards;

namespace SlayThemDeadlySins.SlayThemDeadlySinsCode.Cards;

[Pool(typeof(DefectCardPool))]
public class AuraStrike() : SlayThemDeadlySinsCard(0,
    CardType.Attack, CardRarity.Token,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(3m, ValueProp.Move), new IntVar("Increase", 4m)];
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];
    
    private decimal _extraDamageFromOrbs;
    
    private decimal ExtraDamageFromOrbs
    {
        get
        {
            return _extraDamageFromOrbs;
        }
        set
        {
            AssertMutable();
            _extraDamageFromOrbs = value;
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target, "play.Target");
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play)
            .Targeting(play.Target)
            .WithHitFx("vfx/vfx_attack_blunt", null, "blunt_attack.mp3")
            .Execute(choiceContext);
    }
    

    public override async Task AfterOrbEvoked(PlayerChoiceContext choiceContext, OrbModel orb, IEnumerable<Creature> targets)
    {
        IEnumerable<AuraStrike> allAuraStrikes = Owner.PlayerCombatState.AllCards.OfType<AuraStrike>();
        decimal baseBalue = DynamicVars["Increase"].BaseValue;
        foreach (AuraStrike card in allAuraStrikes)
        {
            card.BuffFromOrbEvoked(baseBalue);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(1);
        DynamicVars["DamageIncrease"].UpgradeValueBy(1);
    }

    private void BuffFromOrbEvoked(decimal extraDamage)
    {
        DynamicVars.Damage.BaseValue += extraDamage;
        _extraDamageFromOrbs += extraDamage;
    }

    protected override void AfterDowngraded()
    {
        base.AfterDowngraded();
        DynamicVars.Damage.BaseValue += _extraDamageFromOrbs;
    }
}