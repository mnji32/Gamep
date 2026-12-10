using UnityEngine;

// #20 바닥을 데굴데굴 굴러오는 눈덩이
// 방향(direction)은 SnowballSpawner가 정해 줌: 1 = 오른쪽으로, -1 = 왼쪽으로
public class Snowball : MonoBehaviour
{
    public float speed = 5f;         // 굴러가는 속도
    public float direction = 1f;     // 1이면 →, -1이면 ←
    float radius = 0.5f;             // 눈덩이 반지름 (굴러가는 회전 계산용)

    void Start()
    {
        // 그림 크기에서 반지름을 자동으로 알아냄
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) radius = sr.bounds.extents.x;
    }

    void Update()
    {
        float move = speed * direction * Time.deltaTime;
        transform.position += new Vector3(move, 0f, 0f);

        // 굴러가는 거리만큼 회전 (바퀴처럼): 오른쪽으로 가면 시계 방향
        float angle = -move / radius * Mathf.Rad2Deg;
        transform.Rotate(0f, 0f, angle);

        // 화면 밖으로 나가면 삭제
        if (Mathf.Abs(transform.position.x) > 12f) Destroy(gameObject);
    }
}
