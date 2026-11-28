using MegaCrit.Sts2.Core.Entities.Relics;

namespace SlayThemDeadlySins.SlayThemDeadlySinsCode.Relics;

public abstract class SlayThemDeadlySinsAncientRelic : SlayThemDeadlySinsRelic
{
    //TODO: update through mod settings
    //When ancients are set to not appear, this allows ancient relics to appear as Common, Uncommon or Rare instead
    public static bool useFallbackRarity = false;
    protected virtual RelicRarity FallbackRarity => RelicRarity.Rare;
    
    public override RelicRarity Rarity
    {
        get
        {
            if (useFallbackRarity)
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