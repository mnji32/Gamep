using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// 게임이 끝났을 때 화면
// - 하트 0개 → 게임 오버 간판 (실패)
// - #30: 60초 버티기 성공 → Merry Christmas 엔딩 (폴라로이드 사진)
// #25: 최고 점수 저장(PlayerPrefs) + 신기록이면 "NEW!" + 신기록/아닐 때 소리 다르게
public class GameOverUI : MonoBehaviour
{
    [Header("게임 오버 (하트 0개)")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI titleText;          // "게임 오버"

    [Header("#25 최고 점수 (게임 오버 간판)")]
    public TextMeshProUGUI bestScoreText;
    public GameObject newRecordMark;
    public AudioClip newRecordSound;           // 신기록일 때 소리
    public AudioClip normalEndSound;           // 신기록이 아닐 때 소리

    [Header("#30 엔딩 (60초 버티기 성공)")]
    public GameObject endingPanel;
    public TextMeshProUGUI endingScoreText;
    public TextMeshProUGUI endingBestText;
    public GameObject endingNewMark;
    public AudioClip endingSound;              // 엔딩 소리 (예: 산타 호호호)
    public GameObject[] hideOnEnding;          // 엔딩 때 숨길 것들 (하트, 점수, 타이머, 순록 등)

    const string BEST_KEY = "BestScore";

    void Start()
    {
        gameOverPanel.SetActive(false);
        if (endingPanel != null) endingPanel.SetActive(false);
        if (newRecordMark != null) newRecordMark.SetActive(false);
        if (endingNewMark != null) endingNewMark.SetActive(false);
    }

    bool shown = false;

    void Update()
    {
        bool dead = PlayerMove.lives <= 0;
        bool timeUp = GameTimer.timeUp;

        if ((dead || timeUp) && !shown)
        {
            shown = true;

            // 최고 점수 비교·저장
            int best = PlayerPrefs.GetInt(BEST_KEY, 0);
            bool isNew = PlayerMove.score > best;
            if (isNew)
            {
                best = PlayerMove.score;
                PlayerPrefs.SetInt(BEST_KEY, best);
                PlayerPrefs.Save();
            }

            AudioSource a = GetComponent<AudioSource>();

            if (timeUp && !dead && endingPanel != null)
            {
                // #30 성공 엔딩
                endingScoreText.text = "점수 " + PlayerMove.score;
                endingBestText.text = "최고 점수 " + best;
                if (endingNewMark != null) endingNewMark.SetActive(isNew);
                endingPanel.SetActive(true);
                foreach (GameObject g in hideOnEnding)
                    if (g != null) g.SetActive(false);
                if (a != null && endingSound != null) a.PlayOneShot(endingSound);
                if (a != null && isNew && newRecordSound != null) a.PlayOneShot(newRecordSound);
            }
            else
            {
                // 실패: 게임 오버 간판
                if (titleText != null) titleText.text = "게임 오버";
                finalScoreText.text = "점수 " + PlayerMove.score;
                if (bestScoreText != null) bestScoreText.text = "최고 점수 " + best;
                if (newRecordMark != null) newRecordMark.SetActive(isNew);
                gameOverPanel.SetActive(true);
                AudioClip endClip = isNew ? newRecordSound : normalEndSound;
                if (a != null && endClip != null) a.PlayOneShot(endClip);
            }
        }

        // NEW! 도장 두근두근
        Pulse(newRecordMark);
        Pulse(endingNewMark);
    }

    void Pulse(GameObject mark)
    {
        if (mark != null && mark.activeSelf)
            mark.transform.localScale = Vector3.one * (1f + 0.1f * Mathf.Sin(Time.unscaledTime * 6f));
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    [ContextMenu("최고 점수 지우기")]
    void ResetBest()
    {
        PlayerPrefs.DeleteKey(BEST_KEY);
        Debug.Log("최고 점수를 지웠어요");
    }
}
