using UnityEngine;
using UnityEngine.InputSystem;

// 플레이어(흰 네모)를 좌우로 움직이고, 떨어지는 물건에 닿았을 때를 처리하는 스크립트
public class PlayerMove : MonoBehaviour
{
    public float speed = 8f;      // 이동 속도
    public float limitX = 8f;     // 화면 밖으로 못 나가게 막는 좌우 한계

    public static int score = 0;  // 점수 (원본은 Console 창에만 찍힘)

    void Update()
    {
        float move = 0f;

        // 키보드 ← → 입력 받기 (Unity 6 새 Input System 방식)
        if (Keyboard.current.leftArrowKey.isPressed) move = -1f;
        if (Keyboard.current.rightArrowKey.isPressed) move = 1f;

        // 위치 옮기기
        Vector3 pos = transform.position;
        pos.x += move * speed * Time.deltaTime;

        // 화면 밖으로 나가지 않게 막기
        pos.x = Mathf.Clamp(pos.x, -limitX, limitX);
        transform.position = pos;
    }

    // 떨어지는 물건(Is Trigger 켜진 콜라이더)에 닿으면 자동으로 실행됨
    void OnTriggerEnter2D(Collider2D other)
    {
        FallingObject obj = other.GetComponent<FallingObject>();
        if (obj == null) return;

        if (obj.isGift)
        {
            // 초록 네모: 점수 +1
            score++;
            Debug.Log("점수: " + score);
            Destroy(other.gameObject);
        }
        else
        {
            // 빨간 네모: 바로 게임 오버 (게임 멈춤)
            Debug.Log("게임 오버! 최종 점수: " + score);
            Time.timeScale = 0f;
        }
    }
}
