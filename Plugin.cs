using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using WeaponBuilderSearch.Patches;

namespace WeaponBuilderSearch
{
    public enum SearchBarPosition
    {
        BelowAttachments,
        AboveAttachments
    }

    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    [BepInDependency("com.sptushonka.core")]
    public class Plugin : BasePlugin
    {
        public const string PluginGuid = "com.maschine.WeaponBuilderSearch";
        public const string PluginName = "maschine-WeaponBuilderSearch";
        public const string PluginVersion = "3.0.0";

        public static new ManualLogSource Log;
        public static ConfigEntry<bool> Enabled;
        public static ConfigEntry<int> MinItemsForSearch;
        public static ConfigEntry<SearchBarPosition> BarPosition;

        public override void Load()
        {
            Log = base.Log;

            Enabled = Config.Bind("General", "Enabled", true,
                "Enable attachment search in the weapon builder dropdown.");
            MinItemsForSearch = Config.Bind("General", "MinItemsForSearch", 6,
                "Show the search field only when at least this many attachments are listed.");
            BarPosition = Config.Bind("General", "SearchBarPosition", SearchBarPosition.BelowAttachments,
                "Where the search bar is placed relative to the attachment list.");

            if (Enabled.Value)
            {
                new DropDownMenuShowPatch().Enable();
                new DropDownMenuClosePatch().Enable();
            }

            Log.LogInfo($"{PluginName} v{PluginVersion} loaded.");
        }
    }
}
