using UnityEngine;
using UnityEngine.Video;
using UnityEngine.InputSystem;

// #29 오프닝 영상: 게임을 처음 켰을 때 한 번만 재생 → 끝나거나 건너뛰면 시작 화면
public class OpeningVideo : MonoBehaviour
{
    public VideoPlayer videoPlayer;      // 영상 재생기
    public GameObject videoScreen;       // 영상이 보이는 화면(RawImage) + 건너뛰기 버튼
    public AudioSource bgm;              // 영상 동안 잠깐 멈출 배경음악

    static bool played = false;          // 이번 실행에서 이미 봤나? (다시하기 땐 안 나오게)

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnPlay() { played = false; }   // ▶ 다시 누르면 처음부터

    void Start()
    {
        // 이미 봤거나 다시하기로 들어온 거면 바로 숨기기
        if (played || StartUI.hasStarted)
        {
            videoScreen.SetActive(false);
            return;
        }

        played = true;
        videoScreen.SetActive(true);
        if (bgm != null) bgm.Pause();

        videoPlayer.timeUpdateMode = VideoTimeUpdateMode.UnscaledGameTime; // 시작 화면에서 시간이 멈춰 있어도 재생
        videoPlayer.loopPointReached += OnVideoEnd;                        // 영상이 끝나면 OnVideoEnd 실행
        videoPlayer.Play();
    }

    void Update()
    {
        if (!videoScreen.activeSelf) return;

        // 스페이스, 엔터, ESC로도 건너뛰기
        var kb = Keyboard.current;
        if (kb != null && (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame))
            Skip();
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        Skip();
    }

    // 건너뛰기 버튼 On Click에 연결
    public void Skip()
    {
        if (!videoScreen.activeSelf) return;
        videoPlayer.Stop();
        videoScreen.SetActive(false);
        if (bgm != null) bgm.UnPause();
    }
}
