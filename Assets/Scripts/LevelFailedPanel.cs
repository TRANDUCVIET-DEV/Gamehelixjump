using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LevelFailedPanel : ShowHidable
{
    // Được gọi từ UIManager với screenshot + progress
    public void ShowWithData(Texture2D screenshot, float progress)
    {
        BuildFailScreen(screenshot, progress);
        Show();
    }

    public override void Show(bool animate = true, Action completed = null)
    {
        // Nếu gọi trực tiếp (không qua ShowWithData), build không có screenshot
        if (transform.Find("FailScreen") == null)
            BuildFailScreen(null, 0f);
        base.Show(animate, completed);
    }

    // ─────────────────────────────────────────────────────────────────────────
    private void BuildFailScreen(Texture2D screenshot, float progress)
    {
        // Xoá cũ
        Transform old = transform.Find("FailScreen");
        if (old != null) Destroy(old.gameObject);

        // ── Root ─────────────────────────────────────────────────────────────
        GameObject root = new GameObject("FailScreen");
        root.transform.SetParent(this.transform, false);
        root.transform.SetAsLastSibling();
        RectTransform rtRoot = root.AddComponent<RectTransform>();
        rtRoot.anchorMin = Vector2.zero; rtRoot.anchorMax = Vector2.one;
        rtRoot.sizeDelta = Vector2.zero; rtRoot.anchoredPosition = Vector2.zero;
        root.AddComponent<Image>().color = Color.clear; // transparent container

        // ── 1. BACKGROUND: ảnh game lúc chết ─────────────────────────────────
        GameObject bgObj = new GameObject("BgCapture");
        bgObj.transform.SetParent(root.transform, false);
        Fit(bgObj, Vector2.zero, Vector2.one);
        Image bgImg = bgObj.AddComponent<Image>();

        if (screenshot != null)
        {
            // Tạo Sprite từ screenshot texture
            Sprite sp = Sprite.Create(screenshot,
                new Rect(0, 0, screenshot.width, screenshot.height),
                new Vector2(0.5f, 0.5f));
            bgImg.sprite = sp;
            bgImg.color = Color.white;
        }
        else
        {
            bgImg.color = new Color(0.08f, 0.04f, 0.12f, 1f);
        }

        // ── 2. LỚP PHỦ TỐI (mờ nhẹ để nổi text) ────────────────────────────
        GameObject dimObj = new GameObject("Dim");
        dimObj.transform.SetParent(root.transform, false);
        Fit(dimObj, Vector2.zero, Vector2.one);
        dimObj.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.55f);

        // ── 3. ICON 💀 ───────────────────────────────────────────────────────
        MakeText(root.transform, "IconFail", "💀",
            new Vector2(0.3f, 0.66f), new Vector2(0.7f, 0.80f),
            Color.white, 140);

        // ── 4. TIÊU ĐỀ "GAME OVER" ───────────────────────────────────────────
        MakeTextOutlined(root.transform, "TitleFail", "GAME OVER",
            new Vector2(0.05f, 0.56f), new Vector2(0.95f, 0.67f),
            new Color(1f, 0.22f, 0.22f, 1f),
            new Color(0.7f, 0f, 0f, 0.8f), 150);

        // ── 5. PROGRESS BAR (% đạt được lúc chết) ────────────────────────────
        BuildProgressBar(root.transform, progress,
            new Vector2(0.08f, 0.50f), new Vector2(0.92f, 0.555f));

        // Nhãn phần trăm
        int pct = Mathf.RoundToInt(progress * 100f);
        MakeTextOutlined(root.transform, "PctLabel", pct + "% ĐÃ VƯỢT QUA",
            new Vector2(0.1f, 0.455f), new Vector2(0.9f, 0.502f),
            new Color(1f, 1f, 1f, 0.75f), null, 48);

        // ── 6. ĐIỂM ──────────────────────────────────────────────────────────
        int levelScore = LevelManager.Instance != null ? LevelManager.Instance.Score : 0;
        MakeTextOutlined(root.transform, "ScoreVal", FormatScore(levelScore),
            new Vector2(0.15f, 0.36f), new Vector2(0.85f, 0.455f),
            Color.white, new Color(0f, 0f, 0f, 0.5f), 110);

        MakeText(root.transform, "ScoreLabel", "ĐIỂM",
            new Vector2(0.15f, 0.315f), new Vector2(0.85f, 0.365f),
            new Color(1f, 1f, 1f, 0.5f), 45);

        // ── 7. HAI NÚT NHỎ BO GÓC ────────────────────────────────────────────
        // Nút CHƠI LẠI
        MakeRoundedButton(root.transform, "BtnRetry",
            "🔁  CHƠI LẠI",
            new Vector2(0.15f, 0.18f), new Vector2(0.47f, 0.27f),
            new Color(0.07f, 0.70f, 0.34f, 1f),
            new Color(0.05f, 0.42f, 0.20f, 1f),
            () => {
                GameManager.LoadGame(new LevelStartData {
                    StartScore = 0,
                    GameType = GameType.ContinuesLevel
                });
            });

        // Nút VỀ HOME
        MakeRoundedButton(root.transform, "BtnHome",
            "🏠  VỀ HOME",
            new Vector2(0.53f, 0.18f), new Vector2(0.85f, 0.27f),
            new Color(0.12f, 0.12f, 0.35f, 1f),
            new Color(0.18f, 0.70f, 1f, 0.55f),
            () => {
                GameManager.LoadScene(Scene.Home.ToString());
            });
    }

    // ── Progress bar ─────────────────────────────────────────────────────────
    private void BuildProgressBar(Transform parent, float progress, Vector2 aMin, Vector2 aMax)
    {
        // Track (nền xám)
        GameObject track = new GameObject("ProgressTrack");
        track.transform.SetParent(parent, false);
        Fit(track, aMin, aMax);
        Image trackImg = track.AddComponent<Image>();
        trackImg.color = new Color(1f, 1f, 1f, 0.15f);

        // Fill (đỏ → vàng theo %)
        GameObject fill = new GameObject("ProgressFill");
        fill.transform.SetParent(track.transform, false);
        RectTransform rtFill = fill.AddComponent<RectTransform>();
        rtFill.anchorMin = Vector2.zero;
        rtFill.anchorMax = new Vector2(Mathf.Clamp01(progress), 1f);
        rtFill.sizeDelta = Vector2.zero;
        rtFill.anchoredPosition = Vector2.zero;
        Image fillImg = fill.AddComponent<Image>();

        // Màu fill: đỏ→vàng theo tiến trình
        Color fillColor = Color.Lerp(
            new Color(1f, 0.25f, 0.25f, 1f),   // 0% = đỏ
            new Color(1f, 0.85f, 0.1f, 1f),    // 100% = vàng
            progress);
        fillImg.color = fillColor;

        // Đường viền sáng trên fill
        Outline ol = fill.AddComponent<Outline>();
        ol.effectColor = new Color(1f, 1f, 1f, 0.3f);
        ol.effectDistance = new Vector2(0, -2);
    }

    // ── Rounded button (dùng sprite tạo sẵn) ─────────────────────────────────
    private void MakeRoundedButton(Transform parent, string name, string label,
        Vector2 aMin, Vector2 aMax,
        Color bgColor, Color glowColor,
        UnityEngine.Events.UnityAction onClick)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        Fit(obj, aMin, aMax);

        // Sprite bo góc được tạo runtime
        Image bg = obj.AddComponent<Image>();
        bg.sprite = CreateRoundedSprite(200, 80, 18, bgColor);
        bg.type = Image.Type.Sliced;
        bg.color = Color.white;

        // Glow outline
        Shadow shadow = obj.AddComponent<Shadow>();
        shadow.effectColor = glowColor;
        shadow.effectDistance = new Vector2(0, -4);

        Button btn = obj.AddComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.normalColor = Color.white;
        cb.highlightedColor = new Color(1f, 1f, 1f, 0.80f);
        cb.pressedColor    = new Color(0.65f, 0.65f, 0.65f, 1f);
        cb.colorMultiplier = 1f;
        btn.colors = cb;
        btn.targetGraphic = bg;
        btn.onClick.AddListener(onClick);

        MakeText(obj.transform, "Label", label,
            new Vector2(0.04f, 0.08f), new Vector2(0.96f, 0.92f),
            Color.white, 45);
    }

    // Tạo texture rounded rect → sprite (không cần package ngoài)
    private Sprite CreateRoundedSprite(int w, int h, int radius, Color color)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;

        Color transparent = Color.clear;
        Color[] pixels = new Color[w * h];

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                pixels[y * w + x] = InsideRoundedRect(x, y, w, h, radius) ? color : transparent;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();

        int border = radius;
        return Sprite.Create(tex,
            new Rect(0, 0, w, h),
            new Vector2(0.5f, 0.5f),
            100f,
            0,
            SpriteMeshType.FullRect,
            new Vector4(border, border, border, border));
    }

    private bool InsideRoundedRect(int x, int y, int w, int h, int r)
    {
        // 4 góc tròn
        int cx = -1, cy = -1;
        if (x < r && y < r)           { cx = r;     cy = r; }
        else if (x > w - r - 1 && y < r)     { cx = w-r-1; cy = r; }
        else if (x < r && y > h - r - 1)     { cx = r;     cy = h-r-1; }
        else if (x > w - r - 1 && y > h - r - 1) { cx = w-r-1; cy = h-r-1; }

        if (cx >= 0)
        {
            float dx = x - cx, dy = y - cy;
            return dx * dx + dy * dy <= (r - 0.5f) * (r - 0.5f);
        }
        return true;
    }

    // ── Helpers ───────────────────────────────────────────────────────────────
    private void Fit(GameObject obj, Vector2 aMin, Vector2 aMax)
    {
        RectTransform rt = obj.GetComponent<RectTransform>();
        if (rt == null) rt = obj.AddComponent<RectTransform>();
        rt.anchorMin = aMin; rt.anchorMax = aMax;
        rt.sizeDelta = Vector2.zero; rt.anchoredPosition = Vector2.zero;
    }

    private Text MakeText(Transform parent, string name, string content,
        Vector2 aMin, Vector2 aMax, Color color, int maxSize,
        TextAnchor align = TextAnchor.MiddleCenter)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        Fit(obj, aMin, aMax);
        Text t = obj.AddComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.text = content; t.color = color; t.alignment = align;
        t.resizeTextForBestFit = true;
        t.resizeTextMinSize = 10; t.resizeTextMaxSize = maxSize;
        return t;
    }

    private void MakeTextOutlined(Transform parent, string name, string content,
        Vector2 aMin, Vector2 aMax, Color color, Color? outlineColor, int maxSize,
        TextAnchor align = TextAnchor.MiddleCenter)
    {
        Text t = MakeText(parent, name, content, aMin, aMax, color, maxSize, align);
        if (outlineColor.HasValue)
        {
            Outline ol = t.gameObject.AddComponent<Outline>();
            ol.effectColor = outlineColor.Value;
            ol.effectDistance = new Vector2(4, -4);
        }
    }

    private string FormatScore(int score)
    {
        if (score >= 1000) return (score / 1000f).ToString("0.##").Replace('.', ',') + "k";
        return score.ToString();
    }
}

public class UIRotatorLevelFailed : MonoBehaviour
{
    public float speed = 30f;
    void Update() { transform.Rotate(0, 0, speed * Time.deltaTime); }
}