using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using SlayThemDeadlySins.SlayThemDeadlySinsCode.Cards;

namespace SlayThemDeadlySins.SlayThemDeadlySinsCode.Cards;

[Pool(typeof(IroncladCardPool))]
public class Backswing() : SlayThemDeadlySinsCard(2, CardType.Attack, CardRarity.Token, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(10, ValueProp.Move)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target, "play.Target");
        
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play)
            .Targeting(play.Target)
            .WithHitFx("vfx/vfx_attack_blunt", null, "blunt_attack.mp3")
            .Execute(choiceContext);

        PowerCmd.Apply<VulnerablePower>(choiceContext, play.Target, 1m, Owner.Creature, this);
        
        List<CardModel> orderedAttacks = CardPile.GetCards(Owner, PileType.Draw).Where((CardModel c) => c.Type == CardType.Attack)
            .OrderByDescending((CardModel c) => c.DynamicVars.Energy).ToList();
        if (orderedAttacks.Count > 0)
        {
            await CardCmd.AutoPlay(choiceContext, orderedAttacks.FirstOrDefault(), play.Target, AutoPlayType.Default);
        }


    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}