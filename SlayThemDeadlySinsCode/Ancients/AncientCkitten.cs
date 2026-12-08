using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Models;
using SlayThemDeadlySins.SlayThemDeadlySinsCode.Relics.Ckitten;
using SlayThemDeadlySins.SlayThemDeadlySinsCode.Utils;

namespace SlayThemDeadlySins.SlayThemDeadlySinsCode.Ancients;

public class Ckitten : CustomAncientModel
{
    protected override OptionPools MakeOptionPools => new(
        MakePool(
            AncientOption<CatEars>(),
            AncientOption<FightNotFlight>(),
            AncientOption<Fishbone>()),
        MakePool(
            AncientOption<BerserkersAxe>(),
            AncientOption<StormOfClaws>(),
            AncientOption<BrassKnuckles>()),
        MakePool(
            AncientOption<RedHotBlacksmithTongs>(),
            AncientOption<FrozenDagger>(),
            AncientOption<ViolentTechnique>(1, technique =>
            {
                if (Owner != null)
                    technique.SetupForPlayer(Owner);
                return technique;
            })));

    public override Color DialogueColor => new("C8A2C8");
    //TODO: also set relic choice button color
    
    
    public override bool IsValidForAct(ActModel act)
    {
        return act.ActNumber() == 3 && STDSConfigs.Ckitten;
    }
}