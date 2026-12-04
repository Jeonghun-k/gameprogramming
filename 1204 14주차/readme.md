
# Game Programming — GameObject & Script

Unity로 **공 굴리기 게임**을 만들면서 GameObject, 컴포넌트, C# 스크립트의 기본을 익히는 실습입니다.

- 강의 기준 버전: Unity 2021.3.6f1 (3D Core)
- 실습 환경: Unity 6000.6.11f1 (URP), macOS

---

## 1. 스테이지와 볼 만들기

| 오브젝트 | 설정 |
|---|---|
| Main Camera | Position `(0, 11, -52)` |
| Directional Light | Position `(40, 23, 40)`, Rotation `(50, -30, 1)` |
| Ground (Cube) | Rotation `(10, 0, 0)`, Scale `(20, 1, 70)`, `GroundMaterial` 적용 |
| Ball (Sphere) | Position `(0, 15, -30)`, `Rigidbody` 추가 |

> **Rigidbody**: 게임 오브젝트가 물리(중력, 충돌)의 영향을 받게 하는 컴포넌트

---

## 2. 스크립트 기초

### 위치 출력하기 (`PrtPosition`)
`Start()`는 첫 프레임 전에 한 번, `Update()`는 매 프레임 호출됩니다.

```csharp
float startingPoint;
bool isOver20 = true;
bool isOver40 = true;

void Start() { startingPoint = transform.position.z; }

void Update()
{
    float distance = transform.position.z - startingPoint;
    if (distance > 40) {
        if (isOver40) { Debug.Log("Over 40 distance: " + distance); isOver40 = false; }
    }
    else if (distance > 20) {
        if (isOver20) { Debug.Log("Over 20 distance: " + distance); isOver20 = false; }
    }
}
```

### 컴포넌트 가져오기 (`RadiusChange`)
```csharp
myCollider = GetComponent<SphereCollider>();
myCollider.radius = myCollider.radius + 0.01f;   // 콜라이더 크기 변경
```
> 확인 후 컴포넌트의 케밥 메뉴(⋮)에서 Remove Component로 제거합니다.

### 공 따라가는 카메라 (`CameraFollow`)
```csharp
transform.position = new Vector3(0,
    ball.transform.position.y + 3,
    ball.transform.position.z - 14);
```

---

## 3. 입력 처리

### 키보드로 Ground 기울이기 (`GroundMove`)
```csharp
float zRotation = transform.localEulerAngles.z;
zRotation = zRotation - Input.GetAxis("Horizontal") * 0.1f;
transform.localEulerAngles = new Vector3(10, 0, zRotation);
```

### 마우스/터치로 기울이기
```csharp
if (Input.touchCount > 0 || Input.GetMouseButton(0))
{
    if (Input.mousePosition.x < Screen.width / 2)
        transform.localEulerAngles = new Vector3(10, 0, transform.localEulerAngles.z + 0.05f);
    else
        transform.localEulerAngles = new Vector3(10, 0, transform.localEulerAngles.z - 0.05f);
}
```

### Space 키로 점프 (`BallJump`)
```csharp
if (Input.GetKeyDown(KeyCode.Space))
    GetComponent<Rigidbody>().AddForce(Vector3.up * 300);
```

### 공 튀어 오르기
`Physic Material`(BallBounce, Bounciness 0.9)을 만들어 Ball의 Sphere Collider에 적용합니다.

---

## 4. 장애물과 부모-자식 관계

### 장애물 좌우 이동 (`ObstacleMove`)
빈 오브젝트 **Stage**를 만들고 Ground와 Obstacle을 자식으로 넣은 뒤, `GroundMove`는 Stage에 붙입니다.
부모를 기준으로 움직이도록 `position` 대신 **`localPosition`**을 사용합니다.

```csharp
float newXPosition = transform.localPosition.x + delta;
transform.localPosition = new Vector3(newXPosition,
    transform.localPosition.y, transform.localPosition.z);
if (transform.localPosition.x < -9) delta = 0.01f;
else if (transform.localPosition.x > 9) delta = -0.01f;
```

### 메서드와 매개변수
```csharp
void TestMethod(string name, int a)
{
    float distance = Vector3.Distance(GameObject.Find(name).transform.position, transform.position);
    Debug.Log(name + "까지 거리: " + distance);
}
```

---

## 5. 충돌과 트리거

| 메서드 | 호출 시점 |
|---|---|
| `OnCollisionEnter(Collision)` | 물리적으로 부딪혔을 때 |
| `OnTriggerEnter(Collider)` | `Is Trigger`가 켜진 콜라이더 안으로 들어왔을 때 |

### 충돌 시 힘 주기
```csharp
void OnCollisionEnter(Collision collision)
{
    Vector3 direction = transform.position - collision.gameObject.transform.position;
    direction = direction.normalized * 1000;
    collision.gameObject.GetComponent<Rigidbody>().AddForce(direction);
}
```

