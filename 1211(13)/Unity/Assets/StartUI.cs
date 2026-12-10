using UnityEngine;

// 게임을 켜면 시작 화면을 먼저 보여 주고, [시작하기]를 누르면 게임을 시작하는 스크립트 (#12)
public class StartUI : MonoBehaviour
{
    public GameObject startPanel;          // 시작 화면 전체

    public static bool hasStarted = false; // 한 번이라도 시작했는지 (다시하기 때는 시작 화면 건너뛰기)

    // ▶ 실행을 새로 켤 때마다 기억 지우기 (Unity가 이전 실행의 값을 기억하는 것 방지)
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnPlay()
    {
        hasStarted = false;
    }

    void Start()
    {
        if (hasStarted)
        {
            // [다시하기]로 다시 불러온 경우 → 시작 화면 없이 바로 게임
            startPanel.SetActive(false);
            Time.timeScale = 1f;
        }
        else
        {
            // 처음 켰을 때 → 시작 화면을 보여 주고 게임은 멈춰 두기
            startPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    // [시작하기] 버튼을 누르면 실행 (Button의 On Click에 연결)
    public void StartGame()
    {
        hasStarted = true;
        startPanel.SetActive(false);
        Time.timeScale = 1f;   // 멈춰 둔 시간을 다시 흐르게
    }
}
