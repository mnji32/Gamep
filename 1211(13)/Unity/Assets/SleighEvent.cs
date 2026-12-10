using UnityEngine;

// #27 산타 썰매 이벤트: 남은 시간이 30초가 되면 산타 썰매가 하늘을 지나가며 선물을 우르르 떨어뜨림 (한 판에 한 번)
public class SleighEvent : MonoBehaviour
{
    public GameObject sleigh;              // 하늘을 나는 썰매 (처음엔 꺼 둠)
    public GameObject giftPrefab;          // 떨어뜨릴 선물 (Spawner와 같은 Gift 프리팹)

    [Header("언제")]
    public float triggerAtTimeLeft = 30f;  // 남은 시간이 이 값이 되면 등장

    [Header("어떻게 날까")]
    public float startX = -14f;            // 왼쪽 화면 밖에서 시작
    public float endX = 14f;               // 오른쪽 화면 밖에서 끝
    public float flyY = 3.4f;              // 나는 높이
    public float flySpeed = 5f;            // 나는 속도
    public float bobAmount = 0.25f;        // 위아래 둥실둥실

    [Header("선물 우르르")]
    public float dropInterval = 0.18f;     // 몇 초마다 하나씩 떨어뜨릴까
    public float dropOffsetX = -1.8f;      // 썰매 중심에서 선물 자루 쪽(왼쪽)으로
    public float dropMinX = -8f;           // 화면 안에 있을 때만 떨어뜨리기
    public float dropMaxX = 8f;

    public AudioClip bellSound;            // 등장할 때 썰매 방울 소리

    bool done = false;                     // 이번 판에 이미 지나갔나?
    bool flying = false;
    float dropTimer = 0f;
    AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (sleigh != null) sleigh.SetActive(false);
    }

    void Update()
    {
        // 등장 조건: 게임 중이고, 남은 시간이 30초 이하가 되면 (한 번만)
        if (!done && !GameTimer.timeUp && PlayerMove.lives > 0 && GameTimer.timeLeft <= triggerAtTimeLeft)
        {
            done = true;
            flying = true;
            sleigh.transform.position = new Vector3(startX, flyY, 0f);
            sleigh.SetActive(true);
            if (bellSound != null && audioSource != null) audioSource.PlayOneShot(bellSound);
        }

        if (!flying) return;

        // 오른쪽으로 날아가며 둥실둥실
        Vector3 p = sleigh.transform.position;
        p.x += flySpeed * Time.deltaTime;
        p.y = flyY + Mathf.Sin(Time.time * 3f) * bobAmount;
        sleigh.transform.position = p;

        // 화면 안에 있는 동안 선물 떨어뜨리기
        float dropX = p.x + dropOffsetX;
        dropTimer -= Time.deltaTime;
        if (dropTimer <= 0f && dropX > dropMinX && dropX < dropMaxX)
        {
            Instantiate(giftPrefab, new Vector3(dropX, p.y - 0.6f, 0f), Quaternion.identity);
            dropTimer = dropInterval;
        }

        // 화면 밖으로 나가면 끝
        if (p.x > endX)
        {
            flying = false;
            sleigh.SetActive(false);
        }
    }
}
