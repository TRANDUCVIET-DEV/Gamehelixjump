using System;
using UnityEngine;
using UnityEngine.UI;

public class LevelPassPanel : ShowHidable{

    private LevelManager LevelManager=>LevelManager.Instance;

    [Header("--- ẢNH SCOREBOARD MỚI TỪ SẾP ---")]
    [SerializeField] private Sprite _bgImage;
    [SerializeField] private Sprite _totalScoreBoxImage;
    [SerializeField] private Sprite _diamondBadgeImage;
    [SerializeField] private Sprite _bannerWorldImage;
    [SerializeField] private Sprite _youRowBgImage;
    [SerializeField] private Sprite _rewardImage; // Khay cho Rương Kim Cương

    [SerializeField] private Text _text;

    public override void Show(bool animate = true, Action completed = null)
    {
        EnsureFakeScoreboardSceneExists();
        base.Show(animate, completed);
    }

    private void EnsureFakeScoreboardSceneExists()
    {
        Transform sceneTrans = transform.Find("FakeScoreboardScene");
        if (sceneTrans != null) Destroy(sceneTrans.gameObject); // Rebuild fresh

        GameObject fakeScene = new GameObject("FakeScoreboardScene");
        fakeScene.transform.SetParent(this.transform, false);
        fakeScene.transform.SetAsLastSibling(); 
        RectTransform rtScene = fakeScene.AddComponent<RectTransform>();
        rtScene.anchorMin = Vector2.zero; rtScene.anchorMax = Vector2.one;
        rtScene.sizeDelta = Vector2.zero; rtScene.anchoredPosition = Vector2.zero;

        Image bgScene = fakeScene.AddComponent<Image>();
        if (_bgImage != null) { 
            bgScene.sprite = _bgImage; 
        } else { 
            bgScene.color = new Color(0.05f, 0.08f, 0.15f, 1f); // Xanh Hoàng Gia Sẫm
            
            // Render Rotating Rays
            GameObject raysRoot = new GameObject("RaysRoot");
            raysRoot.transform.SetParent(fakeScene.transform, false);
            RectTransform rtRays = raysRoot.AddComponent<RectTransform>();
            rtRays.anchorMin = new Vector2(0.5f, 0.5f); rtRays.anchorMax = new Vector2(0.5f, 0.5f);
            rtRays.anchoredPosition = new Vector2(0, -100);
            raysRoot.AddComponent<UIRotatorLevelPass>().speed = 30f;

            for (int i = 0; i < 12; i++) {
                GameObject ray = new GameObject("Ray" + i);
                ray.transform.SetParent(raysRoot.transform, false);
                RectTransform rtR = ray.AddComponent<RectTransform>();
                rtR.sizeDelta = new Vector2(100, 2000);
                rtR.anchoredPosition = Vector2.zero;
                rtR.pivot = new Vector2(0.5f, 0f);
                ray.transform.localEulerAngles = new Vector3(0, 0, i * 30f);
                Image imgRay = ray.AddComponent<Image>();
                imgRay.color = new Color(0.2f, 0.8f, 1f, 0.05f); // Kim Cương Lấp Lánh
            }
        }
        
        Button btnOverlay = fakeScene.AddComponent<Button>();
        btnOverlay.onClick.AddListener(() => {
            GameManager.CurrentLevel = LevelManager.Level + 1; // Increment level on pass!
            if (GameManager.CurrentLevel > GameManager.HighestUnlockedLevel) {
                GameManager.HighestUnlockedLevel = GameManager.CurrentLevel;
            }
            GameManager.LoadScene(Scene.League.ToString());
        });

        // X Button instruction text
        CreateTextElement(fakeScene.transform, "TapToCont", "TAP ANYWHERE TO CONTINUE", new Vector2(0f, 0.05f), new Vector2(1f, 0.1f), new Color(1,1,1,0.5f), true, 40);

        // Top Header Dark Shape or Image Box
        GameObject header = new GameObject("Header");
        header.transform.SetParent(fakeScene.transform, false);
        RectTransform rtHead = header.AddComponent<RectTransform>();
        rtHead.anchorMin = new Vector2(0f, 0.78f); rtHead.anchorMax = new Vector2(1f, 1f);
        rtHead.sizeDelta = Vector2.zero; rtHead.anchoredPosition = Vector2.zero;
        
        if (_totalScoreBoxImage == null) {
            Image imgHead = header.AddComponent<Image>();
            imgHead.color = new Color(0.08f, 0.1f, 0.18f, 1f);
            CreateBeautifulBox(header.transform, "TotalBox", "TOTAL SCORE", FormatScore(GameManager.TotalScore), new Vector2(0.5f, 0.5f), new Vector2(550, 270));
        } else {
            // Tắt nền tối, chỉ dùng hộp vuông ảnh của user
            GameObject box = new GameObject("TotalBox");
            box.transform.SetParent(header.transform, false);
            RectTransform rtBox = box.AddComponent<RectTransform>();
            rtBox.anchorMin = new Vector2(0.05f, 0.1f); rtBox.anchorMax = new Vector2(0.95f, 0.9f);
            rtBox.sizeDelta = Vector2.zero; rtBox.anchoredPosition = Vector2.zero;
            Image bg = box.AddComponent<Image>();
            bg.sprite = _totalScoreBoxImage;
            bg.preserveAspect = true;
            
            // Chèn số thực tế đè lên
            CreateTextElement(box.transform, "ValTxt", FormatScore(GameManager.TotalScore), new Vector2(0f, 0f), new Vector2(1f, 0.6f), Color.white, true, 100);
        }

        // Diamond Badge Area
        if (_diamondBadgeImage != null) {
            // Render Cúp bên trái
            GameObject diamond = new GameObject("DiamondCupImg");
            diamond.transform.SetParent(fakeScene.transform, false);
            RectTransform rtDia = diamond.AddComponent<RectTransform>();
            rtDia.anchorMin = new Vector2(0.15f, 0.63f); rtDia.anchorMax = new Vector2(0.35f, 0.78f);
            rtDia.sizeDelta = Vector2.zero; rtDia.anchoredPosition = Vector2.zero;
            Image imgDia = diamond.AddComponent<Image>();
            imgDia.sprite = _diamondBadgeImage;
            imgDia.preserveAspect = true;

            // Render Text bên phải
            CreateTextElement(fakeScene.transform, "DiamondTxt", "DIAMOND", new Vector2(0.38f, 0.68f), new Vector2(0.95f, 0.78f), new Color(0.1f, 0.9f, 1f, 1f), true, 110, TextAnchor.MiddleLeft, new Color(0,0.5f,1f,0.6f));
            CreateTextElement(fakeScene.transform, "LeagueTxt", "LEAGUE 💎", new Vector2(0.38f, 0.63f), new Vector2(0.95f, 0.68f), Color.white, true, 55, TextAnchor.MiddleLeft, new Color(0,0,0,0.8f));
        } else {
            // Fallback Vector Diamond Text Centered
            CreateTextElement(fakeScene.transform, "DiamondTxt", "💎 DIAMOND 💎", new Vector2(0, 0.68f), new Vector2(1, 0.78f), new Color(0.1f, 0.9f, 1f, 1f), true, 110, TextAnchor.MiddleCenter, new Color(0,0.5f,1f,0.6f));
            CreateTextElement(fakeScene.transform, "LeagueTxt", "LEAGUE 💎", new Vector2(0, 0.63f), new Vector2(1, 0.68f), Color.white, true, 55, TextAnchor.MiddleCenter, new Color(0,0,0,0.8f));
        }

        // BANNER "WORLD LEADERBOARD"
        GameObject banner = new GameObject("Banner");
        banner.transform.SetParent(fakeScene.transform, false);
        RectTransform rtBan = banner.AddComponent<RectTransform>();
        rtBan.anchorMin = new Vector2(0f, 0.55f); rtBan.anchorMax = new Vector2(1f, 0.61f);
        rtBan.sizeDelta = Vector2.zero; rtBan.anchoredPosition = Vector2.zero;
        Image imgBan = banner.AddComponent<Image>();
        if (_bannerWorldImage != null) {
            imgBan.sprite = _bannerWorldImage;
            imgBan.preserveAspect = true;
        } else {
            imgBan.color = new Color(0.2f, 0.4f, 0.8f, 1f); // Xanh đại dương chìm
            CreateTextElement(banner.transform, "BannerTxt", "WORLD LEADERBOARD", new Vector2(0,0), new Vector2(1,1), Color.white, true, 60, TextAnchor.MiddleCenter, new Color(0,0,0,0.5f));
        }

        // "YOU" ROW!
        CreateYouRow(fakeScene.transform);
        
        // Hide native generic texts so they don't leak out
        if (_text != null) _text.gameObject.SetActive(false);

        // HIỂN THỊ RƯƠNG QUÀ / HÌNH ẢNH DƯỚI KHỐI YOU
        if (_rewardImage != null) {
            GameObject rewardObj = new GameObject("RewardImg");
            rewardObj.transform.SetParent(fakeScene.transform, false);
            RectTransform rtRew = rewardObj.AddComponent<RectTransform>();
            // Nằm từ Y: 0.12 đến 0.38 (Ngay dưới khối YOU và trên chữ Tap To Continue)
            rtRew.anchorMin = new Vector2(0.2f, 0.12f); rtRew.anchorMax = new Vector2(0.8f, 0.38f);
            rtRew.sizeDelta = Vector2.zero; rtRew.anchoredPosition = Vector2.zero;
            Image imgRew = rewardObj.AddComponent<Image>();
            imgRew.sprite = _rewardImage;
            imgRew.preserveAspect = true;
        }
    }

