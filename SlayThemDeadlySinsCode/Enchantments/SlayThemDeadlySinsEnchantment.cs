using BaseLib.Abstracts;
using BaseLib.Extensions;
using Godot;
using SlayThemDeadlySins.SlayThemDeadlySinsCode.Extensions;

namespace SlayThemDeadlySins.SlayThemDeadlySinsCode.Enchantments;

public class SlayThemDeadlySinsEnchantment : CustomEnchantmentModel
{
    //SlayThemDeadlySins/images/enchantments
    protected override string? CustomIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".EnchantmentImagePath();
    
}