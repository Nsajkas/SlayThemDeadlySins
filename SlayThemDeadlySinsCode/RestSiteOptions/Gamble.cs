using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using SlayThemDeadlySins.SlayThemDeadlySinsCode.Relics.Bollo;

namespace SlayThemDeadlySins.SlayThemDeadlySinsCode.RestSiteOptions;

public class Gamble (Player owner) : SlayThemDeadlySinsRestSiteOption (owner)
{
    //TODO: look into extending custom vars to work with Rest Site Options
    
    public override bool IsEnabled
    {
        get
        {
            if (GetPossibleRelics().Count == 0)
                return false;
            return true;
        }
    }

    public override async Task<bool> OnSelect()
    {
        RelicModel rightRelic = GetPossibleRelics()[GetPossibleRelics().Count - 1];
        //once the relic is added - add a check so it can't remove itself either 
        bool jackpot = Owner.RunState.Rng.Niche.NextBool();

        if (jackpot)
        {
            GoldVar goldGained = new GoldVar(((int)rightRelic.Rarity)*75);
            PlayerCmd.GainGold(goldGained.BaseValue, Owner);
        }
        else
        {
            RelicCmd.Remove(rightRelic);
        }
        
        return true;
    }

    private List<RelicModel> GetPossibleRelics()
    {
        List<RelicModel> retList = [];
        return Owner.Relics.Where((RelicModel r) => r is not SlotMachine).ToList();
    }

    private int GetRightRelicRarity()
    {
        if(GetPossibleRelics().Count == 0)
            return 0;
        
        return (int)(GetPossibleRelics()[GetPossibleRelics().Count - 1].Rarity);
    }
}