### 떨어지면 재시작 (`FailZone`)
- `File → Build Profiles`(Unity 2021: Build Settings)에서 **Add Open Scenes**로 씬을 빌드 목록에 등록합니다.
- Ground를 복사해 **FailZone**을 만들고 Position `(0, -15, 0)`, Rotation `(20, 0, 0)`, Scale `(100, 1, 200)`, `Is Trigger` 체크, Mesh Renderer를 제거합니다.

```csharp
using UnityEngine.SceneManagement;

void OnTriggerEnter(Collider collider)
{
    if (collider.gameObject.name == "Ball")
        SceneManager.LoadScene(0);
}
```

### 코인 먹기 (`CoinTrigger`)
Cylinder로 Coin을 만들고(`Is Trigger` 체크) 스크립트를 붙입니다.
```csharp
void OnTriggerEnter(Collider collider)
{
    if (collider.gameObject.name == "Ball")
        Destroy(gameObject);
}
```

---

## 6. Tag

여러 오브젝트를 하나의 이름으로 묶어 관리합니다. (`Coin`, `Obstacle` 태그 추가)

```csharp
GameObject[] obstacles = GameObject.FindGameObjectsWithTag("Obstacle");
for (int i = 0; i < obstacles.Length; i++)
    Destroy(obstacles[i]);
```
> 빨간 코인(RedCoin)을 먹으면 모든 장애물을 없애는 데 사용합니다.

---

## 7. GameManager

게임 전체를 제어하는 빈 오브젝트 + 스크립트입니다. 다른 스크립트에서 호출하는 방법은 두 가지가 있습니다.

```csharp
// 1) SendMessage: 메서드 이름(문자열)으로 호출
GameObject.Find("GameManager").SendMessage("RestartGame");

// 2) GetComponent: 직접 호출 (메서드가 public이어야 함)
GameManager gm = GameObject.Find("GameManager").GetComponent<GameManager>();
gm.RestartGame();
```

> 필드나 메서드를 **`public`**으로 하면 다른 클래스에서 접근할 수 있고, 필드는 Inspector에도 표시됩니다.

### 코인 개수 표시 (TextMeshPro)
`UI → Text - TextMeshPro`로 텍스트를 만들고, TMP Essentials를 임포트합니다.

```csharp
using TMPro;

public int coinCount = 0;
public TextMeshProUGUI coinText;

void GetCoin()
{
    coinCount++;
    coinText.text = coinCount + "";   // 기본 폰트에 한글이 없어서 숫자만 표시
    Debug.Log("동전 : " + coinCount);
}
```

---

## 8. 돌 던지기와 Prefab

### 공을 향해 날아가는 돌 (`Stone`)
```csharp
transform.position = Vector3.MoveTowards(transform.position, target, 0.01f);
transform.Rotate(new Vector3(0, 0, 5));
```

### 일정 간격으로 실행하기
```csharp
float timeCount = 0;
void Update()
{
    timeCount += Time.deltaTime;
    if (timeCount > 3)
    {
        Instantiate(stone, transform.position, Quaternion.identity);   // 3초마다 돌 생성
        timeCount = 0;
    }
}
```

### Prefab
Hierarchy의 오브젝트를 Project 창으로 드래그하면 **Prefab**(재사용 가능한 오브젝트 원본)이 됩니다.
`public GameObject stone;`에 Prefab을 연결하고 `Instantiate()`로 복제합니다.

---

## 9. 상속

`Shooter`가 `ObstacleMove`를 상속받아 이동과 충돌 코드를 재사용합니다.

```csharp
// ObstacleMove
protected void Update() { /* 좌우 이동 */ }

// Shooter
public class Shooter : ObstacleMove
{
    public GameObject stone;
    float timeCount = 0;

    new void Update()
    {
        base.Update();   // 부모(ObstacleMove)의 Update 호출
        timeCount += Time.deltaTime;
        if (timeCount > 3)
        {
            Instantiate(stone, transform.position, Quaternion.identity);
            timeCount = 0;
        }
    }
}
```

| 키워드 | 의미 |
|---|---|
| `protected` | 자식 클래스에서 접근 가능 |
| `base.` | 부모 클래스의 멤버 호출 |
| `new` | 부모 메서드를 의도적으로 숨김 (경고 제거) |

---

## 참고: Unity 6에서 달라진 점

- **입력:** 기본 입력이 새 Input System이라 `Input.GetAxis`를 쓰면 에러가 납니다. `Project Settings → Player → Active Input Handling`을 **Both**로 바꿔야 합니다.
- **스크립트:** `MonoBehaviour`를 쓰려면 파일 맨 위에 `using UnityEngine;`이 꼭 있어야 합니다.
- **빌드:** `File → Build Settings`가 `File → Build Profiles`로 바뀌었습니다.
- **이동 속도:** `0.01f`처럼 프레임당 값을 쓰면 프레임이 높은 기기에서 더 빠르게 움직입니다. 속도를 일정하게 하려면 `* Time.deltaTime`을 곱합니다.
