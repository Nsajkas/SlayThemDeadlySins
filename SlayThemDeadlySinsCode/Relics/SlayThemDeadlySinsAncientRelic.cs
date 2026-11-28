using MegaCrit.Sts2.Core.Entities.Relics;
using SlayThemDeadlySins.SlayThemDeadlySinsCode.Utils;

namespace SlayThemDeadlySins.SlayThemDeadlySinsCode.Relics;

public abstract class SlayThemDeadlySinsAncientRelic : SlayThemDeadlySinsRelic
{
    //When ancients are set to not appear, this allows ancient relics to appear as Common, Uncommon or Rare instead
    protected virtual RelicRarity FallbackRarity => RelicRarity.Rare;
    
    public override RelicRarity Rarity
    {
        get
        {
            if (STDSConfigs.OverrideAncientRarity)
            {
                return FallbackRarity;
            }
            else
            {
                return RelicRarity.Ancient;
            }
        }
    }
}