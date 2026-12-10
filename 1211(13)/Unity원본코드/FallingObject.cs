using UnityEngine;

// 위에서 떨어지는 물건(초록 네모 / 빨간 네모)에 붙이는 스크립트
public class FallingObject : MonoBehaviour
{
    public bool isGift = true;    // 체크하면 받는 것(초록), 체크 해제하면 피하는 것(빨강)
    public float fallSpeed = 3f;  // 떨어지는 속도

    void Update()
    {
        // 매 프레임 아래로 이동
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;

        // 화면 아래로 사라지면 삭제
        if (transform.position.y < -6f)
        {
            Destroy(gameObject);
        }
    }
}
