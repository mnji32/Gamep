using UnityEngine;
using UnityEngine.InputSystem;

// 순록(플레이어): 좌우 이동 + 선물/폭탄 충돌 처리
// #14: 움직이는 방향 바라보기
// #16: 맞으면 화면 흔들림 + 1초 동안 깜빡이며 무적
// #18: 선물마다 점수/소리 다르게 (황금 선물)
// #19: 스페이스바로 점프 (땅에 있을 때만)
// #20: 굴러오는 눈덩이에 맞아도 하트 감소 (맞는 처리를 TakeHit()으로 묶음)
// #21: 산타 모자를 받으면 머리에 모자 + N초 무적 (끝나기 전 깜빡깜빡 경고)
// #22: 자석을 받으면 N초 동안 가까운 선물이 순록 쪽으로 끌려옴 (폭탄은 X)
// #23: 선물을 연속으로 받으면 콤보, 10콤보마다 보너스 점수 + 글자, 맞으면 콤보 0
// #28: 표정 변화 (맞으면 아파하는 표정, 황금 선물 받으면 웃는 표정, 1초 뒤 평소로)
public class PlayerMove : MonoBehaviour
{
    public float speed = 8f;
    public float limitX = 8f;

    public static int score = 0;
    public static int lives = 3;
    public static int combo = 0;       // #23 지금 콤보
    public int maxLives = 3;

    public AudioClip giftSound;
    public AudioClip hitSound;
    AudioSource audioSource;

    SpriteRenderer spriteRenderer;

    [Header("#16 맞았을 때 깜빡임")]
    public float invincibleTime = 1f;   // 깜빡이는(무적) 시간
    public float blinkInterval = 0.1f;  // 깜빡이는 간격
    float invincibleTimer = 0f;         // 남은 무적 시간
    float blinkTimer = 0f;

    [Header("#19 점프")]
    public float jumpPower = 9f;   // 뛰어오르는 힘 (클수록 높이)
    public float gravity = 25f;    // 끌어내리는 힘 (클수록 빨리 떨어짐)
    public AudioClip jumpSound;    // 점프 소리 (비워 둬도 됨)
    float groundY;                 // 땅 높이 = 게임 시작할 때 순록 위치
    float velocityY = 0f;          // 지금 위/아래로 움직이는 속도
    bool isGrounded = true;        // 땅에 있나?

    [Header("#21 산타 모자 무적")]
    public SpriteRenderer hatOnHead;   // 순록 머리 위 모자 (player의 자식 오브젝트)
    float hatTimer = 0f;               // 남은 무적 시간
    float hatBaseX;                    // 모자 원래 위치 (좌우 뒤집을 때 사용)

    [Header("#22 자석")]
    public SpriteRenderer magnetIcon;  // 순록 옆에 떠 있는 작은 자석 (player의 자식 오브젝트)
    public float magnetRadius = 5f;    // 끌어당기는 범위
    public float magnetPull = 9f;      // 끌어당기는 속도
    float magnetTimer = 0f;
    Vector3 magnetBasePos;

    // #26 남은 시간 화면 표시용 (읽기만 가능)
    public float HatLeft { get { return hatTimer; } }
    public float MagnetLeft { get { return magnetTimer; } }

    [Header("#23 콤보")]
    public int comboStep = 10;         // 몇 콤보마다 보너스?
    public int comboBonus = 10;        // 보너스 점수
    public AudioClip comboSound;       // 보너스 때 소리 (비워 둬도 됨)

    [Header("#28 순록 표정")]
    public Sprite normalFace;          // 평소 (reindeer)
    public Sprite hurtFace;            // 맞았을 때 (reindeer_hurt)
    public Sprite happyFace;           // 황금 선물 (reindeer_happy)
    public float faceTime = 1f;        // 표정 유지 시간
    float faceTimer = 0f;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        score = 0;
        lives = maxLives;
        combo = 0;                         // #23
        groundY = transform.position.y;   // #19 시작 위치를 땅으로 기억

        // #22 처음엔 자석 숨기기
        if (magnetIcon != null)
        {
            magnetBasePos = magnetIcon.transform.localPosition;
            magnetIcon.gameObject.SetActive(false);
        }

