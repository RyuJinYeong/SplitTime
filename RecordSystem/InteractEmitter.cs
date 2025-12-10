// InteractEmitter.cs
using UnityEngine;

public class InteractEmitter : MonoBehaviour
{
    [Header("검색 범위(플레이어 기준)")]
    public Vector2 boxSize = new Vector2(2.0f, 1.0f);
    public Vector2 boxOffset = new Vector2(0f, 0.4f);
    public LayerMask interactableMask; // LeverSwitch가 있는 레이어

    [Header("입력 소스(사람/고스트 공용)")]
    public PlayerInputSource input;

    static readonly Collider2D[] _hits = new Collider2D[8];

    void Reset()
    {
        // 기본: Everything에서 'Interactables' 같은 레이어만 체크하도록 지정 권장
        interactableMask = LayerMask.GetMask("Default");
    }

    void Update()
    {
        bool interactDown = input ? input.GetInteractDown() : Input.GetKeyDown(KeyCode.E);
        if (!interactDown) return;

        Vector2 origin = (Vector2)transform.position + boxOffset;
        int n = Physics2D.OverlapBoxNonAlloc(origin, boxSize, 0f, _hits, interactableMask);

        for (int i = 0; i < n; i++)
        {
            var lever = _hits[i] ? _hits[i].GetComponentInParent<LeverSwitch>() : null;
            if (!lever) continue;

            // 근접은 이미 여기서 보장했으니 쿨타임만 체크하는 외부 호출
            if (lever.TryUseExternal())
                break; // 한 번만 쓰고 종료 (여러 개 동시에 당기는 것 방지)
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1, 0.8f, 0.2f, 0.25f);
        Vector3 c = (Vector2)transform.position + boxOffset;
        Gizmos.DrawCube(c, boxSize);
        Gizmos.color = new Color(1, 0.8f, 0.2f, 0.8f);
        Gizmos.DrawWireCube(c, boxSize);
    }
}
