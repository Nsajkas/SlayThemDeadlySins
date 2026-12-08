using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using SlayThemDeadlySins.SlayThemDeadlySinsCode.Cards;

namespace SlayThemDeadlySins.SlayThemDeadlySinsCode.Cards;
[Pool(typeof(NecrobinderCardPool))]
public class BoneWhip() : SlayThemDeadlySinsCard(2, CardType.Attack, CardRarity.Event, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new HpLossVar(10m),
        new CalculationBaseVar(0m), new ExtraDamageVar(1m).FromOsty(), new CalculatedDamageVar(ValueProp.Move).FromOsty()
        .WithMultiplier((CardModel c, Creature? _) => (c as BoneWhip).CalculateTotalDamage())];
    
    protected override HashSet<CardTag> CanonicalTags => [CardTag.OstyAttack];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        while (!Osty.CheckMissingWithAnim(Owner))
        {
            int currentHp = Owner.Osty.CurrentHp;
            DamageVar damage = new DamageVar((decimal)currentHp, ValueProp.Move);
            await DamageCmd.Attack(damage.BaseValue).FromOsty(Owner.Osty, this, play)
                            .Targeting(play.Target)
                            .WithHitFx("vfx/vfx_attack_blunt", null, "blunt_attack.mp3")
                            .Execute(choiceContext);
            await Cmd.Wait(0.35f);
            
            int hpLoss = Math.Min(currentHp, DynamicVars.HpLoss.IntValue);
            DamageVar damageToOsty = new DamageVar((decimal)hpLoss, ValueProp.Unpowered | ValueProp.Unblockable | ValueProp.Move);
            await CreatureCmd.Damage(choiceContext, Owner.Osty, damageToOsty, this, play);
            await Cmd.Wait(0.35f);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.HpLoss.UpgradeValueBy(-3m);
    }

    private decimal CalculateTotalDamage()
    {
        decimal totalDmg = 0;
        int counter = 0; // for effects like strength
        if (Owner.Osty?.CurrentHp > 0)
        {
            int currentHp = Owner.Osty.CurrentHp;
            while (currentHp > 0)
            {
                totalDmg += currentHp;
                counter++;
                int hpLoss = Math.Min(currentHp, DynamicVars.HpLoss.IntValue);
                currentHp -= hpLoss;
            }

            //a bit hacky, but calculated damage var will count all of these *once*
            if (Owner.Osty?.HasPower<StrengthPower>() == true)
            {
                totalDmg += (counter-1)*Owner.Osty.GetPowerAmount<StrengthPower>();
            }
            if (Owner.HasPower<CalcifyPower>())
            {
                totalDmg += (counter-1)*Owner.Creature.GetPowerAmount<CalcifyPower>();
            }
        }

        return totalDmg;
    }
}