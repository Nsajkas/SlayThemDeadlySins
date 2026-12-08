using BaseLib.Config;
using Godot;
using MegaCrit.Sts2.Core.Localization;

namespace SlayThemDeadlySins.SlayThemDeadlySinsCode.Utils;

[ConfigHoverTipsByDefault]
internal class STDSConfigs : SimpleModConfig
{
    //[ConfigHoverTip] 
    public static bool OverrideAncientRarity { get; set; } = false;
    
    [ConfigSection("Ancients")]
    public static bool Bollo {get;set;} = true;
    public static bool Ckitten {get;set;} = true;
    
}