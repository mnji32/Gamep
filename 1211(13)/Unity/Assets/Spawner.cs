using UnityEngine;

// 일정 시간마다 화면 위쪽 랜덤 위치에 선물/폭탄을 만드는 스크립트
// #13: 시간이 지날수록 더 자주, 더 빨리
// #18: 가끔(5%) 황금 선물
// #21: 가끔(3%) 산타 모자
// #22: 가끔(3%) 자석
public class Spawner : MonoBehaviour
{
    public GameObject giftPrefab;   // 선물 프리팹
    public GameObject coalPrefab;   // 폭탄 프리팹 (이름은 원본 그대로 Coal)

    [Header("#18 황금 선물")]
    public GameObject goldPrefab;          // 황금 선물 프리팹
    [Range(0f, 1f)] public float goldChance = 0.05f;  // 나올 확률 (0.05 = 5%)

    [Header("#21 산타 모자")]
    public GameObject hatPrefab;           // 산타 모자 아이템 프리팹
    [Range(0f, 1f)] public float hatChance = 0.03f;   // 나올 확률 (0.03 = 3%)

    [Header("#22 자석")]
    public GameObject magnetPrefab;        // 자석 아이템 프리팹
    [Range(0f, 1f)] public float magnetChance = 0.03f; // 나올 확률 (0.03 = 3%)

    public float limitX = 8f;

    [Header("#13 점점 빨라지기")]
    public float startSpawnTime = 1.0f;
    public float minSpawnTime = 0.4f;
    public float maxSpeedMultiplier = 2.2f;
    public float timeToMax = 60f;

    public static float speedMultiplier = 1f;

    float timer = 0f;
    float elapsed = 0f;

    void Start()
    {
        elapsed = 0f;
        speedMultiplier = 1f;
    }

    void Update()
    {
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / timeToMax);
        float spawnTime = Mathf.Lerp(startSpawnTime, minSpawnTime, t);
        speedMultiplier = Mathf.Lerp(1f, maxSpeedMultiplier, t);

        timer += Time.deltaTime;
        if (timer >= spawnTime)
        {
            timer = 0f;

            GameObject prefab;
            float roll = Random.value;              // 0 ~ 1 사이 랜덤 숫자
            if (goldPrefab != null && roll < goldChance)
                prefab = goldPrefab;                // 5%: 황금 선물
            else if (hatPrefab != null && roll < goldChance + hatChance)
                prefab = hatPrefab;                 // 그다음 3%: 산타 모자
            else if (magnetPrefab != null && roll < goldChance + hatChance + magnetChance)
                prefab = magnetPrefab;              // 그다음 3%: 자석
            else if (Random.value < 0.5f)
                prefab = giftPrefab;                // 나머지의 절반: 일반 선물
            else
                prefab = coalPrefab;                // 나머지의 절반: 폭탄

            Vector3 pos = new Vector3(Random.Range(-limitX, limitX), 6f, 0f);
            Instantiate(prefab, pos, Quaternion.identity);
        }
    }
}
