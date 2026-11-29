using System.Reflection;
using BaseLib.Config;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;
using SlayThemDeadlySins.SlayThemDeadlySinsCode.Utils;

namespace SlayThemDeadlySins.SlayThemDeadlySinsCode;

//You're recommended but not required to keep all your code in this package and all your assets in the SlayThemDeadlySins folder.
[ModInitializer(nameof(Initialize))]
public partial class MainFile : Node
{
    public const string ModId = "SlayThemDeadlySins"; //Used for resource filepath
    public const string ResPath = $"res://{ModId}";

    public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } =
        new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);

    public static void Initialize()
    {
        var assembly = Assembly.GetExecutingAssembly();

        //If you want to use scripts defined in your mod for Godot scenes, uncomment the following line.
        //Godot.Bridge.ScriptManagerBridge.LookupScriptsInAssembly(assembly);

        Harmony harmony = new(ModId);
        ModConfigRegistry.Register(ModId, new STDSConfigs());
        harmony.PatchAll(assembly);
    }

    public static void STDSLogInfo(string msg)
    {
        MainFile.Logger.Info("[SlayThemDeadlySins]" + msg);
    }

    public static void STDSLogWarning(string msg)
    {
        MainFile.Logger.Warn("[SlayThemDeadlySins]" + msg);
    }

    public static void STDSLogError(string msg)
    {
        MainFile.Logger.Error("[SlayThemDeadlySins]" + msg);
    }
}