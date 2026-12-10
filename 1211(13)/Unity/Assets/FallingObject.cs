using UnityEngine;

// 위에서 떨어지는 물건(선물 / 폭탄)에 붙이는 스크립트
// #13: Spawner의 속도 배율만큼 더 빨리 떨어지게
// #18: 선물마다 점수와 소리를 다르게 (황금 선물 = 10점 + 오르골)
// #21: 산타 모자 아이템 (받으면 N초 무적)
// #22: 자석 아이템 (받으면 N초 동안 선물 끌어당기기)
public class FallingObject : MonoBehaviour
{
    public bool isGift = true;    // 체크하면 받는 것(선물), 체크 해제하면 피하는 것(폭탄)
    public float fallSpeed = 3f;  // 기본 떨어지는 속도

    [Header("#18 선물 종류별 점수/소리")]
    public int points = 1;              // 받으면 올라가는 점수 (일반 1, 황금 10)
    public AudioClip specialSound;      // 비워 두면 기본 선물 소리, 넣으면 이 소리

    [Header("#21 산타 모자")]
    public float hatTime = 0f;          // 0보다 크면 산타 모자 아이템 (받으면 이 시간만큼 무적)

    [Header("#22 자석")]
    public float magnetTime = 0f;       // 0보다 크면 자석 아이템 (받으면 이 시간만큼 선물 끌어당김)

    void Update()
    {
        transform.position += Vector3.down * fallSpeed * Spawner.speedMultiplier * Time.deltaTime;

        if (transform.position.y < -6f)
        {
            Destroy(gameObject);
        }
    }
}
