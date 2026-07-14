using BepInEx;
using R2API;
using R2API.ContentManagement;

namespace CommandExcludeTemporaryItems
{
    [BepInDependency(LanguageAPI.PluginGUID)]
    [BepInDependency(R2APIContentManager.PluginGUID)]
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginAuthor = "RiskOfRain2Modding";
        public const string PluginName = "CommandExcludeTemporaryItems";
        public const string PluginVersion = "1.0.0";
        public const string PluginGUID = PluginAuthor + "." + PluginName;

        public void Awake()
        {
            Log.Init(Logger);

            ArtifactRegistration.Register();
            Hooks.Init();
        }
    }
}
