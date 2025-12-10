// InputRecorder.cs
using UnityEngine;

public class InputRecorder : MonoBehaviour
{
    public PlayerInputSource input;   // HumanInputSource 등
    public Recording recording = new();
    int tick;
    bool recordingOn;

    // 에지 입력 임시 플래그( Update에서 세우고 Fixed에서 소비 )
    bool _jumpEdgePending;
    bool _interactEdgePending;

    public void Begin(float stageElapsed = 0f)
    {
        tick = 0;
        recording.frames.Clear();
        recordingOn = true;
        _jumpEdgePending = false;
        _interactEdgePending = false;
    }

    public Recording DetachRecording()
    {
        recordingOn = false;
        return recording;
    }

    void Update()
    {
        if (!recordingOn || input == null) return;

        // 에지 입력은 프레임 어디서 눌려도 다음 Fixed 틱에서 한 번만 기록되도록 플래그만 세움
        if (input.GetJumpDown()) _jumpEdgePending = true;
        if (input.GetInteractDown()) _interactEdgePending = true;
    }

    void FixedUpdate()
    {
        if (!recordingOn || input == null) { tick++; return; }

        // 수평 입력은 Fixed 틱에서 샘플 (GetAxisRaw 기반 권장)
        float hx = input.GetHorizontal();
        sbyte x = (sbyte)((hx > 0.1f) ? 1 : (hx < -0.1f ? -1 : 0));

        // pending 에지를 소비
        bool jDown = _jumpEdgePending;
        bool eDown = _interactEdgePending;
        _jumpEdgePending = false;
        _interactEdgePending = false;

        recording.frames.Add(new Recording.Frame
        {
            tick = tick,
            x = x,
            jumpDown = jDown,
            interactDown = eDown
        });

        tick++;
    }
}
