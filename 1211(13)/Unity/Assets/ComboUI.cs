using UnityEngine;
using TMPro;

// #23 콤보 글자 표시: 평소엔 안 보이고, 10콤보마다만 크게 "10 콤보! +10"
public class ComboUI : MonoBehaviour
{
    public TextMeshProUGUI comboText;

    [Header("색")]
    public Color bonusColor = new Color(1f, 0.85f, 0.3f);      // 보너스(5콤보마다) 금색

    [Header("크기 / 시간")]
    public float bonusScale = 1.3f;    // 보너스 때 크기
    public float showTime = 1.0f;      // 보이는 시간
    public float fadeTime = 0.3f;      // 사라지는 시간

    static ComboUI instance;
    float timer = 0f;
    float targetScale = 1f;

    void Awake()
    {
        instance = this;
        comboText.text = "";
    }

    // PlayerMove에서 부름: ComboUI.Show(콤보 수, 보너스 점수)
    public static void Show(int combo, int bonus)
    {
        if (instance == null) return;
        instance.ShowText(combo, bonus);
    }

    void ShowText(int combo, int bonus)
    {
        if (bonus <= 0) return;   // 보너스 때(10콤보마다)만 표시, 평소엔 아무것도 안 함

        comboText.text = combo + " 콤보!  +" + bonus;
        comboText.color = bonusColor;
        targetScale = bonusScale;

        timer = showTime + fadeTime;
        comboText.transform.localScale = Vector3.one * targetScale * 1.5f;  // 처음엔 크게 → 뿅
    }

    void Update()
    {
        if (timer <= 0f) return;
        timer -= Time.deltaTime;

        // 뿅! 하고 커졌다가 원래 크기로 돌아오기
        comboText.transform.localScale = Vector3.Lerp(
            comboText.transform.localScale, Vector3.one * targetScale, Time.deltaTime * 12f);

        // 마지막 fadeTime 동안 점점 투명하게
        Color c = comboText.color;
        c.a = Mathf.Clamp01(timer / fadeTime);
        comboText.color = c;

        if (timer <= 0f) comboText.text = "";
    }
}
