using UnityEngine;
using TMPro;

// #26 아이템 남은 시간 표시: 아이템 그림 + 남은 초 (예: 🎅 3.2)
public class ItemTimerUI : MonoBehaviour
{
    public PlayerMove player;            // 순록 (Player Move가 붙은 오브젝트)

    [Header("산타 모자")]
    public GameObject hatRow;            // 모자 그림 + 글자 묶음
    public TextMeshProUGUI hatText;      // 남은 초 글자

    [Header("자석")]
    public GameObject magnetRow;
    public TextMeshProUGUI magnetText;

    void Update()
    {
        Show(hatRow, hatText, player.HatLeft);
        Show(magnetRow, magnetText, player.MagnetLeft);
    }

    // 남은 시간이 있으면 보이고 숫자 바꾸기, 없으면 숨기기
    void Show(GameObject row, TextMeshProUGUI text, float left)
    {
        bool on = left > 0f;
        if (row.activeSelf != on) row.SetActive(on);
        if (on) text.text = left.ToString("0.0");   // 소수점 한 자리 (3.2)
    }
}
