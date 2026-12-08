using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.RelicPools;
using SlayThemDeadlySins.SlayThemDeadlySinsCode.Relics;
using SlayThemDeadlySins.SlayThemDeadlySinsCode.RestSiteOptions;

namespace SlayThemDeadlySins.SlayThemDeadlySinsCode.Relics.Bollo;

[Pool(typeof(SharedRelicPool))]
public class SlotMachine() : SlayThemDeadlySinsAncientRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    public override bool TryModifyRestSiteOptions(Player player, ICollection<RestSiteOption> options)
    {
        if (player != Owner)
            return false;
        options.Add(new Gamble(player));
        return true;
    }
}