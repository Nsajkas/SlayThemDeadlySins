using BaseLib.Abstracts;
using BaseLib.Extensions;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.Localization;
using SlayThemDeadlySins.SlayThemDeadlySinsCode.Extensions;

namespace SlayThemDeadlySins.SlayThemDeadlySinsCode.RestSiteOptions;



public abstract class SlayThemDeadlySinsRestSiteOption(Player owner) : CustomRestSiteOption(owner)
{
    public override string OptionId => $"{MainFile.ModId.ToUpperInvariant()}-{GetType().Name.ToSnakeCase().ToUpperInvariant()}";
    //Loads from SlayThemDeadlySins/images/rest/your_rest_option.png
    public override string? CustomIconPath => $"{OptionId.RemovePrefix().ToLowerInvariant()}.png".RestOptionimagePath();

    public override LocString Description => new("rest_site_ui", $"{OptionId}.description");
    
    protected virtual LocString Title => new("rest_site_ui", $"{OptionId}.name");

    [HarmonyPatch(typeof(RestSiteOption), nameof(Title), MethodType.Getter)]
    public static class CustomRestSiteTitlePatch
    {
        [HarmonyPrefix]
        public static bool UseCustomTitle(RestSiteOption __instance, ref LocString __result)
        {
            if (__instance is not SlayThemDeadlySinsRestSiteOption restSiteOption)
                return true;
            __result = restSiteOption.Title;
            return false;
        }
    }
}