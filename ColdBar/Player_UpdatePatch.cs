using HarmonyLib;
using UnityEngine;
using TestColdBar.Bar;
namespace TestColdBar.Bar;
[HarmonyPatch(typeof(Player), "Update")]
public static class Player_Update_ColdBarPatch
{
    static void Postfix()
    {
        if (uGUI_ColdBar.Instance == null || uGUI.main?.hud == null)
            return;

        // Match visibility with the Oxygen bar
        bool showColdBar = uGUI.main.hud.barOxygen.activeSelf;

        var coldBarGO = uGUI_ColdBar.Instance.gameObject;
        if (coldBarGO.activeSelf != showColdBar)
        {
            coldBarGO.SetActive(showColdBar);
        }
    }
}