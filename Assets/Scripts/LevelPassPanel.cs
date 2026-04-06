using System;
using UnityEngine;
using UnityEngine.UI;

public class LevelPassPanel : ShowHidable{

    private LevelManager LevelManager=>LevelManager.Instance;

    [SerializeField] private Text _text;

    public override void Show(bool animate = true, Action completed = null)
    {
        _text.text = $"Level {LevelManager.Level} Passed";
        EnsureButtonsExist();
        base.Show(animate, completed);
    }

    private void EnsureButtonsExist()
    {
        if (transform.Find("AutoNextBtn") != null) return; // Đã tạo rồi thì thôi

        // -------- NÚT NEXT LEVEL --------
        GameObject btnNext = new GameObject("AutoNextBtn");
        btnNext.transform.SetParent(this.transform, false);
        RectTransform rtNext = btnNext.AddComponent<RectTransform>();
        rtNext.anchorMin = new Vector2(0.5f, 0f); rtNext.anchorMax = new Vector2(0.5f, 0f);
        rtNext.sizeDelta = new Vector2(400, 120);
        rtNext.anchoredPosition = new Vector2(0, 450); // Nằm trên
        Image imgNext = btnNext.AddComponent<Image>(); imgNext.color = new Color(0.2f, 0.8f, 0.2f); // Xanh lá
        Button bNext = btnNext.AddComponent<Button>(); bNext.onClick.AddListener(OnClickNext);

        GameObject txtNext = new GameObject("Text"); txtNext.transform.SetParent(btnNext.transform, false);
        RectTransform rtTxtNext = txtNext.AddComponent<RectTransform>(); rtTxtNext.anchorMin = Vector2.zero; rtTxtNext.anchorMax = Vector2.one; rtTxtNext.sizeDelta = Vector2.zero;
        Text tNext = txtNext.AddComponent<Text>(); tNext.text = "NEXT LEVEL"; tNext.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); tNext.fontSize = 60; tNext.alignment = TextAnchor.MiddleCenter; tNext.color = Color.white;

        // -------- NÚT VỀ HOME --------
        GameObject btnHome = new GameObject("AutoHomeBtn");
        btnHome.transform.SetParent(this.transform, false);
        RectTransform rtHome = btnHome.AddComponent<RectTransform>();
        rtHome.anchorMin = new Vector2(0.5f, 0f); rtHome.anchorMax = new Vector2(0.5f, 0f);
        rtHome.sizeDelta = new Vector2(400, 120);
        rtHome.anchoredPosition = new Vector2(0, 300); // Nằm dưới Next
        Image imgHome = btnHome.AddComponent<Image>(); imgHome.color = new Color(1f, 0.5f, 0f); // Cam
        Button bHome = btnHome.AddComponent<Button>(); bHome.onClick.AddListener(OnClickHome);

        GameObject txtHome = new GameObject("Text"); txtHome.transform.SetParent(btnHome.transform, false);
        RectTransform rtTxtHome = txtHome.AddComponent<RectTransform>(); rtTxtHome.anchorMin = Vector2.zero; rtTxtHome.anchorMax = Vector2.one; rtTxtHome.sizeDelta = Vector2.zero;
        Text tHome = txtHome.AddComponent<Text>(); tHome.text = "HOME SCREEN"; tHome.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); tHome.fontSize = 60; tHome.alignment = TextAnchor.MiddleCenter; tHome.color = Color.white;
    }

    public void OnClickNext()
    {
        GameManager.CurrentLevel = LevelManager.Level + 1;
        GameManager.LoadGame(new LevelStartData() { GameType = GameType.New });
    }

    public void OnClickLeague()
    {
        GameManager.LoadScene("League");
    }

    public void OnClickHome()
    {
        GameManager.LoadScene("Home");
    }
}