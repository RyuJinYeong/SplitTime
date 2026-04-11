using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseController : MonoBehaviour
{
    public GameObject pausePanel;
    bool paused;

    void Update()
    {
        // 현재 씬이 MainMenu면 작동 안 함
        if (SceneManager.GetActiveScene().name == "MainMenu")
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
            Toggle();
    }

    public void Toggle()
    {
        paused = !paused;
        Time.timeScale = paused ? 0f : 1f;

        if (pausePanel)
            pausePanel.SetActive(paused);

        // 퍼즈 열릴 때 조건 갱신
        if (paused && UIManager.Instance != null)
            UIManager.Instance.RefreshPauseInfo();
    }

    public void Retry()
    {
        paused = false;
        Time.timeScale = 1f;
        RunManager.Instance.StartNewRun();
    }

    public void StageSelect()
    {
        paused = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}