using UnityEngine;
public class PauseController : MonoBehaviour
{
    public GameObject pausePanel;
    bool paused;
    void Update()
    {
        if(RunManager.Instance.stageSceneName != "MainMenu")
            if (Input.GetKeyDown(KeyCode.Escape)) 
                Toggle();
    }
    public void Toggle()
    {
        paused = !paused;
        Time.timeScale = paused ? 0f : 1f;
        if (pausePanel) pausePanel.SetActive(paused);
    }
    public void Retry() { Time.timeScale = 1f; RunManager.Instance.StartNewRun(); }
    public void StageSelect() { Time.timeScale = 1f; UnityEngine.SceneManagement.SceneManager.LoadScene("StageSelect"); }
}
