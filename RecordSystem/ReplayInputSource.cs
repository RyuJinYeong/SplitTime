using UnityEngine;

public class ReplayInputSource : PlayerInputSource
{
    Recording _rec;
    int _tick;
    int _i;

    float _horiz;
    bool _jumpEdge;
    bool _interactEdge;

    public void Play(Recording rec)
    {
        _rec = rec;
        _tick = 0;
        _i = 0;
        _horiz = 0f;
        _jumpEdge = false;
        _interactEdge = false;
        enabled = true;
    }

    void FixedUpdate()
    {
        if (_rec == null || _i >= _rec.frames.Count)
        {
            enabled = false;
            return;
        }

        // 이 tick에 해당하는 입력을 재생
        while (_i < _rec.frames.Count && _rec.frames[_i].tick == _tick)
        {
            var f = _rec.frames[_i++];
            _horiz = f.x;            // -1,0,1 직접
            _jumpEdge |= f.jumpDown; // 에지 입력 누적
            _interactEdge |= f.interactDown;
        }

        _tick++;
    }

    public override float GetHorizontal() => _horiz;

    public override bool GetJumpDown()
    {
        bool v = _jumpEdge;
        _jumpEdge = false;
        return v;
    }

    public override bool GetInteractDown()
    {
        bool v = _interactEdge;
        _interactEdge = false;
        return v;
    }
}