    private void CreateYouRow(Transform parent)
    {
        GameObject row = new GameObject("YouRow");
        row.transform.SetParent(parent, false);
        RectTransform rtRow = row.AddComponent<RectTransform>();
        rtRow.anchorMin = new Vector2(0.05f, 0.4f); rtRow.anchorMax = new Vector2(0.95f, 0.52f);
        rtRow.sizeDelta = Vector2.zero; rtRow.anchoredPosition = Vector2.zero;
        Image imgRow = row.AddComponent<Image>();
        
        if (_youRowBgImage != null) {
            imgRow.sprite = _youRowBgImage;
            imgRow.preserveAspect = true;
        } else {
            imgRow.color = new Color(0.1f, 0.6f, 0.8f, 1f); // Cyan cực mạnh và sang
            Outline ol = row.AddComponent<Outline>();
            ol.effectColor = new Color(0.6f, 1f, 1f, 0.5f);
            ol.effectDistance = new Vector2(4, -4);
        }

        CreateTextElement(row.transform, "Rank", "#1", new Vector2(0.04f, 0), new Vector2(0.2f, 1), Color.white, true, 80, TextAnchor.MiddleCenter, new Color(0,0,0,0.4f));
        CreateTextElement(row.transform, "Ava", "👤", new Vector2(0.2f, 0), new Vector2(0.4f, 1), Color.white, true, 130);
        CreateTextElement(row.transform, "Name", "YOU", new Vector2(0.42f, 0), new Vector2(0.6f, 1), Color.yellow, true, 65, TextAnchor.MiddleLeft, new Color(0,0,0,0.4f));
        CreateTextElement(row.transform, "Score", FormatScore(GameManager.TotalScore), new Vector2(0.65f, 0), new Vector2(0.95f, 1), Color.white, true, 75, TextAnchor.MiddleRight, new Color(0,0,0,0.4f));
    }

