using UnityEngine;
using TMPro;

// #24 제한 시간 60초: 화면 위 가운데에 남은 시간, 10초 남으면 빨간색 + 두근두근(0에 가까울수록 세게) + 흔들흔들, 0초면 게임 끝
public class GameTimer : MonoBehaviour
{
    public TextMeshProUGUI timerText;
    public float timeLimit = 60f;                         // 제한 시간(초)
    public float warningTime = 10f;                       // 이 시간 이하면 빨간색
    public Color normalColor = Color.white;
    public Color warningColor = new Color(1f, 0.35f, 0.3f);
    public AudioClip tickSound;                           // 마지막 5초 째깍 소리 (비워 둬도 됨)

    [Header("두근두근 세기")]
    public float pulseAmount = 0.5f;    // 커지는 정도 (0.5 = 1.5배까지)
    public float shakeAmount = 4f;      // 좌우로 흔들리는 각도 (0이면 안 흔들림)

    public static bool timeUp = false;                    // 시간이 다 됐나? (GameOverUI가 읽음)
    public static float timeLeft;                         // 남은 시간 (다른 스크립트도 읽을 수 있게)

    int lastShown = -1;
    AudioSource audioSource;

    void Start()
    {
        timeLeft = timeLimit;
        timeUp = false;
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (timeUp) return;
        if (PlayerMove.lives <= 0) return;     // 하트가 다 떨어져서 이미 게임 오버면 멈춤

        timeLeft -= Time.deltaTime;            // 시작 화면에서는 timeScale 0이라 안 줄어듦
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            timeUp = true;
            Time.timeScale = 0f;               // 게임 멈춤 → GameOverUI가 화면을 띄움
            timerText.text = "0";
            timerText.transform.localScale = Vector3.one;
            timerText.transform.localRotation = Quaternion.identity;
            return;
        }

        int sec = Mathf.CeilToInt(timeLeft);  // 59.3초 → 60, 0.2초 → 1 처럼 올림
        timerText.text = sec.ToString();

        // 10초 이하: 빨간색 + 1초마다 두근
        if (timeLeft <= warningTime)
        {
            timerText.color = warningColor;

            // 숫자가 바뀌는 순간 크게 → 1초 동안 원래 크기로 (0에 가까울수록 더 세게)
            float frac = timeLeft % 1f;                                   // 1 → 0 으로 줄어듦
            float urgency = 1f + (warningTime - timeLeft) / warningTime;  // 10초: 1배 → 0초: 2배
            float pulse = 1f + pulseAmount * urgency * frac * frac;
            timerText.transform.localScale = Vector3.one * pulse;

            // 살짝 좌우로 흔들흔들
            float angle = Mathf.Sin(Time.unscaledTime * 30f) * shakeAmount * frac;
            timerText.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
        }
        else
        {
            timerText.color = normalColor;
            timerText.transform.localScale = Vector3.one;
            timerText.transform.localRotation = Quaternion.identity;
        }

        // 마지막 5초: 숫자가 바뀔 때마다 째깍
        if (sec != lastShown)
        {
            if (sec <= 5 && sec > 0 && tickSound != null && audioSource != null)
                audioSource.PlayOneShot(tickSound);
            lastShown = sec;
        }
    }
}
