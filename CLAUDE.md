# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 게임

세로 화면 2D 클리커다. 카피바라를 눌러 골드를 벌고, 골드로 업그레이드를 산다.

- Unity `6000.3.22f1`, URP 2D Renderer(`Assets/Settings/Renderer2D.asset`)를 기준으로 한다.
- UI 캔버스 기준 해상도는 1080×2400이다 (`HUD`, `UI_Login`의 Canvas Scaler).
- 씬은 `Assets/00_Scene/LoginScene.unity`와 `Assets/00_Scene/GameScene.unity` 두 개다. 빌드 설정에는 `LoginScene`(0번), `GameScene`(1번) 순서로 들어 있어 게임은 로그인 화면에서 시작한다.

## 범위

- 만드는 것: 카피바라 클릭, 오리 자동 공격, 골드와 젬, 손맛 연출과 대미지 플로터, 이펙트 오브젝트 풀링, 업그레이드 5종, 이메일 로그인과 회원가입, 출석체크 7칸, 피버 모드, 룰렛, 게임 서버 저장
- 만들지 않는 것: 동료 3종과 동료 탭, 상점·결제·광고, 퀘스트, 랭킹·공지·펀챗, 소셜 로그인, 보너스 카피바라, 통계 화면
- 요청에 없는 기능은 추가하지 않는다.

## 용어

| 기획의 말 | 코드 이름 |
| --- | --- |
| 카피바라 | `Capybara` |
| 오리의 자동 공격 | `AutoClicker` |
| 골드·젬 | `CurrencyType.Gold`, `CurrencyType.Gem` |
| 재화 | `Currency` |
| 클릭 파워·자동 파워 | `ClickPower`, `AutoPower` |
| 업그레이드 | `UpgradeType`, `UpgradeSpec` |
| 계정 | `Account`, `PlayerId` |
| 출석 | `AttendanceManager` |
| 피버 | `Fever`, `FeverManager` |
| 룰렛 | `Roulette`, `RouletteManager` |

## 파일 자리

새 에셋은 `Assets/` 아래의 기존 번호 폴더에 둔다.

| 폴더 | 용도 |
| --- | --- |
| `00_Scene` | 씬 |
| `01_Script` | 게임 C# 스크립트 |
| `02_Prefab` | `Ingame/`(Stage, Capybara, Duck, DamageFloater, HitVfx), `UI/`(HUD, UI_UpgradeItem, UI_Login, UI_AttendancePopup, UI_RouletteButton, UI_RoulettePopup) |
| `03_Sprite` | `Ingame/`, `UI/`(`Attendance`, `Icon`, `Login`, `Main`) |
| `04_Animation` | Capybara·Duck의 Animator Controller와 Idle 클립. 요청 없이 고치지 않는다. |
| `05_Audio` | BGM, 클릭 효과음 |
| `06_Font` | TTF/OTF 원본과 TMP SDF 에셋·머티리얼 |
| `07_Data` | 기획 값 |
| `08_Material` | 머티리얼 (예: `HitVfx` 파티클용 `HitVfx.mat`) |
| `Plugins` | 외부 에셋 (`CW/LeanPool` 등). 요청 없이 고치지 않는다. |
| `Settings` | URP/Renderer2D, Volume Profile, Input Actions, 씬 템플릿 |

### GameScene Hierarchy

- 묶음은 `---Manager---`, `---Click---`, `---Game---`, `---UI---`, `---Sound---` 다섯 개다. 새 오브젝트는 맞는 묶음 아래에 둔다.
- `Main Camera`와 `Global Light 2D`는 묶음 밖에 있다.
- `Stage`, `Capybara`, `Duck` 프리팹은 `---Game---` 아래에, `HUD`는 `---UI---` 아래에, `BGM`은 `---Sound---` 아래에 있다.
- EventSystem과 InputSystemUIInputModule은 별도 자식이 아니라 `---UI---` 오브젝트에 직접 붙어 있다.
- `Capybara` 프리팹은 루트에 Box Collider 2D가 있고, 자식 `Visual`에 Sprite Renderer와 Animator가 있다.

### LoginScene Hierarchy

- 묶음은 `---Manager---`, `---UI---` 두 개다. `Main Camera`는 묶음 밖에 있다.
- `UI_Login` 프리팹은 `---UI---` 아래에 있다.
- EventSystem과 InputSystemUIInputModule은 GameScene과 같이 `---UI---` 오브젝트에 직접 붙어 있다.

### Unity 관리 파일

- Unity가 생성하는 파일과 폴더(`*.csproj`, `*.sln`, `Library`, `Temp`, `Logs`, `UserSettings`)는 손으로 고치지 않는다. `.gitignore`도 이들을 커밋에서 뺀다.
- 씬·프리팹 수정과 에셋 이동은 Unity Editor에서 한다. `.meta` 파일은 에셋과 함께 관리한다.

## UI

- 제공된 UI 프리팹과 그 자식 이름을 그대로 사용한다. 코드로 UI를 새로 만들지 않는다.
- uGUI와 TextMeshPro를 사용한다. 기본 TMP 글꼴 대신 `Assets/06_Font`의 `LilitaOne SDF`(원본 `LILITAONE-REGULAR.TTF`)와 `ONE-Mobile-POP SDF`를 쓴다.
- 배치는 세로 화면에서 확인한다.

