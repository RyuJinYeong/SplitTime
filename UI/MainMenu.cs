using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject stagePanel;
    public GameObject overallRecordPanel;

    [Header("Buttons")]
    public Button selectStageButton;
    public Button exitButton;
    public Button overallRecordButton;
    public Button overallRecordCloseButton;

    [Header("Overall Record UI")]
    public TextMeshProUGUI overallRecordText;

    [Header("Stage Select")]
    public StageSelectPanelController stageSelectPanelController;

    void Awake()
    {
        if (selectStageButton)
        {
            selectStageButton.onClick.RemoveAllListeners();
            selectStageButton.onClick.AddListener(OpenStagePanel);
        }

        if (exitButton)
        {
            exitButton.onClick.RemoveAllListeners();
            exitButton.onClick.AddListener(ExitGame);
        }

        if (overallRecordButton)
        {
            overallRecordButton.onClick.RemoveAllListeners();
            overallRecordButton.onClick.AddListener(OpenOverallRecord);
        }

        if (overallRecordCloseButton)
        {
            overallRecordCloseButton.onClick.RemoveAllListeners();
            overallRecordCloseButton.onClick.AddListener(CloseOverallRecord);
        }

        if (mainMenuPanel) mainMenuPanel.SetActive(true);
        if (stagePanel) stagePanel.SetActive(false);
        if (overallRecordPanel) overallRecordPanel.SetActive(false);

        if (stageSelectPanelController)
            stageSelectPanelController.BuildStageButtons();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (overallRecordPanel && overallRecordPanel.activeSelf)
            {
                CloseOverallRecord();
                return;
            }

            if (stagePanel && stagePanel.activeSelf)
            {
                CloseStagePanel();
                return;
            }
        }
    }

    public void OpenStagePanel()
    {
        if (mainMenuPanel) mainMenuPanel.SetActive(false);
        if (stagePanel) stagePanel.SetActive(true);
        if (overallRecordPanel) overallRecordPanel.SetActive(false);

        if (stageSelectPanelController)
            stageSelectPanelController.BuildStageButtons();
    }

    public void CloseStagePanel()
    {
        if (stagePanel) stagePanel.SetActive(false);
        if (mainMenuPanel) mainMenuPanel.SetActive(true);
    }

    public void OpenOverallRecord()
    {
        if (!overallRecordPanel || !overallRecordText) return;

        var summary = SaveDataManager.GetOverallSummary();

        overallRecordText.text =
            $"전체 기록\n\n" +
            $"클리어한 스테이지 수 : {summary.clearedStageCount}/{summary.totalStageCount}\n" +
            $"획득한 별 수 : {summary.totalStars}/{summary.maxStars}\n" +
            $"총 클리어 타임 : {summary.totalBestTime:0.00}초\n" +
            $"총 분할 횟수 : {summary.totalBestSplits}";

        if (mainMenuPanel) mainMenuPanel.SetActive(false);
        if (stagePanel) stagePanel.SetActive(false);
        overallRecordPanel.SetActive(true);
    }

    public void CloseOverallRecord()
    {
        if (overallRecordPanel) overallRecordPanel.SetActive(false);
        if (mainMenuPanel) mainMenuPanel.SetActive(true);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}