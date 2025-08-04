using UnityEngine;
using UnityEngine.UI;

namespace TestColdBar.Bar
{
    public class FrostOverlay : MonoBehaviour
    {
        private static FrostOverlay instance;
        public static FrostOverlay Instance => instance;

        private Image frostImage;
        private Image crackImage;

        private float maxAlpha = 0.6f;            // Max opacity for full frost
        private float coldThreshold = 85f;        // When frost fully appears
        private float crackAlphaFactor = 0.7f;    // Cracks less visible than frost

        private void Awake()
        {
            if (instance == null)
                instance = this;
            else
            {
                Destroy(gameObject);
                return;
            }

            frostImage = CreateOverlayImage("FrostOverlay", "Frost");
            crackImage = CreateOverlayImage("FrostCrackOverlay", "FrostCrack");
        }

        private void Update()
        {
            if (uGUI_ColdBar.Instance == null)
                return;

            float cold = uGUI_ColdBar.GetCurrentCold();
            float t = Mathf.InverseLerp(0f, coldThreshold, cold);
            float alpha = Mathf.Lerp(0f, maxAlpha, t);

            SetAlpha(frostImage, alpha);
            SetAlpha(crackImage, alpha * crackAlphaFactor);
        }

        private Image CreateOverlayImage(string name, string textureName)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(uGUI.main.transform, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            var img = go.GetComponent<Image>();
            Texture2D tex = RamuneLib.Utils.ImageUtils.GetTexture(textureName);
            if (tex != null)
            {
                img.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
                img.preserveAspect = false;
                img.raycastTarget = false;
                img.color = new Color(1f, 1f, 1f, 0f); // Start fully transparent
            }
            else
            {
                Debug.LogWarning($"[FrostOverlay] Texture not found: {textureName}");
                Destroy(go);
                return null;
            }

            return img;
        }

        private void SetAlpha(Image img, float alpha)
        {
            if (img == null) return;
            Color c = img.color;
            c.a = alpha;
            img.color = c;
        }
    }
}