## 입력

- 신형 Input System만 쓴다 (Player Settings의 Active Input Handling이 Input System 전용). 누름은 `Pointer.current`로 받고 `Input.GetMouseButtonDown`은 쓰지 않는다.
- 프로젝트 전체 액션 파일은 `Assets/Settings/InputSystem_Actions.inputactions`이며 EditorBuildSettings에 등록되어 있다.
- uGUI의 EventSystem에는 InputSystemUIInputModule을 쓴다. GameScene의 이 모듈은 Actions Asset으로 Input System 패키지의 `DefaultInputActions`를 참조한다.

## 코드 규칙

Microsoft .NET 코딩 컨벤션을 따른다.

| 대상 | 규칙 | 예 |
| --- | --- | --- |
| 클래스·메서드·프로퍼티·이벤트 | PascalCase | `Capybara`, `Hit`, `ClickPower` |
| private 필드 | _camelCase | `_clickPower` |
| 매개변수·지역 변수 | camelCase | `damage` |
| const·static readonly | PascalCase | `MaxLevel` |
| 인터페이스 | I + PascalCase | `IFeedback` |
| 들여쓰기 | 공백 4칸 | |
| 중괄호 | 새 줄에서 연다 | |

Unity에서 추가로 지키는 것:

- 인스펙터에 노출할 필드는 `[SerializeField] private _camelCase`로 쓴다. public 필드는 쓰지 않는다.
- `Awake`, `Update` 같은 Unity 메서드에도 `private`을 적는다.
- 코드에는 한국어 주석을 단다. 클래스 위에는 무엇을 하는 클래스인지 한 줄, 메서드 안에는 단계마다 한 줄을 적는다.
- 함수를 나눌 때 과하게 추상화하지 않는다. 다른 곳에서 다시 쓰지 않는 코드는 호출 깊이 1~2단계까지만 분리한다.
- 싱글톤은 `static _instance`와 `Awake` 중복 검사를 직접 쓰지 않고 `Assets/01_Script/Core/SingletonBehaviour.cs`의 `SingletonBehaviour<T>`를 상속한다 (예: `CurrencyManager : SingletonBehaviour<CurrencyManager>`). `Awake`가 필요하면 `protected override`로 쓰고 맨 앞에서 `base.Awake()`를 부른다.
- Manager는 UI를 모른다. Manager 클래스는 UI 스크립트나 uGUI·TMP 컴포넌트를 참조하지 않고, 상태가 바뀌면 `event`로 알린다 (예: `CurrencyManager.OnCurrencyChanged`). UI 쪽이 Manager의 이벤트를 구독하고 값을 읽어 화면을 갱신한다.
- 이펙트 프리팹(대미지 숫자, 타격 이펙트 등)은 `Instantiate`/`Destroy`나 `LeanPool`을 직접 쓰지 않고 `EffectFactory`의 `Create<이름>` 메서드로 만든다. 꺼내기와 반납은 `EffectFactory`가 맡으며, `LeanPool`은 `EffectFactory` 안에서만 쓴다.

## 작업 방식

- 요청받은 범위 밖의 파일은 고치지 않는다.
- 코드를 고친 뒤에는 Console에 컴파일 오류가 없는지 확인한다.

## 저장소 설정

- `.gitattributes`: 텍스트 파일은 자동 감지(`* text=auto`), `.husky/*`는 LF로 고정한다.
- Husky.Net 0.9.1이 로컬 dotnet 도구로 등록되어 있다 (`dotnet-tools.json`). Git 훅은 `.husky/`에 있다.
  - `pre-commit`: `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`을 실행한다. `Assets/01_Script/`의 C# 파일이 `.editorconfig` 규칙(들여쓰기·중괄호·이름)을 어기면 커밋이 막힌다.
  - `commit-msg`: 커밋 메시지는 `type: 설명` 또는 `type(범위): 설명` 형식이어야 한다. type은 `asset`, `build`, `chore`, `ci`, `docs`, `feat`, `fix`, `perf`, `refactor`, `revert`, `style`, `test` 중 하나다.
- 커밋 메시지와 PR 설명에 `Co-Authored-By: Claude …` 같은 Claude 협력 표시를 넣지 않는다.
- 커밋은 작업 단위로 나눈다. 한 커밋에는 한 가지 작업만 담고, 서로 다른 작업이 섞여 있으면 여러 커밋으로 나눈다 (예: 스크립트 추가는 `feat`, 씬·프리팹 적용은 `asset`, 문서는 `docs`).

## 인게임 구조

인게임 코드(`Assets/01_Script/InGame`)를 만들거나 고치기 전에 `.claude/rules/ingame.md`를 읽고 따른다.

## 아웃게임 구조

아웃게임 코드(`Assets/01_Script/OutGame`, `Assets/01_Script/UI`)를 만들거나 고치기 전에 `.claude/rules/outgame.md`를 읽고 따른다.

# 단위테스트
- '4.Domain'이나 명세 코드를 고친 뒤에는 EditMode 테스트를 시행하여 모두 통과해야 끝난 것이다. 테스트가 실패하면 테스트를 고치지 말고 어떤 테스트가 왜 실패했는지 알린다.
- 테스트는 `Assets/01_Script/Tests/Editor`에 둔다.