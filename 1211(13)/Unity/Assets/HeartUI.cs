using UnityEngine;
using UnityEngine.UI;

// 화면 왼쪽 위에 하트 3개를 보여 주는 스크립트 (#10)
public class HeartUI : MonoBehaviour
{
    public Image[] hearts;        // 하트 그림 3개 (Inspector에서 연결)
    public Sprite fullHeart;      // 꽉 찬 하트
    public Sprite emptyHeart;     // 빈 하트

    void Update()
    {
        // 남은 하트 개수만큼 꽉 찬 하트, 나머지는 빈 하트
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].sprite = (i < PlayerMove.lives) ? fullHeart : emptyHeart;
        }
    }
}
