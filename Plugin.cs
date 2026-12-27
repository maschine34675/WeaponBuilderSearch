using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using WeaponBuilderSearch.Patches;
#if SPT50
using BepInEx.Unity.IL2CPP;
using Il2CppInterop.Runtime.Injection;
using WeaponBuilderSearch.UI;
#endif

namespace WeaponBuilderSearch
{
    public enum SearchBarPosition
    {
        BelowAttachments,
        AboveAttachments
    }

    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
#if SPT50
    [BepInDependency("com.sptushonka.core", ">=5.0.0")]
    public class Plugin : BasePlugin
#else
    public class Plugin : BaseUnityPlugin
#endif
    {
        public const string PluginGuid = "com.maschine.WeaponBuilderSearch";
        public const string PluginName = "maschine-WeaponBuilderSearch";
        public const string PluginVersion = "3.0.0";

#if SPT50
        public static new ManualLogSource Log;
#else
        public static ManualLogSource Log;
#endif
        public static ConfigEntry<bool> Enabled;
        public static ConfigEntry<int> MinItemsForSearch;
        public static ConfigEntry<SearchBarPosition> BarPosition;

#if SPT50
        public override void Load()
        {
            Log = base.Log;
#else
        private void Awake()
        {
            Log = Logger;
#endif
            Enabled = Config.Bind("General", "Enabled", true,
                Tagged("Enable Attachment Search", 30,
                    "Adds a search field to the attachment list of a weapon slot. A change takes effect after a game restart."));
            MinItemsForSearch = Config.Bind("General", "MinItemsForSearch", 6,
                Tagged("Minimum Attachments For Search", 20,
                    "Show the search field only when at least this many attachments are listed."));
            BarPosition = Config.Bind("General", "SearchBarPosition", SearchBarPosition.BelowAttachments,
                Tagged("Search Field Position", 10,
                    "Where the search field is placed relative to the attachment list."));

            if (Enabled.Value)
            {
#if SPT50
                ClassInjector.RegisterTypeInIl2Cpp<AttachmentSearchController>();
#endif
                new DropDownMenuShowPatch().Enable();
                new DropDownMenuClosePatch().Enable();
            }

            Log.LogInfo($"{PluginName} v{PluginVersion} loaded.");
        }

        private static ConfigDescription Tagged(string displayName, int order, string description)
        {
            return new ConfigDescription(description, null,
                new ConfigurationManagerAttributes { DispName = displayName, Order = order });
        }
    }
}
