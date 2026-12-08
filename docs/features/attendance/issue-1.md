# 이슈 1. 출석 팝업에서 7일 보상 보기

> 상태: Green (EditMode 통과)
> 참고: `AttendanceRewardSpec.ToCurrency` 시나리오 2개는 기존 `Currency` 생성자가 이미 예외를 던져 처음부터 통과한다 (회귀 방지용으로 남긴다).

테스트 파일: `Assets/01_Script/Tests/Editor/Attendance/AttendanceRewardTableTests.cs`

## 시그니처

### Domain: AttendanceRewardTable — 새로 만듦 (`Assets/01_Script/OutGame/Attendance/Domain/AttendanceRewardTable.cs`)

```csharp
// 7일치 보상 기획 값을 검증해 차수별로 들고 있는 읽기 전용 표 (UnityEngine을 참조하지 않는다)
public sealed class AttendanceRewardTable
{
    // specs: AttendanceRewardTableSO.Specs를 그대로 넘긴다
    public AttendanceRewardTable(IReadOnlyList<AttendanceRewardSpec> specs);

    // 차수(1~7)에 맞는 보상을 재화 값으로 돌려준다
    public Currency GetReward(int day);
}
```

- 생성 성공: 1~7일차가 한 번씩 있고 모든 줄의 `ToCurrency()`가 통과한다.
- 생성 실패 (호출한 쪽의 잘못이라 예외):
  - `specs`가 `null`: `ArgumentNullException`
  - `InvalidOperationException`, 메시지에 문제 차수를 담는다:
    - 줄이 `null`: 비어 있는 줄
    - 차수가 1~7 밖: 그 차수 값
    - 차수가 겹침: 겹친 차수
    - 빠진 차수가 있음: 빠진 차수 (어느 차수가 빠졌는지 알린다)
  - 금액이 음수·NaN·무한대, 정의되지 않은 재화 종류: `Currency`가 던지는 `ArgumentOutOfRangeException`이 그대로 올라온다.
- `GetReward(day)`: 차수가 1~7 밖이면 `ArgumentOutOfRangeException`.
- 경계: 1일차와 7일차는 통과하고, 0일차와 8일차는 예외다.

### Domain: AttendanceRewardSpec — 이미 있음, 바꾸지 않음

`Day`, `CurrencyType`, `Amount`, `ToCurrency()`. 음수·NaN이면 `ToCurrency()`가 `Currency` 생성자의 예외를 던진다.

### Domain: AttendanceRewardTableSO, AttendanceSlotState — 이미 있음, 바꾸지 않음

### Manager: AttendanceManager — 이미 있음, 내부만 바꿈

- `LoadRewards()`와 `_rewards` 딕셔너리를 지우고 `AttendanceRewardTable`을 `Awake`에서 만들어 쓴다.
- `public Currency GetReward(int day)`의 시그니처는 그대로이고 `AttendanceRewardTable.GetReward`에 위임한다. 범위 밖 예외가 `KeyNotFoundException`에서 `ArgumentOutOfRangeException`으로 바뀐다.
- 표가 연결되지 않았을 때 던지는 `InvalidOperationException`은 그대로 둔다.

### UI — 이미 있음, 바꾸지 않음

`UI_AttendanceButton`, `UI_AttendancePopup`, `UI_AttendanceSlot`. 이 이슈의 Play 확인 대상이다.

## 테스트 시나리오

### 정상

- [x] [정상] AttendanceRewardTable 생성 — 차수가 1부터 7까지 한 번씩 있으면 예외 없이 만들어진다
- [x] [정상] AttendanceRewardTable 생성 — 줄 순서가 뒤섞여 있어도 예외 없이 만들어진다
- [x] [정상] AttendanceRewardTable.GetReward — 차수 3의 보상이 젬 5이면 젬 5를 돌려준다
- [x] [정상] AttendanceRewardTable.GetReward — 차수 1의 보상이 골드 100이면 골드 100을 돌려준다

### 경계

- [x] [경계] AttendanceRewardTable.GetReward — 마지막 차수인 7일차를 물으면 그 차수의 보상을 돌려준다
- [x] [경계] AttendanceRewardTable 생성 — 보상 금액이 0인 줄이 있어도 예외 없이 만들어진다

### 예외

- [x] [예외] AttendanceRewardTable 생성 — 줄 목록이 null이면 ArgumentNullException이 난다
- [x] [예외] AttendanceRewardTable 생성 — 줄 중에 null이 있으면 InvalidOperationException이 난다
- [x] [예외] AttendanceRewardTable 생성 — 차수가 0인 줄이 있으면 0을 담은 InvalidOperationException이 난다
- [x] [예외] AttendanceRewardTable 생성 — 차수가 8인 줄이 있으면 8을 담은 InvalidOperationException이 난다
- [x] [예외] AttendanceRewardTable 생성 — 같은 차수가 두 번 있으면 겹친 차수를 담은 InvalidOperationException이 난다
- [x] [예외] AttendanceRewardTable 생성 — 차수 4가 빠져 있으면 4를 담은 InvalidOperationException이 난다
- [x] [예외] AttendanceRewardTable 생성 — 보상 금액이 음수인 줄이 있으면 ArgumentOutOfRangeException이 난다
- [x] [예외] AttendanceRewardTable 생성 — 보상 금액이 NaN인 줄이 있으면 ArgumentOutOfRangeException이 난다
- [x] [예외] AttendanceRewardTable 생성 — 보상 금액이 무한대인 줄이 있으면 ArgumentOutOfRangeException이 난다
- [x] [예외] AttendanceRewardTable.GetReward — 차수 0을 물으면 ArgumentOutOfRangeException이 난다
- [x] [예외] AttendanceRewardTable.GetReward — 차수 8을 물으면 ArgumentOutOfRangeException이 난다
- [x] [예외] AttendanceRewardSpec.ToCurrency — 금액이 음수이면 ArgumentOutOfRangeException이 난다
- [x] [예외] AttendanceRewardSpec.ToCurrency — 금액이 NaN이면 ArgumentOutOfRangeException이 난다

## Play로 확인

- Given GameScene에서 로그인한 상태로 시작했고, When HUD의 출석 버튼을 누르면, Then 팝업이 열리고 7개 칸에 차수와 보상 종류·금액이 표 값대로 보인다.
- Given 팝업이 열려 있고, When 닫기 버튼을 누르면, Then 팝업이 닫힌다.
- Given 받은 기록이 없고, When 팝업을 열면, Then 1일차 칸만 강조(Highlight)되고 나머지 칸은 잠긴 모습이다.
- Given 팝업이 열려 있고, When 카피바라 위치를 눌러도, Then 골드가 늘지 않는다 (UI 위 입력은 클릭으로 세지 않는다).
