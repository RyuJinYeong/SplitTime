using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ButtonGroup : MonoBehaviour
{
    public enum Mode
    {
        WhileAllPressed_InvertInitial, // 모두 눌린 동안만 초기상태의 반전, 아니면 초기상태
        LatchToggle_OnAllPressed       // "모두 눌린 순간"마다 토글(래치)
    }

    [Header("구성")]
    [Tooltip("이 그룹에 속한 버튼들")]
    public List<PressureButton> buttons = new();

    [Tooltip("토글할 실제 오브젝트들(대개 '자식 Active 블록'들)")]
    public List<GameObject> targets = new();

    [Header("동작")]
    public Mode mode = Mode.WhileAllPressed_InvertInitial;

    // 내부 상태
    private readonly List<bool> _initialActives = new();
    private bool _latched;          // 래치 모드용 현재 토글 상태
    private bool _prevAllPressed;   // 상승에지 감지용

    void OnEnable()
    {
        // 초기 activeSelf 저장
        _initialActives.Clear();
        foreach (var t in targets)
            _initialActives.Add(t ? t.activeSelf : false);

        // 버튼의 group 역참조 자동 세팅(비어 있으면)
        foreach (var b in buttons)
            if (b && b.group == null) b.group = this;

        // 시작 시 한 번 적용(초기상태 보장)
        ApplyStateFromCondition(allPressed: AreAllPressed());
    }

    public void NotifyChanged()
    {
        ApplyStateFromCondition(allPressed: AreAllPressed());
    }

    bool AreAllPressed()
    {
        // 버튼 리스트 중 null 제거/무시
        var valid = buttons.Where(b => b != null).ToList();
        if (valid.Count == 0) return false;
        return valid.All(b => b.IsPressed);
    }

    void ApplyStateFromCondition(bool allPressed)
    {
        switch (mode)
        {
            case Mode.WhileAllPressed_InvertInitial:
                SetTargets(allPressed, useLatch: false);
                break;

            case Mode.LatchToggle_OnAllPressed:
                // "모두 눌림" 상승에지에서만 토글
                if (allPressed && !_prevAllPressed)
                    _latched = !_latched;
                SetTargets(allPressed, useLatch: true);
                break;
        }
        _prevAllPressed = allPressed;
    }

    void SetTargets(bool allPressed, bool useLatch)
    {
        for (int i = 0; i < targets.Count; i++)
        {
            var go = targets[i];
            if (!go) continue;

            bool initial = (i < _initialActives.Count) ? _initialActives[i] : go.activeSelf;

            bool desired;
            if (!useLatch)
            {
                // 조건 충족 시 초기의 반전, 아니면 초기 그대로
                desired = allPressed ? !initial : initial;
            }
            else
            {
                // 래치 상태에 따라: latched면 초기의 반전, 아니면 초기 그대로
                desired = _latched ? !initial : initial;
            }

            if (go.activeSelf != desired)
                go.SetActive(desired);
        }
    }
}
