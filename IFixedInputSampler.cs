public interface IFixedInputSampler
{
    // 이번 Fixed 스텝의 입력(또는 리플레이 프레임)을 갱신
    void StepFixed(float dt);
}
