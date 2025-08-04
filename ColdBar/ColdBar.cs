using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Linq;

namespace TestColdBar.Bar
{
    public class uGUI_ColdBar : MonoBehaviour
    {
        public static uGUI_ColdBar Instance;

        public uGUI_CircularBar bar;
        public float dampSpeed = 0.1f;

        private float curr = 0f;
        private float vel = 0f;

        private Image haloImage;
        private float blinkTimer = 0f;
        private bool isVisible = false;

        private static float currentCold = 0f;
        private const float maxCold = 100f;
        private float coldSpeed = 1f; // increase per second
        private float warmSpeed = 5f; // decrease per second
        private Text coldText;

        public static float GetCurrentCold() => currentCold; // ✅ Added this for FrostOverlay

        private void Awake()
        {
            if (bar == null)
                bar = transform.Find("Bar")?.GetComponent<uGUI_CircularBar>();

            if (bar == null)
            {
                Debug.LogError("[ColdBar] uGUI_CircularBar not found under 'Bar'.");
                return;
            }

            coldText = transform.Find("ColdPercentText")?.GetComponent<Text>();

            bar.borderColor = new Color32(0, 180, 255, 172); // bright cyan border
            bar.color = new Color(0.5f, 0.9f, 1f); // light blue fill

            haloImage = transform.Find("PulseHalo")?.GetComponent<Image>();
            if (haloImage == null)
                Debug.LogError("[ColdBar] PulseHalo image not found.");

            Instance = this;
            if (FrostOverlay.Instance == null)
            {
                var go = new GameObject("FrostOverlay");
                DontDestroyOnLoad(go);
                go.AddComponent<FrostOverlay>();
            }

        }


        private void LateUpdate()
        {
            if (Player.main == null || bar == null)
                return;

            bool exposed = IsExposedToCold();
            float target = exposed ? maxCold : 0f;
            float speed = exposed ? coldSpeed : warmSpeed;

            currentCold = Mathf.MoveTowards(currentCold, target, speed * Time.deltaTime);
            currentCold = Mathf.Clamp(currentCold, 0f, maxCold);

            float normalized = currentCold / maxCold;
            curr = Mathf.SmoothDamp(curr, normalized, ref vel, dampSpeed, float.PositiveInfinity, Time.deltaTime);
            bar.value = curr;

            bool visible = currentCold > 0.1f || exposed;
            bar.gameObject.SetActive(visible);

            if (coldText != null)
                coldText.text = $"{Mathf.RoundToInt(currentCold)}%";

            // Halo blinking
            if (haloImage != null)
            {
                if (currentCold >= 85f)
                {
                    float blinkSpeed = Mathf.Lerp(1f, 0.1f, (currentCold - 85f) / 15f);
                    blinkTimer += Time.deltaTime;

                    if (blinkTimer >= blinkSpeed)
                    {
                        isVisible = !isVisible;
                        haloImage.enabled = isVisible;
                        blinkTimer = 0f;
                    }
                }
                else
                {
                    haloImage.enabled = false;
                    blinkTimer = 0f;
                    isVisible = false;
                }
            }
        }

        private bool IsExposedToCold()
        {
            var player = Player.main;
            if (player == null)
                return false;

            // ✅ Inside a warm zone
            if (IsInWarmZone())
                return false;

            // ✅ Outside biome check
            string biome = player.GetBiomeString()?.ToLowerInvariant();
            if (!string.IsNullOrEmpty(biome))
            {
                bool isWarmBiome = biome.Contains("safe") ||
                                   biome.Contains("grassy") ||
                                   biome.Contains("kelp") ||
                                   biome.Contains("jellyshroom") ||
                                   biome.Contains("base");

                // ❌ Treat Lifepod biome as warm always (prevents night-cold issue in pod)
                if (biome.Contains("lifepod"))
                    return false;

                if (isWarmBiome)
                {
                    float dayScalar = DayNightCycle.main?.GetDayScalar() ?? 1f;
                    bool isNight = dayScalar < 0.25f || dayScalar > 0.75f;

                    if (!isNight)
                        return false; // warm during day
                }
            }

            return true;
        }

        private static bool IsInWarmZone()
        {
            var player = Player.main;
            if (player == null) return false;

            var root = player.transform.root;

            // ✅ Lifepod interior
            if (root.GetComponent<EscapePod>() != null ||
                root.GetComponent<IntroLifepodDirector>() != null)
                return true;

            // ✅ Powered Base interior
            if (player.IsInBase())
                return true;

            // ✅ In Seamoth
            if (player.inSeamoth)
                return true;

            // ✅ In Exosuit
            if (player.inExosuit)
                return true;

            // ✅ In Cyclops (SubRoot playerInside)
            if (player.currentSub is SubRoot sub && sub.playerInside)
                return true;

            return false;
        }



        public IEnumerator AnimateSnowflakeRise()
        {
            if (!IsExposedToCold() || currentCold <= 0.01f)
                yield break;

            var snowflakeGO = new GameObject("Snowflake", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            var rt = snowflakeGO.GetComponent<RectTransform>();
            rt.SetParent(transform, false);

            var img = snowflakeGO.GetComponent<Image>();
            Texture2D tex = RamuneLib.Utils.ImageUtils.GetTexture("Snowflakes");
            if (tex == null)
            {
                Destroy(snowflakeGO);
                yield break;
            }

            img.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
            img.color = new Color(1f, 1f, 1f, 0f);
            rt.sizeDelta = new Vector2(64f, 64f);

            Vector3 start = new Vector3(Random.Range(30f, 70f), 0f, 0f);
            Vector3 end = start + new Vector3(Random.Range(-10f, 10f), 80f, 0f);

            float duration = 1.2f;
            float time = 0f;

            while (time < duration)
            {
                float t = time / duration;
                rt.localPosition = Vector3.Lerp(start, end, t);
                rt.localEulerAngles = new Vector3(0f, 0f, t * 360f);
                float alpha = Mathf.Sin(t * Mathf.PI);
                img.color = new Color(1f, 1f, 1f, alpha);
                time += Time.deltaTime;
                yield return null;
            }

            Destroy(snowflakeGO);
        }
    }
}
