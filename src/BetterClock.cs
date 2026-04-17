using BepInEx;
using HarmonyLib;
using System.Reflection;

namespace BetterClock
{
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    public class BetterClock : BaseUnityPlugin
    {
        public void Awake()
        {
            Settings.InitConfig(Config);
            Harmony harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
            Logger.LogInfo("Applying Harmony patches");
            harmony.PatchAll(Assembly.GetExecutingAssembly());
            int patchedMethods = 0;
            foreach (MethodBase method in harmony.GetPatchedMethods())
            {
                Logger.LogInfo("Patched " + method.DeclaringType.Name + "." + method.Name);
                patchedMethods++;
            }
            Logger.LogInfo(patchedMethods + " patches applied");
        }
    }
}
