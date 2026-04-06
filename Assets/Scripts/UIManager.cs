using System;
using System.Collections;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField] private LevelPassPanel _levelPassPanel;
    [SerializeField] private LevelFailedPanel _levelFailedPanel;
    [SerializeField] private MenuPanel _menuPanel;
    [SerializeField] private PlayerSkinSelectionPanel _skinSelectionPanel;

    private LevelManager LevelManager => LevelManager.Instance;

    public PlayerSkinSelectionPanel SkinSelectionPanel => _skinSelectionPanel;

    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        LevelManager.LevelOver += LevelManagerOnLevelOver;
        LevelManager.LevelStarted += LevelManagerOnLevelStarted;
        LevelManager.LevelContinued += LevelManagerOnLevelContinued;
        if (LevelManager != null)
        {
            LevelManagerOnLevelStarted();
        }
    }

    private void OnDisable()
    {
        LevelManager.LevelOver -= LevelManagerOnLevelOver;
        LevelManager.LevelStarted -= LevelManagerOnLevelStarted;
        LevelManager.LevelContinued -= LevelManagerOnLevelContinued;
    }

    private void LevelManagerOnLevelContinued()
    {
        _levelFailedPanel.Hide();
    }

    private void LevelManagerOnLevelStarted()
    {
        _menuPanel.gameObject.SetActive(LevelManager.GameType == GameType.New);
    }

    private void LevelManagerOnLevelOver(bool won)
    {
        // Save Best Score before leaving
        if (GameManager.BestScore < LevelManager.Score)
        {
            GameManager.BestScore = LevelManager.Score;
        }

        if (won)
        {
            GameManager.TotalScore += LevelManager.Score;
            _levelPassPanel.Show();
        }
        else
        {
            // Capture màn hình ngay lúc chết rồi mới show panel
            StartCoroutine(CaptureAndShowFailPanel());
        }
    }

    private IEnumerator CaptureAndShowFailPanel()
    {
        // Đợi hết frame để render xong hình game ở trạng thái dừng
        yield return new WaitForEndOfFrame();

        Texture2D screenshot = ScreenCapture.CaptureScreenshotAsTexture();
        float progress = LevelManager != null ? LevelManager.Progress : 0f;

        _levelFailedPanel.ShowWithData(screenshot, progress);
    }
}