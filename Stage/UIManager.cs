using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Panels")]
    public GameObject pausePanel;
    public GameObject resultsPanel;
    public GameObject hudPanel;

    [Header("Results UI")]
    public TextMeshProUGUI resultsTitle;
    public TextMeshProUGUI resultsBody;
    public Button retryButton;
    public Button menuButton;
    public Button nextStageButton;

    [Header("Result Stars")]
    public Image resultStar1;
    public Image resultStar2;
    public Image resultStar3;
    public Sprite emptyStarSprite;
    public Sprite filledStarSprite;

    [Header("Pause Info")]
    public TextMeshProUGUI pauseInfoText;

    [Header("Scene Settings")]
    public string mainMenuSceneName = "MainMenu";

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
        HideAllPanels();
    }

    void OnDestroy()
    {
        if (Instance == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        HideAllPanels();

        if (hudPanel)
            hudPanel.SetActive(scene.name != mainMenuSceneName);

        Time.timeScale = 1f;
    }

    void HideAllPanels()
    {
        if (pausePanel) pausePanel.SetActive(false);
        if (resultsPanel) resultsPanel.SetActive(false);
    }

    // =========================
    // Pause
    // =========================
    public void RefreshPauseInfo()
    {
        if (!pauseInfoText) return;

        var stageSettings = FindFirstObjectByType<StageClearSettings>();
        if (!stageSettings)
        {
            pauseInfoText.text = "";
            return;
        }

        pauseInfoText.text =
            $"{stageSettings.displayName}\n" +
            $"별 획득 조건\n" +
            $"스테이지 클리어\n" +
            $"{stageSettings.timeStarSeconds:0.0}초 이내 클리어\n" +
            $"분할 {stageSettings.splitStarMax}회 이하로 클리어";
    }

    // =========================
    // Results
    // =========================
    public void ShowResults(ResultData data)
    {
        if (!resultsPanel || data == null) return;

        if (pausePanel) pausePanel.SetActive(false);
        if (hudPanel) hudPanel.SetActive(false);

        if (resultsTitle)
            resultsTitle.text = string.IsNullOrEmpty(data.title) ? "STAGE CLEAR!" : data.title;

        if (resultsBody)
        {
            resultsBody.text =
                $"RUN TIME : {data.currentRunTime:0.00}s\n" +
                $"SPLITS : {data.splits}";
        }

        SetResultStars(data.starCount);

        if (retryButton)
        {
            retryButton.onClick.RemoveAllListeners();
            retryButton.onClick.AddListener(DefaultRetryAction);
        }

        if (menuButton)
        {
            menuButton.onClick.RemoveAllListeners();
            menuButton.onClick.AddListener(DefaultMenuAction);
        }

        if (nextStageButton)
        {
            nextStageButton.onClick.RemoveAllListeners();
            nextStageButton.onClick.AddListener(LoadNextStage_Simple);
        }

        resultsPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void HideResults()
    {
        if (resultsPanel)
            resultsPanel.SetActive(false);

        if (hudPanel && SceneManager.GetActiveScene().name != mainMenuSceneName)
            hudPanel.SetActive(true);

        Time.timeScale = 1f;
    }

    void SetResultStars(int starCount)
    {
        SetStarImage(resultStar1, starCount >= 1);
        SetStarImage(resultStar2, starCount >= 2);
        SetStarImage(resultStar3, starCount >= 3);
    }

    void SetStarImage(Image img, bool filled)
    {
        if (!img) return;
        if (!filledStarSprite || !emptyStarSprite) return;

        img.sprite = filled ? filledStarSprite : emptyStarSprite;
    }

    // =========================
    // Button Actions
    // =========================
    public void DefaultRetryAction()
    {
        HideResults();

        if (RunManager.Instance)
            RunManager.Instance.RestartWholeRun();
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void DefaultMenuAction()
    {
        HideResults();
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void LoadNextStage_Simple()
    {
        string nextScene = GetNextStageSceneName();
        if (string.IsNullOrEmpty(nextScene)) return;
        if (!Application.CanStreamedLevelBeLoaded(nextScene)) return;

        HideResults();

        if (RunManager.Instance)
        {
            RunManager.Instance.stageSceneName = nextScene;
            RunManager.Instance.RestartWholeRun();
        }

        SceneManager.LoadScene(nextScene);
    }

    string GetNextStageSceneName()
    {
        if (RunManager.Instance == null) return null;

        string cur = RunManager.Instance.stageSceneName;
        if (string.IsNullOrEmpty(cur)) return null;

        int underscore = cur.LastIndexOf('_');
        if (underscore < 0 || underscore >= cur.Length - 1) return null;

        string prefix = cur.Substring(0, underscore + 1);
        string numStr = cur.Substring(underscore + 1);

        if (!int.TryParse(numStr, out int num)) return null;

        return prefix + (num + 1);
    }
}

public class ResultData
{
    public string title;
    public string stageName;
    public int splits;
    public float currentRunTime;
    public int starCount;
}