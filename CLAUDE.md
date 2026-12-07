# CLAUDE.md

## 게임

세로 화면(1080×2400) 2D 클리커다. 카피바라를 눌러 골드를 벌고, 골드로 업그레이드를 산다. Unity 6000.3.22f1과 URP 2D Renderer를 기준으로 하며, 씬은 Assets/00_Scene/GameScene.unity 하나다.

## 범위

- 만드는 것: 카피바라 클릭, 오리 자동 공격, 골드와 젬, 손맛 연출과 대미지 플로터, 대미지 플로터·이펙트 오브젝트 풀링(LeanPool), 업그레이드 5종, 이메일 로그인과 회원가입, 출석체크 7칸, 게임 서버 저장
- 만들지 않는 것: 피버, 동료 3종과 동료 탭, 상점·결제·광고, 룰렛·퀘스트, 랭킹·공지·펀챗, 소셜 로그인, 보너스 카피바라, 통계 화면
- 요청에 없는 기능은 추가하지 않는다.

## 용어

| 기획의 말 | 코드 이름 |
| --- | --- |
| 카피바라 | Capybara |
| 오리의 자동 공격 | AutoClicker |
| 골드·젬 | CurrencyType.Gold, CurrencyType.Gem |
| 재화 | Currency |
| 클릭 파워·자동 파워 | ClickPower, AutoPower |
| 업그레이드 | UpgradeType, UpgradeSpec |
| 계정 | Account, PlayerId |
| 출석 | AttendanceManager |

## 파일 자리

- 새 에셋은 Assets 아래의 기존 번호 폴더에 둔다. 스크립트는 Assets/01_Script, 기획 값은 Assets/07_Data에 둔다.
- 프리팹은 Assets/02_Prefab의 Ingame(Stage, Capybara, Duck, DamageFloater)과 UI(HUD, UI_UpgradeItem, UI_Login, UI_AttendancePopup)로 나눈다. Assets/04_Animation의 클립과 Animator Controller는 요청 없이 고치지 않는다.
- GameScene의 Hierarchy는 --- Manager ---, --- Click ---, --- Game ---, --- UI --- 네 묶음이다. 새 오브젝트도 맞는 묶음 아래에 둔다. Main Camera와 Global Light 2D는 묶음 밖에, BGM은 Manager 아래에, EventSystem은 UI 아래에 있다.
- Stage, Capybara, Duck 프리팹은 --- Game --- 아래에 있다. Capybara의 루트에 Box Collider 2D가 있고 자식 Visual에 Sprite Renderer와 Animator가 있다.
- Unity가 생성한 파일과 폴더(*.csproj, *.sln, Library, Temp, Logs, UserSettings)는 손으로 고치지 않는다. 씬·프리팹 수정과 에셋 이동은 Unity Editor에서 하고 .meta 파일은 에셋과 함께 관리한다.

## UI

- 제공 UI 프리팹과 자식 이름을 그대로 사용한다. 코드로 UI를 새로 만들지 않는다.
- uGUI와 TextMeshPro를 사용한다. 기본 TMP 글꼴 대신 Assets/06_Font의 LILITAONE-REGULAR와 ONE-Mobile-POP SDF 에셋을 쓰고 세로 화면에서 배치를 확인한다.

## 입력

- 신형 Input System만 쓴다. 누름은 Pointer.current로 받고 Input.GetMouseButtonDown은 쓰지 않는다.
- 액션 파일은 Assets/Settings/InputSystem_Actions.inputactions다. uGUI의 EventSystem에는 InputSystemUIInputModule을 쓴다.

## 코드 규칙

Microsoft .NET 코딩 컨벤션을 따른다.

| 대상 | 규칙 | 예 |
| --- | --- | --- |
| 클래스·메서드·프로퍼티·이벤트 | PascalCase | Capybara, Hit, ClickPower |
| private 필드 | _camelCase | _clickPower |
| 매개변수·지역 변수 | camelCase | damage |
| const·static readonly | PascalCase | MaxLevel |
| 인터페이스 | I + PascalCase | IFeedback |
| 들여쓰기 | 공백 4칸 | |
| 중괄호 | 새 줄에서 연다 | |

Unity에서 더 지키는 것:

- 인스펙터로 내보낼 필드는 [SerializeField] private _camelCase로 쓴다. public 필드를 쓰지 않는다.
- Awake, Update 같은 Unity 메서드에도 private을 적는다.
- 코드에 한국어 주석을 단다. 클래스 위에 무엇을 하는 클래스인지 한 줄, 메서드 안에는 단계마다 한 줄을 적는다.

## 작업 방식

- 요청받은 범위 밖의 파일을 고치지 않는다.
- 코드를 고친 뒤에는 Console에 컴파일 오류가 없는지 확인한다.

## 설계

- 추상화는 과하게 하지 않는다. 지금 요청에 필요한 만큼만 만들고, 구현체가 하나뿐인 인터페이스·기반 클래스·매니저 계층을 미리 만들지 않는다.
- 같은 코드가 세 곳 이상에서 반복될 때 비로소 공통화를 제안한다.

## 브랜치 작업

- 작업 하나(기능·수정 한 건)마다 main에서 새 브랜치를 만들어 그 안에서만 작업한다. main에 직접 커밋하지 않는다.
- 브랜치 이름은 커밋 type과 맞춘다. 예: feat/capybara-click, fix/gold-overflow
- 작업이 끝나면 main에 병합하고 푸시한다. 병합 전에 사용자에게 확인한다.
- 병합이 끝난 뒤 다른 작업을 시작할 때는 main을 최신으로 받고 새 브랜치를 만든다.

## 컨텍스트 관리

- 새 작업(새 브랜치)을 시작하기 전에 컨텍스트 사용량을 확인한다. 70%를 넘었으면 사용자에게 `/clear`를 안내한다. 다음 작업에 필요한 내용은 CLAUDE.md나 커밋 메시지에 남아 있으므로 대화는 비워도 된다.
- 같은 작업을 하던 중 70%를 넘으면 `/clear` 대신 `/compact`로 압축한다. 압축할 때는 현재 브랜치, 끝난 일, 남은 일, 수정한 파일 목록을 남기도록 지시한다.
- 큰 파일은 필요한 부분만 읽고, 긴 출력은 요약해서 토큰을 아낀다.

## 아웃게임

- Assets/01_Script/OutGame과 Assets/01_Script/UI의 C# 파일을 다룰 때는 .claude/rules/outgame.md를 읽는다.
