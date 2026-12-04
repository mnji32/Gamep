## 1. 스테이지와 볼 만들기

| 오브젝트 | 만든 방법 | 핵심 |
|---|---|---|
| Ground | 3D Object → Cube | Scale `20, 1, 70`, 초록 Material 적용 |
| Ball | 3D Object → Sphere | **Rigidbody** 추가 → 중력으로 떨어짐 |

- **Rigidbody**: 오브젝트가 물리(중력, 충돌)의 영향을 받게 하는 컴포넌트

## 2. 위치 출력하기 (PrtPosition)

- `Start()`: 게임 시작할 때 **1번** 실행
- `Update()`: **매 프레임마다** 실행
- `if / else if / else`로 거리에 따라 다른 메시지 출력
- `bool` 변수를 스위치처럼 써서 메시지를 **한 번만** 출력

```csharp
if (distance > 20 && isOver20) {
    Debug.Log("Over 20");
    isOver20 = false;   // 스위치 끄기
}
```

## 3. 컴포넌트 다루기

- `GetComponent<SphereCollider>()`: 같은 오브젝트에 붙은 컴포넌트 가져오기
- 컴포넌트 제거: Inspector → `⋮` → Remove Component

## 4. 카메라 따라가기 (CameraFollow)

- `GameObject.Find("Ball")`로 공을 찾아서 카메라가 공 뒤를 따라가게 함

## 5. 입력 받기

| 입력 | 코드 |
|---|---|
| ← → 키 | `Input.GetAxis("Horizontal")` |
| 스페이스바 | `Input.GetKeyDown(KeyCode.Space)` |
| 마우스 클릭 | `Input.GetMouseButton(0)` |

- 스페이스바로 `AddForce(Vector3.up * 300)` → 공 점프
- **Physic Material**의 Bounciness로 공이 튀어 오르게 함

## 6. 장애물과 Stage

- Ground와 Obstacle을 빈 오브젝트 **Stage** 안에 넣어서 같이 움직이게 함
- 자식 오브젝트는 `position` 대신 **`localPosition`**(부모 기준 위치) 사용

## 7. 충돌과 트리거

| | 언제 실행? | 조건 |
|---|---|---|
| `OnCollisionEnter` | 부딪힌 순간 | 일반 Collider |
| `OnTriggerEnter` | 통과하며 닿은 순간 | **Is Trigger** 체크 |

- 장애물에 부딪히면 `AddForce`로 공을 밀어냄 (방향 = 내 위치 - 상대 위치)

## 8. 재시작과 코인

- **FailZone**: Ground 아래 투명한 Trigger 판 → 공이 닿으면 `SceneManager.LoadScene(0)`
  - 씬을 0번으로 쓰려면 Build Profiles → Scene List에 등록 필요
- **Coin**: 공이 닿으면 `Destroy(gameObject)`로 자기 자신 삭제

## 9. Tag

- 여러 오브젝트에 같은 이름표를 붙여 **한꺼번에** 찾기

```csharp
GameObject[] obstacles = GameObject.FindGameObjectsWithTag("Obstacle");
```

- **RedCoin**을 먹으면 Obstacle 태그가 붙은 장애물을 전부 삭제

## 10. GameManager

게임 전체 기능(재시작, 코인 개수, 장애물 삭제)을 한 곳에 모아 관리

| 방법 | 예시 | 특징 |
|---|---|---|
| SendMessage | `SendMessage("RestartGame")` | private도 호출 가능, 오타 나도 오류 안 남 |
| GetComponent | `gm.GetComponent<GameManager>().RestartGame()` | **public** 필요, 오타 나면 바로 오류 |

- `public` 변수는 **Inspector에 표시**됨

## 11. 코인 개수 화면에 표시 (TextMeshPro)

- Hierarchy → UI → Text - TextMeshPro
- `using TMPro;` → `coinText.text = coinCount + "";`
- 기본 폰트에는 **한글이 없어서** 깨짐 → 숫자/영어 사용

## 12. 돌 던지기와 Prefab

- **Stone**: `Vector3.MoveTowards`로 공 쪽으로 이동 + `Rotate`로 회전
- **타이머**: `Time.deltaTime`을 더해서 3초마다 실행
- **Prefab**: Hierarchy의 오브젝트를 Assets로 드래그해서 만든 "틀"
- `Instantiate(stone, transform.position, Quaternion.identity)`로 틀에서 복제본 생성

## 13. 상속

- `Shooter : ObstacleMove` → 부모의 좌우 이동, 충돌 기능을 물려받음
- `base.Update()`: 부모의 Update 실행
- `protected`: 나 + 자식만 사용 가능

| 키워드 | 접근 범위 |
|---|---|
| private | 나만 |
| protected | 나 + 자식 |
| public | 누구나 |
