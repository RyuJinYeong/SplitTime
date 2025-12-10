// RunManager.cs
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RunManager : MonoBehaviour
{
    public static RunManager Instance { get; private set; }

    [Header("Stage")]
    public string stageSceneName;        // 현재 스테이지 씬 이름
    public Transform spawnPointPrefab;
    public float stageTotalTime = 90f;
    public float remainingTime;

    [Header("Ghost / Player")]
    public GameObject playerPrefab;
    public GameObject ghostPrefab;

    public readonly List<Recording> recordings = new();
    public InputRecorder currentRecorder;

    bool _sceneReloading;
    public int totalDeaths;

    // 메뉴/로비로 인식할 씬들 (필요에 맞게 추가)
    [Header("Scene Names")]
    public List<string> menuScenes = new() {"MainMenu"};
    public string stageNamePrefix = "Stage Scene_"; // 스테이지 판별용 네이밍 규칙

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (string.IsNullOrEmpty(stageSceneName))
            stageSceneName = SceneManager.GetActiveScene().name;

        remainingTime = stageTotalTime;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        // 중복 구독 방지
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
            RequestSplitAndRespawn();

        if (currentRecorder != null && !_sceneReloading && IsStageScene(SceneManager.GetActiveScene()))
        {
            remainingTime -= Time.deltaTime;
            if (remainingTime <= 0f)
            {
                remainingTime = 0f;

                RestartWholeRun();                
            }
        }
    }

    // === 외부에서 메뉴로 나갈 때 호출하고 싶으면 이걸 써도 됨 ===
    public void ResetForMenu()
    {
        // 스테이지 진행 관련 상태 초기화
        recordings.Clear();
        currentRecorder = null;
        totalDeaths = 0;
        _sceneReloading = false;
        remainingTime = stageTotalTime;
    }

    public void RestartWholeRun()
    {
        recordings.Clear();
        remainingTime = stageTotalTime;
        currentRecorder = null;
        _sceneReloading = true;
        SceneManager.LoadScene(stageSceneName);
    }

    public void StartNewRun(float customTotalTime = -1f)
    {
        recordings.Clear();
        remainingTime = (customTotalTime > 0f) ? customTotalTime : stageTotalTime;
        _sceneReloading = true;
        SceneManager.LoadScene(stageSceneName);
    }

    public void FinishStage()
    {
        float used = stageTotalTime - Mathf.Max(0, remainingTime);
        int splits = recordings.Count + 1;
        SaveBest(used, splits);

        // 결과씬이 메뉴로 분류되어 있으면 OnSceneLoaded에서 자동 초기화됨
        SceneManager.LoadScene("Results");
    }

    void SaveBest(float used, int splits)
    {
        string keyT = $"{stageSceneName}_bestTime";
        string keyS = $"{stageSceneName}_bestSplits";
        float bestT = PlayerPrefs.GetFloat(keyT, float.MaxValue);
        int bestS = PlayerPrefs.GetInt(keyS, int.MaxValue);
        if (used < bestT) PlayerPrefs.SetFloat(keyT, used);
        if (splits < bestS) PlayerPrefs.SetInt(keyS, splits);
        PlayerPrefs.Save();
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

    // === 핵심: 씬 로드 시 "스테이지"만 스폰/기록, "메뉴"는 초기화 ===
    void OnSceneLoaded(Scene s, LoadSceneMode mode)
    {
        if (!IsStageScene(s))
        {
            // 메뉴/로비 씬에선 RunManager 상태 초기화만 하고 아무것도 스폰하지 않음
            Vector3 spawnPos1 = Vector3.zero;
            var spawn1 = GameObject.FindGameObjectWithTag("SpawnPoint");
            if (spawn1) spawnPos1 = spawn1.transform.position;

            var player1 = Instantiate(playerPrefab, spawnPos1, Quaternion.identity);
            ResetForMenu();

            return;
        }

        // 여기부터는 스테이지 씬
        Vector3 spawnPos = Vector3.zero;
        var spawn = GameObject.FindGameObjectWithTag("SpawnPoint");
        if (spawn) spawnPos = spawn.transform.position;

        foreach (var rec in recordings)
        {
            var go = Instantiate(ghostPrefab, spawnPos, Quaternion.identity);
            var rep = go.GetComponent<GhostReplayer>();
            rep.Play(rec);
            var death = go.GetComponent<PlayerDeath>(); if (death) death.enabled = false;
        }

        var player = Instantiate(playerPrefab, spawnPos, Quaternion.identity);
        currentRecorder = player.GetComponent<InputRecorder>();
        currentRecorder.Begin(stageElapsed: 0f);

        var cam = FindFirstObjectByType<CameraFollow2D>();
        if (cam) cam.target = player.transform;

        _sceneReloading = false;
    }

    bool IsStageScene(Scene s)
    {
        // 1) 메뉴 리스트에 포함되어 있으면 스테이지가 아님
        if (menuScenes.Contains(s.name)) return false;
        // 2) 이름 접두사로 스테이지 판정
        if (!string.IsNullOrEmpty(stageNamePrefix) && s.name.StartsWith(stageNamePrefix))
            return true;
        // 3) 그 외엔 현재 설정된 stageSceneName과 같을 때만 스테이지로 간주
        return s.name == stageSceneName;
    }
}
