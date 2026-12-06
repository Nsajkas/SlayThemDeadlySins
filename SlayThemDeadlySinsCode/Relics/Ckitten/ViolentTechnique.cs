using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Saves.Runs;
using SlayThemDeadlySins.SlayThemDeadlySinsCode.Cards;
using SlayThemDeadlySins.SlayThemDeadlySinsCode.Relics;

namespace SlayThemDeadlySins.SlayThemDeadlySinsCode.Relics.Ckitten;

//TODO: harmony patch a constructor to call SetupForPlayer
//In the meantime, just keep this only available as an ancient relic and ignore it when going back to fallback rarity 

[Pool(typeof(SharedRelicPool))]
public class ViolentTechnique() : SlayThemDeadlySinsAncientRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Ancient;

    //hack to avoid spawning this relic even when Ancient Relics are set to use fallback rarity. Remove/change once a way to call SetupForPlayer outside an ancient offer has been patched in.
    protected override RelicRarity FallbackRarity => RelicRarity.Ancient;

    public override bool HasUponPickupEffect => true;
    private List<IHoverTip> _customHoverTips = [];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => _customHoverTips;

    private SerializableCard? _uniqueAttack;
    
    [SavedProperty]
    public SerializableCard? UniqueAttack
    {
        get
        {
            return _uniqueAttack;
        }
        private set
        {
            AssertMutable();
            _uniqueAttack = value;
            UpdateHoverTips();
        }
    }

    protected override IEnumerable<DynamicVar> CanonicalVars => [new StringVar("AttackModel")];
    
    //Sets up the specifc attack unique to the Player's character
    public bool SetupForPlayer(Player player)
    {
        AssertMutable();
        CardModel cardModel = CardModelForCharacter(player.Character).ToMutable();
        if (cardModel != null)
        {
            UniqueAttack = cardModel.ToSerializable();
            UpdateHoverTips();
            return true;
        }
        MainFile.STDSLogError("Something has gone very, very wrong with ViolentTechnique");
        return false;
    }
    
    //Not making it a generic to allow for cross-mod compatibility
    private CardModel CardModelForCharacter(CharacterModel playerCharacter)
    {
        //TODO: default
        //only add the fool once they're on the main branch and has "official" balance
        CardModel cardGained = ModelDb.Card<ConsolationAttack>(); 
            
        if (playerCharacter is MegaCrit.Sts2.Core.Models.Characters.Ironclad)
        {
            cardGained = ModelDb.Card<Backswing>();
        }
        else if (playerCharacter is MegaCrit.Sts2.Core.Models.Characters.Silent)
        {
            cardGained = ModelDb.Card<KarateChop>();
        }
        else if (playerCharacter is MegaCrit.Sts2.Core.Models.Characters.Defect)
        {
            cardGained = ModelDb.Card<AuraStrike>();
        }
        else if (playerCharacter is MegaCrit.Sts2.Core.Models.Characters.Necrobinder) //why the F does this require a full import unlike the others??
        {
            cardGained = ModelDb.Card<BoneWhip>();
        }
        else if (playerCharacter is MegaCrit.Sts2.Core.Models.Characters.Regent)
        {
            cardGained = ModelDb.Card<Starbeam>();
        }

        return cardGained;
    }

    protected override void AfterCloned()
    {
        base.AfterCloned();
        _customHoverTips = [];
    }

    public override async Task AfterObtained()
    {
        CardModel card = Owner.RunState.CreateCard(CardModelForCharacter(Owner.Character), Owner);
        CardCmd.PreviewCardPileAdd(await CardPileCmd.Add(card, PileType.Deck));
    }

    private void UpdateHoverTips()
    {
        _customHoverTips.Clear();
        if (UniqueAttack != null)
        {
            CardModel cardModel = CardModel.FromSerializable(UniqueAttack);
            _customHoverTips.AddRange(cardModel.HoverTips);
            _customHoverTips.Add(HoverTipFactory.FromCard(cardModel));
            ((StringVar)DynamicVars["AttackModel"]).StringValue = cardModel.Title;
        }
    }
}