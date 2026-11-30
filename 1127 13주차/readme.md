
유니티 파일은 너무 커서 안올라감 -> 결과화면 캡쳐 후 업로드 진행


# 게임 프로그래밍

## 01. Unity 설치

1. unity.com → **Get started** → Student and hobbyist → Student **Sign up** (또는 Personal) → Unity ID 생성/로그인
2. **Download for Windows** → `UnityHubSetup.exe` 실행·설치
3. Hub 로그인 → **Install Unity Editor** (2021.3 LTS) → **Personal 라이선스** 동의
4. **New project** → 3D (Core) → 이름 입력 → **Create project**

| 화면 | 역할 |
|---|---|
| Hierarchy (왼쪽) | 씬의 오브젝트 목록 |
| Scene / Game (가운데) | 편집 뷰 / 실제 게임 화면 |
| Inspector (오른쪽) | 선택 오브젝트 속성 편집 |
| Project / Console (아래) | 에셋 관리 / 로그·오류 |

## 02. RollingBall (물리 예제)

**Scene 뷰 조작:** `Alt`+드래그 회전 · 휠 줌 · `Ctrl+Alt`+드래그 평행이동 · `F` 선택 오브젝트로 시점 이동 · `Ctrl+Z/Y` 실행취소/다시실행 · `QWERTY` 툴 전환
씬 기즈모: 원뿔 클릭으로 방향 바꾸기(X 오른쪽, Y 위), 가운데 사각형 클릭으로 Persp ↔ Iso 전환

**오브젝트 배치** (Cube 생성 → Rename → Transform 설정, 복사는 Duplicate)

| 이름 | Position | Rotation | Scale |
|---|---|---|---|
| Floor | 0, 0, 0 | – | 10, 0.5, 5 |
| Wall01 | -5.3, 4.6, 0 | – | 1, 10, 5 |
| Wall02 | 5.3, 4.6, 0 | – | 1, 10, 5 |
| Wall03 | 0, 4.6, 2 | – | 10, 10, 1 |
| Slope01 | -1, 8.57, 1 | 0, 0, -10 | 8, 0.3, 2 |
| Slope02 | -1.5, 3.9, 1 | 0, 0, -10 | 8, 0.3, 2 |
| Slope03 | -3, 0.35, 1 | 0, 0, -10 | 5, 0.3, 2 |
| Slope04 | 0.9, 6.2, 1 | 0, 0, 8 | 8, 0.3, 2.2 |
| Slope05 | 0.9, 2.2, 1 | 0, 0, 8 | 8, 0.3, 2.2 |
| Ball (Sphere) | -4.4, 9.58, 0.7 | – | 0.4, 0.4, 0.4 |
| Main Camera | 0, 8, -11.9 | 18, 0, 0 | – |
| Directional Light | 0, 0, -11.9 | 10, 0, 0 | – |

**물리·외형**
- Ball → Component → Physics → **Rigidbody** (Use Gravity 체크하면 중력 적용)
- Project → Create → **Physic Material** `Bounce`, Bounciness `0.6` → Ball의 Sphere Collider Material에 지정
- Project → Create → **Material** `Ball`, Albedo 색상 선택 → Ball에 드래그
- **Play**: 공이 경사면을 굴러 내려가며 튕기면 성공

## 03. Character Move

1. 3D 프로젝트 `CharacterMove` 만들기 → Assets → Import Package → Custom Package → `Chapter4 Terrain.unitypackage` 전부 Import
2. Assets/Script에 C# Script `QueryChanController` 생성 → PQchan 프리팹 Open → Script에 연결

```csharp
using UnityEngine;

public class QueryChanController : MonoBehaviour
{
    public float speed = 3.0f;
    public float jumpPower = 6.0f;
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
        Vector3 inputDirection = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
        direction = Vector3.zero;

        if (inputDirection.magnitude > 0.1f)
        {
            transform.LookAt(transform.position + inputDirection);
            direction += transform.forward * speed;
            anim.SetFloat("Speed", direction.magnitude);
        }
        else anim.SetFloat("Speed", 0);

        if (Input.GetButton("Jump"))
        {
            anim.SetTrigger("Jump");
            direction.y += jumpPower;
        }

        controller.Move(direction * Time.deltaTime);
        direction.y += Physics.gravity.y * Time.deltaTime;
    }
}
```

3. **Terrain** 추가 → Terrain Settings에서 Width/Length `100` → Main Camera Position `53, 26.5, -4`, Rotation `41.7, 0, 0`
4. Paint Texture → Edit Terrain Layers → `Grass`(바탕), `Sand` 레이어 추가 → Sand를 Brush Size 20 / Opacity 20으로 칠하기 (`[` `]` 키로 브러시 크기 조절)
5. **Raise or Lower Terrain**으로 산 만들기
6. PQchan을 Hierarchy로 드래그 → Position `50, 0.2, 50`, Main Camera Position `50, 2.5, 46` → **Play** (방향키 이동, Space 점프)

> 자주 저장(`Ctrl+S`)하고 백업해 두기!

**참고:** unity.com · docs.unity3d.com/kr · 『(초보자를 위한) 유니티 5 입문』(한빛미디어)
