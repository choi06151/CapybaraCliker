---
paths:
  - "Assets/01_Script/OutGame/**/*.cs"
  - "Assets/01_Script/UI/**/*.cs"
---

## 아웃게임 구조

아웃게임은 재화, 업그레이드처럼 기능(도메인)마다 같은 다섯 계층으로 나눈다. 새 기능도 이 구조를 따른다.

### 폴더

- 기능마다 Assets/01_Script/OutGame/<기능>/ 폴더를 두고 그 아래를 UseCase, Manager, Domain, Repository로 나눈다. 맡을 파일이 없는 계층은 폴더를 만들지 않는다.
- 화면은 Assets/01_Script/UI/<기능>/에 두고, 폴더 이름은 OutGame의 기능 이름과 같게 한다.
- 기능 사이에 공통으로 쓰는 것은 Assets/01_Script/Core에 둔다. 한 기능의 파일을 다른 기능 폴더에 두지 않는다.

### 다섯 계층

1. Presentation(UI): uGUI 화면이다. 값을 보여 주고 버튼 입력을 받아 아래 계층에 넘기며, 규칙을 계산하거나 상태를 들고 있지 않는다.
2. UseCase: 사용자 행동 하나(구매 등)의 순서를 맡는다. 가능한지 확인하는 CanExecute와 실행하는 Execute를 두고, 상태를 들고 있지 않는다.
3. Manager: 기능의 지금 상태를 들고 있는 싱글턴이다. 상태는 Manager의 메서드로만 바뀌고, 바뀌면 이벤트로 알리며 저장소에 맡긴다.
4. Domain: 값 객체, 엔티티, enum, 기획 값이다. 규칙과 검증을 갖고 있고 다른 계층을 모른다.
5. Repository: 저장하고 불러오는 일만 한다. 규칙을 판단하지 않고, 저장 방식이 바뀌어도 위 계층이 영향을 받지 않게 한다.

### 참조 방향

- 위에서 아래로만 참조한다: UI → UseCase → Manager → Domain · Repository. 아래 계층은 위 계층을 참조하지 않는다.
- 예외 하나: 단순한 읽기나 행동은 UseCase 없이 UI가 Manager를 바로 부른다. 여러 Manager를 엮는 행동만 UseCase를 둔다.
- Manager의 변화는 이벤트로 알린다. UI는 Start에서 구독하고 OnDestroy에서 Instance가 남아 있을 때만 해제한다.
- 기능을 가로지르는 조합은 UseCase가 한다. Manager끼리는 서로 부르지 않고, 다른 기능의 Domain 값 객체는 어느 계층에서나 쓸 수 있다.
- 인게임은 Manager만 부른다. UseCase, Domain, Repository를 직접 참조하지 않는다.

### 구성 요소

- 값 객체(Domain): 만든 뒤 바뀌지 않고 종류와 값이 같으면 같은 값이다. 잘못된 값은 생성자에서 예외로 막고, 숫자를 값 객체로 저절로 바꾸지 않으며, UnityEngine을 참조하지 않는다.
- 엔티티(Domain): 기획 값과 지금 상태를 들고 종류(Type)로 서로를 구별한다. 만들 때 기획 값을 검증하고 상태 변경 규칙(최대 레벨 등)을 스스로 지킨다.
- 읽기 전용 약속(Domain): 엔티티는 IReadOnly<이름>으로만 밖에 내보내서 UI와 UseCase가 상태를 직접 바꾸지 못하게 한다. 상태는 Manager의 TryXxx로만 바뀐다.
- 기획 값(Domain): 한 줄은 Spec 클래스, 목록은 ScriptableObject 테이블이며 Inspector에서 넣고 코드는 읽기만 한다. 이 둘만 UnityEngine을 참조해도 된다.
- 저장소(Repository): 저장 방식이 바뀔 수 있으므로 I<기능>Repository 인터페이스를 두고 구현체(PlayerPrefs 등)를 Manager가 인터페이스로만 쓴다. 도메인 객체를 받고 돌려주며, 깨진 저장값은 처음 상태로 되돌린다.
- 유스케이스(UseCase): CanExecute가 거짓이면 Execute는 아무것도 바꾸지 않는다. 실행은 확인, 비용 지불, 상태 변경 순서로 하고 UseCase 자체는 상태를 저장하지 않는다.
- Manager: SingletonBehavior를 상속하고 Awake에서 base.Awake() 뒤에 Instance가 자신인지 확인한다. 파워처럼 다른 상태에서 구해지는 값은 저장하지 않고 읽을 때마다 계산한다.

### 화면 표시

- 숫자는 NumberExtension의 ToFormattedString()으로 1.50K, 2.30M처럼 줄여 적는다. 값 객체는 자신의 ToFormattedString()을 쓴다.
- 값이 바뀔 때만 텍스트를 고친다. 처음 값은 Start에서 한 번 표시한다.
