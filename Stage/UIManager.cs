using System;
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

    [Header("Behavior")]
    [Tooltip("결과창이 열릴 때 게임을 일시정지할지 여부")]
    public bool pauseOnResults = true;

    // 내부에 저장해 두었다가 버튼 클릭 시 실행
    Action _onRetry;
    Action _onMenu;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // 최초 비활성
        if (resultsPanel) resultsPanel.SetActive(false);
        if (pausePanel) pausePanel.SetActive(false);

        // 안전하게 리스너 초기화
        if (retryButton)
        {
            retryButton.onClick.RemoveAllListeners();
            retryButton.onClick.AddListener(() =>
            {
                HideResults();
                _onRetry?.Invoke();
            });
        }

        if (menuButton)
        {
            menuButton.onClick.RemoveAllListeners();
            menuButton.onClick.AddListener(() =>
            {
                HideResults();
                _onMenu?.Invoke();
            });
        }
    }

    public void LoadNextStage_Simple()
    {
        if (RunManager.Instance == null) return;

        string cur = RunManager.Instance.stageSceneName;
        if (string.IsNullOrEmpty(cur)) return;

        // 맨 뒤 숫자를 추출
        // 예: "StageScene_3" → prefix="StageScene_", num=3
        int underscore = cur.LastIndexOf('_');
        if (underscore < 0 || underscore >= cur.Length - 1) return;

        string prefix = cur.Substring(0, underscore + 1);
        string numStr = cur.Substring(underscore + 1);

        if (!int.TryParse(numStr, out int num)) return;

        int nextNum = num + 1;
        string nextScene = prefix + nextNum;

        RunManager.Instance.stageSceneName = nextScene;

        Time.timeScale = 1f; // 결과창에서 멈춰있다면 풀어주기
        SceneManager.LoadScene(nextScene);

        HideResults();
        DefaultRetryAction();
    }

    public void ShowPause(bool on)
    {
        if (pausePanel) pausePanel.SetActive(on);
        Time.timeScale = on ? 0f : 1f;
    }

    public void ShowResults(ResultData data, Action onRetry = null, Action onMenu = null)
    {
        if (!resultsPanel) return;

        bool on = (data != null);
        if (!on)
        {
            HideResults();
            return;
        }

        // 다른 패널은 내려두고 결과만 노출
        if (pausePanel) pausePanel.SetActive(false);

        // 텍스트 구성
        if (resultsTitle) resultsTitle.text = string.IsNullOrEmpty(data.title)
            ? $"Stage {data.stageName} Clear!"
            : data.title;

        if (resultsBody)
        {
            var rm = RunManager.Instance;
            string timeLeft = (data.totalTimeLeft > 0 ? data.totalTimeLeft : (rm ? rm.remainingTime : 0f)).ToString("0.00");
            resultsBody.text =
                $"Stage : {data.stageName}\n" +
                $"Total Time Left : {timeLeft}s\n" +
                $"Splits : {data.splits}\n" +
                (data.currentRunTime > 0 ? $"Your Run Time : {data.currentRunTime:0.00}s\n" : "") +
                (string.IsNullOrEmpty(data.extra) ? "" : data.extra);
        }

        resultsPanel.SetActive(true);
        if (pauseOnResults) Time.timeScale = 0f;
    }

    public void HideResults()
    {
        if (resultsPanel) resultsPanel.SetActive(false);
        // 결과창 닫으면 시간 흐름 재개
        if (pauseOnResults) Time.timeScale = 1f;

        _onRetry = null;
        _onMenu = null;
    }

    // ===== 기본 버튼 동작 =====

    public void DefaultRetryAction()
    {
        hudPanel.SetActive(true);
        // “완전 재시작(기록/시간 리셋)” 기본 제공
        if (RunManager.Instance)
            RunManager.Instance.RestartWholeRun();
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        pausePanel.SetActive(false);
        HideResults();
    }

    [Tooltip("메인 메뉴 씬 이름(빌드 세팅 내 등록 필요)")]
    public string mainMenuSceneName = "MainMenu";

    public void DefaultMenuAction()
    {
        if (!string.IsNullOrEmpty(mainMenuSceneName))
        {
            Time.timeScale = 1f;
            hudPanel.SetActive(false);
            SceneManager.LoadScene(mainMenuSceneName);
        }
        else
        {
            // 메뉴 씬 이름이 비어 있으면 현재 씬을 그냥 새로고침
            Time.timeScale = 1f;
            SceneManager.LoadScene(0);
        }
    }
}

public class ResultData
{
    public string title;
    public string stageName;
    public float totalTimeLeft;
    public int splits;
    public float currentRunTime;
    public string extra;
}
