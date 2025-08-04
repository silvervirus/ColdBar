using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using ColdBar;
using TestColdBar.Bar;
using UWE;

namespace TestColdBar.GUI
{
    [HarmonyPatch(typeof(uGUI_SceneHUD), "Awake")]
    public class uGUI_SceneHUD_Awake_ColdBarPatch
    
    {
        static void Postfix(uGUI_SceneHUD __instance)
        {
            CoroutineHost.StartCoroutine(InjectColdBar(__instance));
        }
       

    private static IEnumerator InjectColdBar(uGUI_SceneHUD hud)
{
    yield return new WaitForSeconds(0.5f); // Let UI initialize

    var barsPanel = hud.transform.Find("Content/BarsPanel");
    if (barsPanel == null)
    {
        Debug.LogError("[ColdBar] BarsPanel not found!");
        yield break;
    }

    var oxygenBar = hud.barOxygen;
    if (oxygenBar == null)
    {
        Debug.LogError("[ColdBar] barOxygen is null — cannot clone.");
        yield break;
    }

    var coldBarGO = GameObject.Instantiate(oxygenBar.gameObject, barsPanel);
    coldBarGO.name = "ColdBar";
    coldBarGO.SetActive(false);
    ColdBarStorage.ColdBarGO = coldBarGO;
    coldBarGO.transform.localPosition = new Vector3(165.246f, 100f, 90f);

    Object.DestroyImmediate(coldBarGO.GetComponent<uGUI_OxygenBar>());

    // Remove original oxygen % text
    var oldText = coldBarGO.transform.Find("Icon/Text");
    if (oldText != null)
        Object.Destroy(oldText.gameObject);

    // Setup Bar
    var barTransform = coldBarGO.transform.Find("Bar");
    var bar = barTransform?.GetComponent<uGUI_CircularBar>();
    if (barTransform != null && bar != null)
    {
        barTransform.localPosition = new Vector3(29.333f, 48f, 20f);
        barTransform.localScale = new Vector3(0.9f, 0.9f, 0.9f);
        bar.borderColor = new Color(0f, 0.705f, 1f, 1f);
        bar.color = new Color(0.5f, 0.9f, 1f, 1f);

        var barTex = RamuneLib.Utils.ImageUtils.GetTexture("ColdBar");
        if (barTex != null)
            bar._texture = barTex;
    }

    // Replace Icon
    var icon = coldBarGO.transform.Find("Icon/Icon")?.GetComponent<Image>();
    var iconTex = RamuneLib.Utils.ImageUtils.GetTexture("ColdIcon");
    if (icon != null && iconTex != null)
    {
        icon.sprite = Sprite.Create(iconTex, new Rect(0, 0, iconTex.width, iconTex.height), new Vector2(0.5f, 0.5f));
        icon.color = Color.white;
        icon.transform.localPosition = new Vector3(43f, 59f, 0f);
        icon.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
    }

    // Add background layer
    void AddOverlayTexture(string name, string textureName, Vector3 pos, Vector3 scale)
    {
        var tex = RamuneLib.Utils.ImageUtils.GetTexture(textureName);
        if (tex == null) return;

        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(coldBarGO.transform, false);
        var img = go.GetComponent<Image>();
        img.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
        img.raycastTarget = false;

        var rt = go.GetComponent<RectTransform>();
        rt.localPosition = pos;
        rt.localScale = scale;
        go.transform.SetAsFirstSibling();
    }

    AddOverlayTexture("BackgroundCold", "BackgroundCold", new Vector3(60f, 60f, -20f), new Vector3(1.2f, 1.2f, 0.8f));
    AddOverlayTexture("BorderCenter", "BorderCenter", new Vector3(43f, 52f, 0f), new Vector3(1.2f, 1.2f, 0.8f));
    AddOverlayTexture("BarCenter", "BarCenter", new Vector3(57.0f, 60f, -19f), new Vector3(0.73f, 0.73f, 0.8f));
   
    // PulseHalo
    var pulseHalo = coldBarGO.transform.Find("PulseHalo");
    if (pulseHalo != null)
    {
        pulseHalo.localPosition = new Vector3(37f, 58f, 0f);
        pulseHalo.localScale = new Vector3(2.5f, 2.5f, 0.8f);
        pulseHalo.gameObject.SetActive(false);
    }

    // PulseWave
    var pulseWave = coldBarGO.transform.Find("PulseWave");
    if (pulseWave != null)
    {
        pulseWave.localPosition = new Vector3(35f, 60f, 0f);
        pulseWave.localScale = new Vector3(0.8f, 0.8f, 0.8f);
        pulseWave.gameObject.SetActive(false);
    }

    // ColdPercentText
    GameObject textGO = new GameObject("ColdPercentText", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
    textGO.transform.SetParent(coldBarGO.transform, false);
    var text = textGO.GetComponent<Text>();
    text.supportRichText = true;
    text.text = "<b>0%</b>";
    text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
    text.alignment = TextAnchor.MiddleCenter;
    text.color = Color.white;
    text.fontSize = 18;

    var rtText = textGO.GetComponent<RectTransform>();
    rtText.localPosition = new Vector3(49f, 27f, 0f);
    rtText.localScale = new Vector3(0.8f, 0.8f, 0.8f);

    // Attach logic
    if (bar != null)
    {
        var coldBar = coldBarGO.AddComponent<uGUI_ColdBar>();
        coldBar.bar = bar;
        uGUI_ColdBar.Instance = coldBar;
    }

    Debug.Log("[ColdBar] Injection complete.");
}

    }
}