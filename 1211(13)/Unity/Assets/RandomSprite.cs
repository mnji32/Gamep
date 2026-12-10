using UnityEngine;

// 선물 상자가 생길 때마다 여러 그림 중 하나를 랜덤으로 골라 보여 주는 스크립트
public class RandomSprite : MonoBehaviour
{
    public Sprite[] sprites;   // 고를 그림 목록 (Inspector에서 넣기)

    void Start()
    {
        if (sprites.Length == 0) return;

        // 0 ~ (개수-1) 중 하나를 랜덤으로 고르기
        int index = Random.Range(0, sprites.Length);
        GetComponent<SpriteRenderer>().sprite = sprites[index];
    }
}
