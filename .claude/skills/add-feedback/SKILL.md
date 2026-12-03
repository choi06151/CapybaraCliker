---
name: add-feedback
description: IFeedback을 구현하는 새 피드백 컴포넌트를 추가할 때 사용한다. 예 - "피드백 추가", "타격 시 화면 흔들기", "대미지 숫자 띄우기", 클릭/타격 연출 추가 요청.
---

# add-feedback

`IFeedback`을 구현하는 새 피드백 컴포넌트를 파일 하나로 추가한다.

## 먼저 읽을 것

- `CLAUDE.md`
- `Assets/01_Script/InGame/FeedBack/IFeedback.cs`
- `Assets/01_Script/InGame/FeedBack/FeedBackContainer.cs`
- `Assets/01_Script/InGame/FeedBack/` 아래의 기존 피드백 전부 (`Feedbacks/` 하위 폴더 포함)

클릭 정보가 필요하면 `Assets/01_Script/InGame/Click/SClickInfo.cs`, `EClickType.cs`도 읽는다.

## 작업 순서

1. `IFeedback`의 재생 메서드(`Play(SClickInfo clickInfo)`) 매개변수를 확인하고, 새 연출에 필요한 참조와 조절값을 정리한다. 이름이나 시그니처가 이 문서와 다르면 코드를 따른다.
2. `Capybara`, `FeedBackContainer`, `IFeedback`, `GameManager`나 기존 피드백을 바꿔야 만들 수 있으면, **파일을 만들기 전에 멈추고** 무엇을 왜 바꿔야 하는지 알린다. `SClickInfo`에 없는 정보가 필요한 경우도 여기에 해당한다.
3. `Assets/01_Script/InGame/FeedBack/`에 `<이름>FeedBack.cs` **하나만** 만든다. 같은 이름의 파일이 이미 있으면 덮어쓰지 말고 알린다.
4. 검사한다.
   - 서식 검사: `dotnet format Tools/Lint/Lint.csproj --verify-no-changes --severity warn`
   - 다른 파일의 위반이 나오면 고치지 말고 보고만 한다.
   - Unity CLI 연결 확인: `unity status`에 이 프로젝트가 `ready`로 보이는지 본다.
   - 연결돼 있으면 `unity command "script recompile"`을 실행하고, `ready`가 될 때까지 기다린 뒤 `unity command "console get"`으로 Console을 확인한다.
   - 연결이 없으면 **컴파일 미확인**으로 보고한다.

## 구현 규칙

- `Play`는 연출만 한다. 골드, 젬, 파워 등 게임 데이터를 바꾸지 않는다.
- 다른 피드백, `Capybara`, `GameManager`를 참조하지 않는다.
- 조절값은 기본값을 둔 `[SerializeField] private` 필드로 둔다.
- 고정된 참조는 `Awake`에서 한 번만 찾는다. `Play`에서 `GetComponent`나 `Find`를 부르지 않는다.
- 같은 대상에 Tween을 다시 시작하면 이전 Tween을 끊고(`DOKill`) 기준값으로 되돌린 뒤 시작한다. 기준값은 `Awake`에서 저장한다.
- 오브젝트가 사라질 때 남은 Tween을 `OnDestroy`에서 정리한다.
- 필수 Inspector 칸이 비어 있으면 조용히 건너뛰지 않는다. `Awake`에서 어느 오브젝트의 어느 칸이 비었는지 `Debug.LogError(..., this)`로 알리고 컴포넌트를 끈다. `Play`는 `enabled`를 확인한다. 기존 피드백이 말없이 `return`하더라도 따라 하지 않는다.
- 직접 클릭과 자동 클릭(`clickInfo.ClickType`)의 연출 차이가 필요한지 확인한다.
- `CLAUDE.md`의 코드 규칙을 지킨다: 클래스 위에 역할 한 줄, 메서드 단계마다 한국어 주석, Unity 메서드에도 `private`, 과한 추상화 금지.
- 씬과 프리팹은 건드리지 않는다. 붙이고 연결하는 일은 사용자에게 안내한다.

## 보고할 것

- 새 파일 경로
- 기존 파일 변경 여부
- 서식 검사 결과
- Console 확인 여부와 결과 (확인하지 못했으면 "컴파일 미확인")
- 붙일 오브젝트: `FeedBackContainer`가 있는 오브젝트 자신 또는 그 자식 (컨테이너가 `GetComponentsInChildren<IFeedback>()`로 찾는다)
- Inspector에서 연결할 칸
- Play에서 확인할 동작 (직접 클릭과 자동 클릭 각각)
