using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    public GameObject MainMenuPanel;
    public GameObject StagePanel;

    [Header("Main Buttons")]
    public Button SelectStageButton;
    public Button ExitButton;

    [Header("Stage Scene Naming")]
    [Tooltip("씬 이름 접두사: 결과는 Prefix + (index + Offset)")]
    public string stageScenePrefix = "Stage Scene_";
    [Tooltip("1부터 번호를 매기려면 1, 0부터면 0")]
    public int stageIndexOffset = 1;
    [Tooltip("StagePanel의 '직계 자식'만 버튼으로 취급")]
    public bool useDirectChildrenOnly = true;

    void Awake()
    {
        // 메인 메뉴 버튼 바인딩
        if (SelectStageButton) SelectStageButton.onClick.AddListener(StagePanelOpen);
        if (ExitButton) ExitButton.onClick.AddListener(ExitGame);

        // 시작 상태 정리(원하는 초기 UI 상태에 맞게)
        if (MainMenuPanel) MainMenuPanel.SetActive(true);
        if (StagePanel) StagePanel.SetActive(false);

        // 스테이지 버튼들 자동 바인딩
        WireStageButtons();
    }

    void Update()
    {
        // StagePanel 열려있을 때 ESC로 뒤로
        if (StagePanel && StagePanel.activeSelf && Input.GetKeyDown(KeyCode.Escape))
        {
            StagePanel.SetActive(false);
            if (MainMenuPanel) MainMenuPanel.SetActive(true);
        }
    }

    public void StagePanelOpen()
    {
        if (MainMenuPanel) MainMenuPanel.SetActive(false);
        if (StagePanel) StagePanel.SetActive(true);
    }

    public void ExitGame()
    {
        Application.Quit();
    }

    // ====== 핵심: StagePanel 자식 버튼 → 씬 로드 바인딩 ======
    void WireStageButtons()
    {
        if (!StagePanel) return;

        // 1) 직계 자식만 버튼으로 취급
        if (useDirectChildrenOnly)
        {
            int buttonOrder = 0; // 버튼만 센 인덱스(중간에 다른 오브젝트가 있어도 깔끔)
            for (int i = 0; i < StagePanel.transform.childCount; i++)
            {
                var child = StagePanel.transform.GetChild(i);
                var btn = child.GetComponent<Button>();
                if (!btn) continue;

                int stageNumber = buttonOrder + stageIndexOffset; // 1-based 등
                string sceneName = stageScenePrefix + stageNumber;

                // 캡처 주의(지역 변수로 복사)
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() => LoadStage(sceneName));
                buttonOrder++;
            }
        }
        // 2) 패널 하위(손자 포함) 전부에서 버튼 모으기
        else
        {
            var buttons = StagePanel.GetComponentsInChildren<Button>(true);
            for (int i = 0; i < buttons.Length; i++)
            {
                var btn = buttons[i];
                int stageNumber = i + stageIndexOffset;
                string sceneName = stageScenePrefix + stageNumber;

                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() => LoadStage(sceneName));
            }
        }
    }

    void LoadStage(string sceneName)
    {
        UIManager.Instance.hudPanel.SetActive(true);
        RunManager.Instance.stageSceneName = sceneName;

        // (File > Build Settings > Scenes In Build)
        SceneManager.LoadScene(sceneName);
    }
}
