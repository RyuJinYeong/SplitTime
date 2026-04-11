using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RunManager : MonoBehaviour
{
    public static RunManager Instance { get; private set; }

    [Header("Stage")]
    public string stageSceneName;
    public Transform spawnPointPrefab;

    [Header("Ghost / Player")]
    public GameObject playerPrefab;
    public GameObject ghostPrefab;

    public readonly List<Recording> recordings = new();
    public InputRecorder currentRecorder;

    bool _sceneReloading;
    public int totalDeaths;

    [Header("Scene Names")]
    public List<string> menuScenes = new() { "MainMenu" };
    public string stageNamePrefix = "StageScene_";

    public float currentRunElapsed;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (string.IsNullOrEmpty(stageSceneName))
            stageSceneName = SceneManager.GetActiveScene().name;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
            RequestSplitAndRespawn();

        if (currentRecorder != null && !_sceneReloading && IsStageScene(SceneManager.GetActiveScene()))
        {
            currentRunElapsed += Time.deltaTime;
        }
    }

    public float GetCurrentRunnerElapsed()
    {
        return currentRunElapsed;
    }

    public int GetCurrentSplitCount()
    {
        return recordings.Count;
    }

    public void ResetForMenu()
    {
        recordings.Clear();
        currentRecorder = null;
        totalDeaths = 0;
        _sceneReloading = false;
        currentRunElapsed = 0f;
    }

    public void RestartWholeRun()
    {
        recordings.Clear();
        currentRecorder = null;
        currentRunElapsed = 0f;
        _sceneReloading = true;
        SceneManager.LoadScene(stageSceneName);
    }

    public void StartNewRun(float customTotalTime = -1f)
    {
        recordings.Clear();
        currentRecorder = null;
        currentRunElapsed = 0f;
        _sceneReloading = true;
        SceneManager.LoadScene(stageSceneName);
    }

    public void RequestSplitAndRespawn()
    {
        if (_sceneReloading) return;
        FinalizeCurrentRecording();
        ReloadStage();
    }

    public void NotifyPlayerDeath()
    {
        if (_sceneReloading) return;
        totalDeaths++;
        FinalizeCurrentRecording();
        ReloadStage();
    }

    void FinalizeCurrentRecording()
    {
        if (currentRecorder != null)
        {
            var rec = currentRecorder.DetachRecording();
            if (rec != null && rec.frames.Count > 0)
                recordings.Add(rec);
            currentRecorder = null;
        }
    }

    void ReloadStage()
    {
        _sceneReloading = true;
        SceneManager.LoadScene(stageSceneName);
    }

    void OnSceneLoaded(Scene s, LoadSceneMode mode)
    {
        if (!IsStageScene(s))
        {
            ResetForMenu();
            return;
        }

        stageSceneName = s.name;

        Vector3 spawnPos = Vector3.zero;
        var spawn = GameObject.FindGameObjectWithTag("SpawnPoint");
        if (spawn) spawnPos = spawn.transform.position;

        foreach (var rec in recordings)
        {
            var go = Instantiate(ghostPrefab, spawnPos, Quaternion.identity);
            var rep = go.GetComponent<GhostReplayer>();
            rep.Play(rec);

            var death = go.GetComponent<PlayerDeath>();
            if (death) death.enabled = false;
        }

        var player = Instantiate(playerPrefab, spawnPos, Quaternion.identity);
        currentRecorder = player.GetComponent<InputRecorder>();
        currentRecorder.Begin(stageElapsed: 0f);

        //currentRunElapsed = 0f;

        var cam = FindFirstObjectByType<CameraFollow2D>();
        if (cam) cam.target = player.transform;

        _sceneReloading = false;
    }

    bool IsStageScene(Scene s)
    {
        if (menuScenes.Contains(s.name)) return false;
        if (!string.IsNullOrEmpty(stageNamePrefix) && s.name.StartsWith(stageNamePrefix))
            return true;
        return s.name == stageSceneName;
    }
}