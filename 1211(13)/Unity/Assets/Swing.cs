using UnityEngine;

// #30 엔딩 사진이 전구 줄에 매달려 살랑살랑 흔들리게 (게임이 멈춰 있어도 움직이도록 진짜 시간 사용)
public class Swing : MonoBehaviour
{
    public float baseAngle = -4f;   // 기본 기울기
    public float amount = 3f;       // 흔들리는 각도
    public float speed = 2f;        // 흔들리는 빠르기

    void Update()
    {
        float a = baseAngle + Mathf.Sin(Time.unscaledTime * speed) * amount;
        transform.localRotation = Quaternion.Euler(0f, 0f, a);
    }
}
