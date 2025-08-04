using BepInEx;
using HarmonyLib;
using UnityEngine; 
using TestColdBar.GUI;

namespace TestColdBar
{
    [BepInPlugin(MyGUID, PluginName, Version)]
    public class ColdBarPlugin : BaseUnityPlugin
    {
        private const string MyGUID = "com.Cookay.subnautica.coldbar";
        private const string PluginName = "ColdBar UI";
        private const string Version = "1.0.0";

        private void Awake()
        {
            Logger.LogInfo("[ColdBar] Plugin loaded successfully.");

            var harmony = new Harmony(MyGUID);
            harmony.PatchAll();

            Logger.LogInfo("[ColdBar] Harmony patches applied.");
        }
        
    }
}