    private Text CreateTextElement(Transform parent, string name, string text, Vector2 aMin, Vector2 aMax, Color col, bool bestFit, int maxSize, TextAnchor align = TextAnchor.MiddleCenter, Color? outlineColor = null)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.AddComponent<RectTransform>();
        rt.anchorMin = aMin; rt.anchorMax = aMax;
        rt.sizeDelta = Vector2.zero; rt.anchoredPosition = Vector2.zero;
        Text t = obj.AddComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.text = text; t.color = col; t.alignment = align;
        t.resizeTextForBestFit = bestFit; t.resizeTextMinSize = 10; t.resizeTextMaxSize = maxSize;
        if (!bestFit) t.fontSize = maxSize;

        if (outlineColor.HasValue) {
            Outline outline = obj.AddComponent<Outline>();
            outline.effectColor = outlineColor.Value;
            outline.effectDistance = new Vector2(3, -3);
        }

        return t;
    }

    private string FormatScore(int score)
    {
        if (score >= 1000) return (score / 1000f).ToString("0.##").Replace('.', ',') + "k";
        return score.ToString();
    }

    private void CreateBeautifulBox(Transform parent, string boxName, string titleStr, string valueStr, Vector2 anchorCenter, Vector2 sizeDelta)
    {
        GameObject box = new GameObject(boxName);
        box.transform.SetParent(parent, false);
        RectTransform rtBox = box.AddComponent<RectTransform>();
        rtBox.anchorMin = anchorCenter;
        rtBox.anchorMax = anchorCenter;
        rtBox.pivot = new Vector2(0.5f, 0.5f);
        rtBox.sizeDelta = sizeDelta;
        rtBox.anchoredPosition = Vector2.zero;

        Image bg = box.AddComponent<Image>();
        bg.color = new Color(0.12f, 0.15f, 0.28f, 1f); 

        int thick = 6; 
        CreateLine(box.transform, "T", new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, thick), new Vector2(0, -thick/2f));
        CreateLine(box.transform, "B", new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, thick), new Vector2(0, thick/2f));
        CreateLine(box.transform, "L", new Vector2(0, 0), new Vector2(0, 1), new Vector2(thick, 0), new Vector2(thick/2f, 0));
        CreateLine(box.transform, "R", new Vector2(1, 0), new Vector2(1, 1), new Vector2(thick, 0), new Vector2(-thick/2f, 0));

        GameObject txtTitle = new GameObject("TitleTxt");
        txtTitle.transform.SetParent(box.transform, false);
        RectTransform rtTitle = txtTitle.AddComponent<RectTransform>();
        rtTitle.anchorMin = new Vector2(0f, 0.6f); rtTitle.anchorMax = new Vector2(1f, 1f);
        rtTitle.offsetMin = new Vector2(20, 0); rtTitle.offsetMax = new Vector2(-20, -20);
        Text tTitle = txtTitle.AddComponent<Text>();
        tTitle.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        tTitle.alignment = TextAnchor.MiddleCenter;
        tTitle.color = new Color(0.9f, 0.9f, 0.9f, 1f);
        tTitle.resizeTextForBestFit = true;
        tTitle.resizeTextMinSize = 10;
        tTitle.resizeTextMaxSize = 45;
        tTitle.text = titleStr;

        GameObject txtVal = new GameObject("ValTxt");
        txtVal.transform.SetParent(box.transform, false);
        RectTransform rtVal = txtVal.AddComponent<RectTransform>();
        rtVal.anchorMin = new Vector2(0f, 0f); rtVal.anchorMax = new Vector2(1f, 0.6f);
        rtVal.offsetMin = new Vector2(20, 20); rtVal.offsetMax = new Vector2(-20, 0);
        Text tVal = txtVal.AddComponent<Text>();
        tVal.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        tVal.alignment = TextAnchor.MiddleCenter;
        tVal.color = Color.white;
        tVal.resizeTextForBestFit = true;
        tVal.resizeTextMinSize = 10;
        tVal.resizeTextMaxSize = 100;
        tVal.text = valueStr;
    }

    private void CreateLine(Transform parent, string name, Vector2 aMin, Vector2 aMax, Vector2 sizeDelta, Vector2 anchoredPos)
    {
        GameObject line = new GameObject(name);
        line.transform.SetParent(parent, false);
        RectTransform rt = line.AddComponent<RectTransform>();
        rt.anchorMin = aMin; rt.anchorMax = aMax;
        rt.sizeDelta = sizeDelta;
        rt.anchoredPosition = anchoredPos;
        Image img = line.AddComponent<Image>();
        img.color = new Color(0.2f, 0.8f, 1f, 1f); // Bóng Viền Xanh Ngọc Kim Cương
    }
}

public class UIRotatorLevelPass : MonoBehaviour
{
    public float speed = 30f;
    void Update() {
        transform.Rotate(0, 0, speed * Time.deltaTime);
    }
}