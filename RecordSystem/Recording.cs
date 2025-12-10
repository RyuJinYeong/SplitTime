// Recording.cs
using System.Collections.Generic;

[System.Serializable]
public class Recording
{
    [System.Serializable]
    public struct Frame
    {
        public int tick;           // FixedUpdate 틱 인덱스
        public sbyte x;            // -1 / 0 / 1 (수평 입력 양자화)
        public bool jumpDown;      // 그 틱에서 점프 "다운" 에지
        public bool interactDown;  // 그 틱에서 상호작용 "다운" 에지
    }

    public readonly List<Frame> frames = new();
}
