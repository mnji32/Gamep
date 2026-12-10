using UnityEngine;

// #16 화면 흔들림: Main Camera에 붙이는 스크립트
// 다른 스크립트에서 CameraShake.Shake(); 한 줄이면 화면이 흔들려요
public class CameraShake : MonoBehaviour
{
    public float duration = 0.2f;   // 흔들리는 시간(초)
    public float strength = 0.15f;  // 흔들리는 세기

    static CameraShake instance;    // 어디서든 부를 수 있게 자기 자신을 기억
    Vector3 originalPos;            // 원래 카메라 위치
    float timer = 0f;               // 남은 흔들림 시간

    void Awake()
    {
        instance = this;
        originalPos = transform.localPosition;
    }

    public static void Shake()
    {
        if (instance != null) instance.timer = instance.duration;
    }

    void Update()
    {
        if (timer > 0f)
        {
            // 원래 위치 주변으로 매 프레임 조금씩 랜덤하게 움직이기
            Vector2 offset = Random.insideUnitCircle * strength;
            transform.localPosition = originalPos + new Vector3(offset.x, offset.y, 0f);

            // 게임 오버로 시간이 멈춰도 흔들림은 끝까지 진행되게 진짜 시간 사용
            timer -= Time.unscaledDeltaTime;
        }
        else
        {
            transform.localPosition = originalPos;  // 끝나면 제자리
        }
    }
}
