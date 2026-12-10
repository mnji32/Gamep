using UnityEngine;

// #18 (선택) 황금 선물이 두근두근 커졌다 작아졌다 하며 반짝이게
public class GoldShine : MonoBehaviour
{
    public float speed = 6f;      // 두근거리는 빠르기
    public float amount = 0.08f;  // 커지는 정도 (0.08 = 8%)
    Vector3 baseScale;

    void Start() { baseScale = transform.localScale; }

    void Update()
    {
        float s = 1f + Mathf.Sin(Time.time * speed) * amount;
        transform.localScale = baseScale * s;
    }
}
