using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager>,IInitializable
{
    public static event Action<int> TopScoreChanged;

    public static LevelStartData LevelStartData { get; private set; }

    public static int BestScore
    {
        get { return PrefManager.GetInt(nameof(BestScore)); }
        set
        {
            if(value<BestScore)
                return;
            PrefManager.SetInt(nameof(BestScore), value);
            TopScoreChanged?.Invoke(value);
        }
    }

    public static int TotalScore
    {
        get { return PrefManager.GetInt(nameof(TotalScore), 0); }
        set { PrefManager.SetInt(nameof(TotalScore), value); }
    }

    public static int CurrentLevel
    {
        get
        {
            return PrefManager.GetInt(nameof(CurrentLevel), 1);
        }
        set
        {
            PrefManager.SetInt(nameof(CurrentLevel), value);
        }
    }

    public static int HighestUnlockedLevel
    {
        get
        {
            return PrefManager.GetInt(nameof(HighestUnlockedLevel), CurrentLevel);
        }
        set
        {
            PrefManager.SetInt(nameof(HighestUnlockedLevel), value);
        }
    }

    public static void LoadGame(LevelStartData data)
    {
        LevelStartData = data;
        LoadScene(Scene.Main.ToString());
    }

    // ReSharper disable once FlagArgument
    public static void LoadScene(string name, bool showFade = true, float waitTime = 0.2f)
    {
        var fadeEffectPanel = SharedUIManager.Instance != null ? SharedUIManager.FadeEffectPanel : null;
        if (showFade && fadeEffectPanel != null)
        {
            fadeEffectPanel.Show(completed: () =>
            {
                SceneManager.LoadScene(name);
                var targetTime = Time.time + waitTime;
                LateCall.Create(Instance.gameObject)
                    .Call(() => targetTime < Time.time, () => { fadeEffectPanel.Hide(); });
            });
        }
        else
        {
            SceneManager.LoadScene(name);
        }
    }

    public bool Initialized { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        Init();
    }

    public void Init()
    {
        if (Initialized)
        {
            return;
        }

        // Tự động bù điểm tích lũy: Trung bình màn N kiếm được tầm 55 * N điểm.
        // Vậy tổng điểm khi đứng ở màn M sẽ là tổng của 55 * 1 + 55 * 2 + ... + 55 * (M-1).
        // Công thức tính tổng: 55 * (M-1) * M / 2
        int expectedScore = 55 * (HighestUnlockedLevel - 1) * HighestUnlockedLevel / 2;

        // Nếu điểm bằng 0 (người cũ) HOẶC điểm đang bị dội lên quá ảo (như lúc nãy > 10000)
        if (TotalScore == 0 || TotalScore > HighestUnlockedLevel * 1000)
        {
            TotalScore = expectedScore;
        }

        Application.targetFrameRate = 60;
        Initialized = true;
    }
}


public enum Scene
{
    Main,
    Home,
    Splash,
    League
}

public struct LevelStartData
{
    public int StartScore { get; set; }
    public GameType GameType { get; set; }
    
}

public enum GameType
{
    New,ContinuesLevel
}