using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameFlow : MonoBehaviour
{
    public static GameFlow Instance { get; private set; }

    [Header("Clear")]
    public float clearFreezeTime = 0.6f;   // 클리어 연출 대기
    public bool autoLoadNextScene = true;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void OnGoalReached(GameObject player)
    {
        StartCoroutine(ClearRoutine(player));
    }
    IEnumerator ClearRoutine(GameObject player)
    {
        // 입력/물리 정지
        var move = player.GetComponent<PlayerMovement>();
        if (move) move.SetControlEnabled(false);

        var rb = player.GetComponent<Rigidbody2D>();
        var col = player.GetComponent<Collider2D>();
        if (rb) { rb.bodyType = RigidbodyType2D.Kinematic; rb.linearVelocity = Vector2.zero; }
        if (col) col.enabled = false;

        var rm = RunManager.Instance;
        var data = new ResultData
        {
            title = "Stage Clear!",
            stageName = rm ? rm.stageSceneName : SceneManager.GetActiveScene().name,
            totalTimeLeft = rm ? rm.remainingTime : 0f,
            splits = rm ? rm.recordings.Count : 0,
            currentRunTime = 0f,
            extra = "Nice run!"
        };

        // === 결과창 표시 + 버튼 콜백 지정 ===
        UIManager.Instance.ShowResults(
            data,
            onRetry: () =>
            {
                // 기록 유지 재시작(유령과 함께 다시)
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            },
            onMenu: null // null이면 UIManager의 기본 메뉴 동작(메인 메뉴 씬 로드)
        );

        // 결과창이 게임을 멈추므로 여기서 추가 대기 필요 없음
        yield return null;
    }
}
