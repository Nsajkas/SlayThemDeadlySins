using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using SlayThemDeadlySins.SlayThemDeadlySinsCode.Cards;
using SlayThemDeadlySins.SlayThemDeadlySinsCode.Powers.Regent;

namespace SlayThemDeadlySins.SlayThemDeadlySinsCode.Cards;
[Pool(typeof(SilentCardPool))]
public class Starbeam() : SlayThemDeadlySinsCard(2, CardType.Attack, CardRarity.Event, TargetType.AnyEnemy)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<LeakingStarlight>()];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<LeakingStarlight>(1), new DamageVar(10, ValueProp.Move)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        //TODO: create your own vfx??
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).WithAttackerAnim("Cast", 0.5f)
            .Targeting(play.Target)
            .BeforeDamage(async delegate
                {
                    if (play.Target.IsAlive)
                    {
                        NHyperbeamVfx starBeamVfx = NHyperbeamVfx.Create(Owner.Creature, play.Target);
                        if (starBeamVfx != null)
                        {
                            NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(starBeamVfx);
                            await Cmd.Wait(0.5f);
                        }

                        NHyperbeamImpactVfx starbeamImpactVfx = NHyperbeamImpactVfx.Create(Owner.Creature, play.Target);
                        if (starbeamImpactVfx != null)
                        {
                            NCombatRoom.Instance?.CombatVfxContainer.AddChildSafely(starbeamImpactVfx);
                        }
                    }
                }
            ).Execute(choiceContext);
        await PowerCmd.Apply<LeakingStarlight>(choiceContext, play.Target, DynamicVars["LeakingStarlight"].BaseValue,
            Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["LeakingStarlight"].UpgradeValueBy(1);
    }
}