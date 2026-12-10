using UnityEngine;

// #20 가끔씩 화면 왼쪽 또는 오른쪽 끝에서 눈덩이를 굴려 보내는 스크립트
public class SnowballSpawner : MonoBehaviour
{
    public GameObject snowballPrefab;
    public float groundY = -3.3f;        // 눈덩이가 굴러가는 높이 (바닥에 닿게 조절)
    public float startX = 11f;           // 화면 밖 시작 위치
    public float firstDelay = 6f;        // 게임 시작 후 첫 눈덩이까지 기다리는 시간
    public float minInterval = 4f;       // 다음 눈덩이까지 최소
    public float maxInterval = 8f;       // 다음 눈덩이까지 최대

    float timer;

    void Start()
    {
        timer = firstDelay;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            // 왼쪽에서 올지 오른쪽에서 올지 반반
            bool fromLeft = Random.value < 0.5f;
            float x = fromLeft ? -startX : startX;

            GameObject ball = Instantiate(snowballPrefab, new Vector3(x, groundY, 0f), Quaternion.identity);
            ball.GetComponent<Snowball>().direction = fromLeft ? 1f : -1f;

            timer = Random.Range(minInterval, maxInterval);
        }
    }
}
