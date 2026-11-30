## Lab 01. Unity 설치

### 설치 순서

1. [unity.com](https://unity.com/) 접속 → **Get started**
2. **Student and hobbyist** 탭 → Student **Sign up** 또는 Personal **Get started**
3. Unity ID로 로그인 (새로 만들거나 다른 계정 사용)
4. **Download for Windows** → `UnityHubSetup.exe` 저장 후 실행
5. Unity Hub 로그인 → **Install Unity Editor**
6. **Get Personal Edition License** → 동의 후 라이선스 발급
7. **New Project** → 템플릿 선택 → 프로젝트 이름/경로 지정 → **Create Project**

### Unity 에디터 화면 구성

| 창 | 역할 |
|---|---|
| **Hierarchy** | 씬에 있는 오브젝트 목록 |
| **Scene / Game** | 씬 편집 화면 / 실제 플레이 화면 |
| **Inspector** | 선택한 오브젝트의 속성(Transform, Component 등) |
| **Project / Console** | 프로젝트 파일(에셋) 목록 / 로그·에러 메시지 |

<br>

## Lab 02. Simple Example – RollingBall

### 1) 스테이지 구성

| 오브젝트 | 종류 | Position | Rotation | Scale |
|---|---|---|---|---|
| Floor | Cube | (0, 0, 0) | (0, 0, 0) | (10, 0.5, 5) |
| Wall01 | Cube | (-5.3, 4.6, 0) | (0, 0, 0) | (1, 10, 5) |
| Wall02 | Cube (Wall01 복제) | (5.3, 4.6, 0) | (0, 0, 0) | (1, 10, 5) |
| Wall03 | Cube | (0, 4.6, 2) | (0, 0, 0) | (10, 10, 1) |
| Slope01 | Cube | (-1, 8.57, 1) | (0, 0, -10) | (8, 0.3, 2) |
| Slope02 | Slope01 복제 | (-1.5, 3.9, 1) | (0, 0, -10) | (8, 0.3, 2) |
| Slope03 | Slope02 복제 | (-3, 0.35, 1) | (0, 0, -10) | (5, 0.3, 2) |
| Slope04 | Slope03 복제 | (0.9, 6.2, 1) | (0, 0, 8) | (8, 0.3, 2.2) |
| Slope05 | Slope04 복제 | (0.9, 2.2, 1) | (0, 0, 8) | (8, 0.3, 2.2) |
| Ball | Sphere | (-4.4, 9.58, 0.7) | (0, 0, 0) | (0.4, 0.4, 0.4) |

### 2) 카메라 · 조명 설정

| 오브젝트 | Position | Rotation |
|---|---|---|
| Main Camera | (0, 8, -11.9) | (18, 0, 0) |
| Directional Light | (0, 0, -11.9) | (10, 0, 0) |

### 3) 물리 설정

- **Rigidbody** 추가: `Ball` 선택 → `Component > Physics > Rigidbody`
  - `Use Gravity`를 체크해야 공에 중력이 적용됨
- **Physic Material** 생성: `Project > Create > Physic Material` → 이름 `Bounce`
  - `Bounciness = 0.6`
  - `Ball`의 **Sphere Collider > Material**에 `Bounce` 적용
- **Material** 생성: `Project > Create > Material` → 이름 `Ball`
  - `Albedo` 색상 변경 후 `Ball` 오브젝트에 드래그하여 적용

### 4) Scene 뷰 조작 Tip

| 동작 | 방법 |
|---|---|
| 시점 회전 | `Alt` + 드래그 |
| 줌 인 / 아웃 | 마우스 휠 |
| 시점 평행 이동 | `Ctrl` + `Alt` + 드래그 |
| 선택한 오브젝트로 시점 맞추기 | `F` |
| 툴 전환 | `Q` `W` `E` `R` `T` `Y` |
| Perspective ↔ Isometric | 씬 기즈모 가운데 사각형 클릭 |

<br>

## Lab 03. Character Move

### 1) 리소스 가져오기

`Assets > Import Package > Custom Package` → `Chapter4 Terrain.unitypackage` → **All** → **Import**

### 2) 스테이지 만들기 (Terrain)

1. `Hierarchy > 3D Object > Terrain` 추가
2. **Terrain Settings**에서 크기 지정: `Terrain Width = 100`, `Terrain Length = 100`
3. **Paint Texture**로 지형 레이어 추가
   - `Grass` 레이어로 전체를 칠함
   - `Sand` 레이어 추가 후 브러시로 흙길 표현 (`Brush Size = 20`, `Opacity = 20`)
   - `[` `]` 키로 브러시 크기 조절
4. **Raise or Lower Terrain**으로 산 만들기 (`Shift` + 클릭 시 지형이 낮아짐)

### 3) 캐릭터 배치

| 오브젝트 | Position |
|---|---|
| PQchan | (50, 0.2, 50) |
| Main Camera | (50, 2.5, 46) |

PQchan 구성 요소: `Animator` · `Character Controller` · `QueryChanController (Script)`

### 4) 캐릭터 이동 스크립트 – `QueryChanController.cs`

```csharp
using UnityEngine;

public class QueryChanController : MonoBehaviour
{
    public float speed = 3.0f;       // 이동 속도
    public float jumpPower = 6.0f;   // 점프 힘

    private Vector3 direction;
    private CharacterController controller;
    private Animator anim;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // 방향키 입력 받기
        float inputX = Input.GetAxis("Horizontal");
        float inputY = Input.GetAxis("Vertical");
        Vector3 inputDirection = new Vector3(inputX, 0, inputY);

        direction = Vector3.zero;

        if (inputDirection.magnitude > 0.1f)
        {
            // 입력한 방향을 바라보고 앞으로 이동
            transform.LookAt(transform.position + inputDirection);
            direction += transform.forward * speed;
            anim.SetFloat("Speed", direction.magnitude);
        }
        else
        {
            anim.SetFloat("Speed", 0);
        }

        // 점프
        if (Input.GetButton("Jump"))
        {
            anim.SetTrigger("Jump");
            direction.y += jumpPower;
        }

        // 이동 + 중력 적용
        controller.Move(direction * Time.deltaTime);
        direction.y += Physics.gravity.y * Time.deltaTime;
    }
}
```
<br>

### 그 외
- ctrl + s : 저장
- shift + click : 땅 내려감
