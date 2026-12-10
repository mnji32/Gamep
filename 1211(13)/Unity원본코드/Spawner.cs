using UnityEngine;

// 일정 시간마다 화면 위쪽 랜덤 위치에 초록/빨강 네모를 만드는 스크립트
public class Spawner : MonoBehaviour
{
    public GameObject giftPrefab;   // 초록 네모 프리팹
    public GameObject coalPrefab;   // 빨간 네모 프리팹

    public float spawnTime = 1f;    // 몇 초마다 만들지
    public float limitX = 8f;       // 좌우 랜덤 범위

    float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnTime)
        {
            timer = 0f;

            // 반반 확률로 초록 또는 빨강 고르기
            GameObject prefab = (Random.value < 0.5f) ? giftPrefab : coalPrefab;

            // 화면 위쪽, 좌우 랜덤 위치
            Vector3 pos = new Vector3(Random.Range(-limitX, limitX), 6f, 0f);
            Instantiate(prefab, pos, Quaternion.identity);
        }
    }
}
