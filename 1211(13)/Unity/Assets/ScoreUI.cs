using UnityEngine;
using TMPro;

// 화면에 점수를 보여 주는 스크립트 (#05, #06에서 한글 "점수"로 변경)
public class ScoreUI : MonoBehaviour
{
    public TextMeshProUGUI scoreText;   // 점수를 보여 줄 글자 (Inspector에서 연결)

    void Update()
    {
        // PlayerMove에 있는 점수를 매 프레임 화면 글자로 옮겨 적기
        scoreText.text = "점수 " + PlayerMove.score;
    }
}