        // #21 처음엔 모자 숨기기
        if (hatOnHead != null)
        {
            hatBaseX = hatOnHead.transform.localPosition.x;
            hatOnHead.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        float move = 0f;
        if (Keyboard.current.leftArrowKey.isPressed) move = -1f;
        if (Keyboard.current.rightArrowKey.isPressed) move = 1f;

        if (move < 0f) spriteRenderer.flipX = true;
        if (move > 0f) spriteRenderer.flipX = false;

        UpdateHat();      // #21
        UpdateMagnet();   // #22
        UpdateFace();     // #28

        // #19 점프: 땅에 있고, 게임이 멈춰 있지 않을 때만
        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded && Time.timeScale > 0f)
        {
            velocityY = jumpPower;   // 위로 확!
            isGrounded = false;
            PlaySound(jumpSound);
        }

        Vector3 pos = transform.position;
        pos.x += move * speed * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, -limitX, limitX);

        // #19 공중에 있으면 중력이 계속 아래로 당김
        if (!isGrounded)
        {
            velocityY -= gravity * Time.deltaTime;  // 올라가는 속도가 점점 줄고 → 아래로
            pos.y += velocityY * Time.deltaTime;

            if (pos.y <= groundY)                   // 땅에 닿으면
            {
                pos.y = groundY;
                velocityY = 0f;
                isGrounded = true;
            }
        }

        transform.position = pos;

        // #16 깜빡임
        if (invincibleTimer > 0f)
        {
            invincibleTimer -= Time.deltaTime;
            blinkTimer -= Time.deltaTime;
            if (blinkTimer <= 0f)
            {
                spriteRenderer.enabled = !spriteRenderer.enabled; // 보였다 ↔ 안 보였다
                blinkTimer = blinkInterval;
            }
            if (invincibleTimer <= 0f)
            {
                spriteRenderer.enabled = true;  // 끝나면 반드시 다시 보이게
            }
        }
    }

    void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null) audioSource.PlayOneShot(clip);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // #20 굴러오는 눈덩이
        if (other.GetComponent<Snowball>() != null)
        {
            if (TakeHit()) Destroy(other.gameObject);
            return;
        }

        FallingObject obj = other.GetComponent<FallingObject>();
        if (obj == null) return;

        // #21 산타 모자 아이템
        if (obj.hatTime > 0f)
        {
            WearHat(obj.hatTime);
            PlaySound(obj.specialSound != null ? obj.specialSound : giftSound);
            Destroy(other.gameObject);
            return;
        }

        // #22 자석 아이템
        if (obj.magnetTime > 0f)
        {
            magnetTimer = obj.magnetTime;
            if (magnetIcon != null) magnetIcon.gameObject.SetActive(true);
            PlaySound(obj.specialSound != null ? obj.specialSound : giftSound);
            Destroy(other.gameObject);
            return;
        }

        if (obj.isGift)
        {
            score += obj.points;   // #18 일반 1점, 황금 10점
            if (obj.points >= 10) SetFace(happyFace);   // #28 황금 선물이면 웃는 표정
            Debug.Log("점수: " + score);
            PlaySound(obj.specialSound != null ? obj.specialSound : giftSound);  // #18
            Destroy(other.gameObject);

            // #23 콤보
            combo++;
            int bonus = 0;
            if (combo % comboStep == 0)        // 10, 20, 30 ... 콤보마다
            {
                bonus = comboBonus;
                score += bonus;
                PlaySound(comboSound);
            }
            ComboUI.Show(combo, bonus);
        }
        else
        {
            if (TakeHit()) Destroy(other.gameObject);
        }
    }

    // 폭탄·눈덩이에 맞았을 때 공통 처리. 실제로 맞았으면 true, 무적이라 통과하면 false
    bool TakeHit()
    {
        if (invincibleTimer > 0f) return false;   // #16 깜빡이는 중이면 통과
        if (hatTimer > 0f) return false;          // #21 산타 모자 쓰고 있으면 통과

        PlaySound(hitSound);
        combo = 0;                                // #23 맞으면 콤보 끊김
        SetFace(hurtFace);                        // #28 아파하는 표정
        lives--;
        Debug.Log("맞음! 남은 하트: " + lives);
        CameraShake.Shake();                      // #16 화면 흔들림

        if (lives <= 0)
        {
            Debug.Log("게임 오버! 최종 점수: " + score);
            spriteRenderer.enabled = true;
            Time.timeScale = 0f;
        }
        else
        {
            invincibleTimer = invincibleTime;     // #16 깜빡임 시작
            blinkTimer = 0f;
        }
        return true;
    }

    // #21 모자 쓰기
    void WearHat(float seconds)
    {
        hatTimer = seconds;
        if (hatOnHead != null) hatOnHead.gameObject.SetActive(true);
    }

    // #21 모자 시간 줄이기 + 방향 맞추기 + 끝나기 1.5초 전 깜빡깜빡
    void UpdateHat()
    {
        if (hatOnHead == null) return;

        // 순록이 왼쪽을 보면 모자도 같이 뒤집기
        hatOnHead.flipX = spriteRenderer.flipX;
        Vector3 p = hatOnHead.transform.localPosition;
        p.x = spriteRenderer.flipX ? -hatBaseX : hatBaseX;
        hatOnHead.transform.localPosition = p;

        if (hatTimer <= 0f) return;
        hatTimer -= Time.deltaTime;

        // 무적 동안 순록이 살짝 금빛으로 반짝
        float glow = (Mathf.Sin(Time.time * 10f) + 1f) * 0.5f;          // 0 ~ 1 반복
        spriteRenderer.color = Color.Lerp(Color.white, new Color(1f, 0.92f, 0.6f), glow * 0.6f);

        // 끝나기 1.5초 전: 모자 깜빡깜빡 경고
        if (hatTimer < 1.5f)
            hatOnHead.enabled = Mathf.Repeat(hatTimer, 0.3f) > 0.15f;

        if (hatTimer <= 0f)
        {
            hatOnHead.enabled = true;
            hatOnHead.gameObject.SetActive(false);
            spriteRenderer.color = Color.white;   // 원래 색으로
        }
    }

    // #22 자석: 가까운 선물 끌어당기기 + 아이콘 둥실둥실 + 끝나기 전 깜빡
    void UpdateMagnet()
    {
        if (magnetIcon == null) return;

        // 순록 방향에 맞춰 아이콘도 반대편으로
        Vector3 p = magnetBasePos;
        if (spriteRenderer.flipX) p.x = -magnetBasePos.x;
        p.y += Mathf.Sin(Time.time * 4f) * 0.15f;     // 둥실둥실
        magnetIcon.transform.localPosition = p;

        if (magnetTimer <= 0f) return;
        magnetTimer -= Time.deltaTime;

        // 화면에 있는 떨어지는 물건을 전부 찾아서
        FallingObject[] items = FindObjectsByType<FallingObject>();
        foreach (FallingObject item in items)
        {
            // 일반 선물·황금 선물만 (폭탄, 모자, 자석은 X)
            if (!item.isGift || item.hatTime > 0f || item.magnetTime > 0f) continue;

            float dist = Vector3.Distance(item.transform.position, transform.position);
            if (dist < magnetRadius)
            {
                // 순록 쪽으로 한 걸음씩 이동
                item.transform.position = Vector3.MoveTowards(
                    item.transform.position, transform.position, magnetPull * Time.deltaTime);
            }
        }

        // 끝나기 1.5초 전: 깜빡깜빡 경고
        if (magnetTimer < 1.5f)
            magnetIcon.enabled = Mathf.Repeat(magnetTimer, 0.3f) > 0.15f;

        if (magnetTimer <= 0f)
        {
            magnetIcon.enabled = true;
            magnetIcon.gameObject.SetActive(false);
        }
    }

    // #28 표정 바꾸기
    void SetFace(Sprite face)
    {
        if (face == null) return;
        spriteRenderer.sprite = face;
        faceTimer = faceTime;
    }

    // #28 시간이 지나면 평소 표정으로
    void UpdateFace()
    {
        if (faceTimer <= 0f) return;
        faceTimer -= Time.deltaTime;
        if (faceTimer <= 0f && normalFace != null) spriteRenderer.sprite = normalFace;
    }
}
