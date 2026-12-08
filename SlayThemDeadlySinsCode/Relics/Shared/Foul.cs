using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Potions;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using SlayThemDeadlySins.SlayThemDeadlySinsCode.Relics;

namespace SlayThemDeadlySins.SlayThemDeadlySinsCode.Relics;

[Pool(typeof(SharedRelicPool))]
public class Foul() : SlayThemDeadlySinsRelic
{
    public override RelicRarity Rarity => RelicRarity.Shop;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPotion<FoulPotion>()];

    public override bool TryModifyRewards(Player player, List<Reward> rewards, AbstractRoom? room)
    {
        if (player != Owner || room == null)
            return false;

        int counter = rewards.Where((Reward r) => (r is PotionReward) && !((r as PotionReward).Potion is FoulPotion)).Count();
        rewards.RemoveAll((Reward r) => (r is PotionReward) && !((r as PotionReward).Potion is FoulPotion));

        for (int i = 0; i < counter; i++)
        {
            rewards.Add(new PotionReward(ModelDb.Potion<FoulPotion>().ToMutable(), player));
        }

        return counter > 0;
    }
    
    //TODO: investigate how hard it would be to to replace *all* potions - including shop ones
}