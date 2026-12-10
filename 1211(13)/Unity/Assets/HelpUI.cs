using UnityEngine;
using UnityEngine.InputSystem;

// #17 게임 방법 화면
// 시작 화면의 [게임 방법] 버튼 → 게임 방법 간판 열기 / X 버튼(또는 ESC) → 닫기
public class HelpUI : MonoBehaviour
{
    public GameObject helpPanel;     // 게임 방법 간판 전체
    public GameObject startPanel;    // 시작 화면 (게임 방법을 보는 동안 숨김)
    public AudioClip openSound;      // (선택) 열 때 소리

    void Start()
    {
        helpPanel.SetActive(false);  // 처음엔 숨겨 두기
    }

    void Update()
    {
        // 게임 방법이 열려 있을 때 ESC를 누르면 닫기
        if (helpPanel.activeSelf && Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
            CloseHelp();
    }

    // [게임 방법] 버튼의 On Click에 연결
    public void OpenHelp()
    {
        helpPanel.SetActive(true);
        if (startPanel != null) startPanel.SetActive(false);
        AudioSource a = GetComponent<AudioSource>();
        if (a != null && openSound != null) a.PlayOneShot(openSound);
    }

    // X 버튼의 On Click에 연결
    public void CloseHelp()
    {
        helpPanel.SetActive(false);
        if (startPanel != null) startPanel.SetActive(true);   // 시작 화면으로 돌아가기
    }
}
