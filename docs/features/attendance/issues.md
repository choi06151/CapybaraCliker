# 출석체크 이슈

`prd.md`를 수직 슬라이스로 나눴다. 각 이슈는 위 계층(UI)부터 아래 계층(Domain, Repository)까지 필요한 만큼만 끝까지 만들고, 하나만 끝내도 화면에서 보여 줄 수 있는 동작이 있다. 앞 이슈의 결과를 쓰는 순서로 놓았다.

- 완료 조건은 Given-When-Then으로 적고, 확인 방법을 두 갈래로 나눴다.
  - **EditMode 테스트**: `Assets/01_Script/Tests/Editor`의 테스트로 자동 확인한다.
  - **Play로 확인**: MonoBehaviour, 씬, 프리팹, 시간 경과가 필요해 EditMode로 확인할 수 없다. 직접 Play해서 본다.
- 이슈마다 브랜치를 새로 만든다 (예: `feat/attendance-popup`).
- 현재 `feat/attendance`에 스크립트가 먼저 들어가 있다. 그 코드를 이 이슈들에 나눠 담고, 씬 연결과 Play 확인은 해당 이슈에서 끝낸다.

| # | 제목 | 화면에서 보이는 것 |
| --- | --- | --- |
| 1 | 출석 팝업에서 7일 보상 보기 | 버튼을 누르면 7일치 보상이 보이고 1일차가 강조된다 |
| 2 | 오늘 출석 보상 받기 | 받기를 누르면 재화가 늘고 칸에 체크가 뜬다 |
| 3 | 출석 기록 저장 (계정별) | 게임을 다시 켜도 받은 칸이 그대로다 |
| 4 | 다음 날 이어서 받기 (결석·7일 순환) | 다음 날 열면 다음 차수가 강조되고, 7일 뒤에는 1일차로 돌아간다 |
| 5 | HUD 빨간 점과 날짜 변경 반영 | 받을 보상이 있으면 빨간 점이 보이고 자정에 바뀐다 |

---

## 이슈 1. 출석 팝업에서 7일 보상 보기

### 설명

HUD의 출석 버튼을 누르면 팝업이 열리고, 1~7일차 보상(골드·젬)이 칸마다 보인다. 아직 받은 기록이 없으므로 1일차 칸만 받을 수 있는 칸으로 강조된다. 닫기 버튼으로 닫는다.

범위:
- Domain: `AttendanceRewardSpec`, `AttendanceRewardTableSO`, `AttendanceSlotState`
- Manager: `AttendanceManager`가 보상 표를 검증해 들고 있고 `GetReward(day)`로 돌려준다
- UI: `UI_AttendanceButton`, `UI_AttendancePopup`, `UI_AttendanceSlot`
- 씬·프리팹: 보상 표 에셋(`Assets/07_Data`), `--- Manager ---` 아래 `AttendanceManager`, `--- UI ---` 아래 비활성 `UI_AttendancePopup`, HUD의 `AttendanceButton` 연결

### 완료 조건

**EditMode 테스트**

- Given 보상 표에 1~7일차가 한 번씩 있고, When 보상 표를 검증하면, Then 통과한다.
- Given 보상 표에 차수가 겹치거나 빠졌거나 1~7 밖이면, When 검증하면, Then 어떤 차수가 문제인지 담은 예외가 난다.
- Given 금액이 음수이거나 NaN인 보상 줄이 있으면, When `ToCurrency()`를 부르면, Then 예외가 난다.

**Play로 확인**

- Given GameScene에서 로그인한 상태로 시작했고, When HUD의 출석 버튼을 누르면, Then 팝업이 열리고 7개 칸에 차수와 보상 종류·금액이 표 값대로 보인다.
- Given 팝업이 열려 있고, When 닫기 버튼을 누르면, Then 팝업이 닫힌다.
- Given 받은 기록이 없고, When 팝업을 열면, Then 1일차 칸만 강조(Highlight)되고 나머지 칸은 잠긴 모습이다.
- Given 팝업이 열려 있고, When 카피바라 위치를 눌러도, Then 골드가 늘지 않는다 (UI 위 입력은 클릭으로 세지 않는다).

---

## 이슈 2. 오늘 출석 보상 받기

### 설명

팝업의 받기 버튼을 누르면 오늘 차수의 보상이 지급되고, 그 칸에 체크가 뜨며, 같은 날에는 다시 받을 수 없다. 이 이슈의 기록은 게임을 끄면 사라진다(저장은 이슈 3).

범위:
- Domain: `Attendance` 엔티티(`CanClaim`, `GetNextDay`, `GetSlotState`, `TryClaim`), `IReadOnlyAttendance`
- Manager: `AttendanceManager.Today`, `CanClaim`, `Record`, `TryClaim`, `OnAttendanceChanged`
- UseCase: `ClaimAttendanceUseCase` (확인 → 출석 기록 → 보상 지급 순서)
- UI: 받기 버튼, 안내 글, 받은 칸의 체크

### 완료 조건

**EditMode 테스트**

- Given 한 번도 받지 않은 기록이고, When 오늘 받으면, Then 1일차로 기록되고 마지막 받은 날짜가 오늘이 된다.
- Given 오늘 이미 받은 기록이고, When 같은 날 다시 받으면, Then 거절되고 기록은 바뀌지 않는다.
- Given 오늘 1일차를 받은 기록이고, When 칸 상태를 물으면, Then 1일차는 받음, 2일차 이후는 잠김이다.
- Given 받은 기록이 없고, When 1일차 칸 상태를 물으면, Then 받을 수 있음이다.

**Play로 확인**

- Given 팝업에서 1일차가 강조되어 있고, When 받기 버튼을 누르면, Then HUD의 골드(또는 젬)가 1일차 보상만큼 늘고 1일차 칸에 체크가 뜬다.
- Given 방금 보상을 받았고, When 팝업을 보면, Then 받기 버튼이 눌러지지 않고 「이미 받았습니다」 안내가 보인다.
- Given 보상을 받은 직후, When 받기 버튼을 빠르게 두 번 눌러도, Then 보상은 한 번만 지급된다.
- Given 젬 보상 차수에서, When 받으면, Then 골드가 아니라 젬이 늘어난다.

---

## 이슈 3. 출석 기록 저장 (계정별)

### 설명

출석 기록(마지막으로 받은 차수와 날짜)을 계정(이메일)마다 따로 저장해, 게임을 다시 켜도 받은 칸이 그대로 보인다. 저장은 `IAttendanceRepository` 뒤에 두어 서버 저장으로 바꿀 때 위 계층이 영향을 받지 않게 한다.

범위:
- Repository: `IAttendanceRepository`, `PlayerPrefsAttendanceRepository`(이메일별 키 하나에 「차수:날짜」)
- Manager: Awake에서 로그인한 이메일로 저장소를 만들어 불러오고, `TryClaim` 성공 때 저장한다
- 로그인한 이메일이 없으면 저장 없이 경고만 남긴다

### 완료 조건

**EditMode 테스트**

- Given 저장소에 기록을 저장했고, When 같은 이메일로 불러오면, Then 같은 차수와 날짜가 돌아온다.
- Given 저장된 값이 없으면, When 불러오면, Then 처음 상태(0, 날짜 없음)다.
- Given 저장된 값이 깨졌거나(숫자가 아님, 칸 수가 다름) 규칙에 맞지 않으면(차수 8, 받았는데 날짜 없음), When 불러오면, Then 처음 상태로 되돌아온다.
- Given 이메일 A와 B가 있고, When A로 저장한 뒤 B로 불러오면, Then B는 처음 상태다.
- Given 이메일이 비어 있으면, When 저장소를 만들면, Then 예외가 난다.

**Play로 확인**

- Given 오늘 1일차를 받았고, When 게임을 끄고 다시 로그인해 팝업을 열면, Then 1일차 체크가 그대로 있고 받기 버튼이 막혀 있다.
- Given 계정 A로 받았고, When 로그아웃 후 계정 B로 로그인해 팝업을 열면, Then B는 받지 않은 상태로 보인다.
- Given 로그인 없이 GameScene을 열었고, When 팝업에서 받으면, Then 경고가 Console에 남고 동작은 하지만 다시 켜면 기록이 없다.

---

## 이슈 4. 다음 날 이어서 받기 (결석·7일 순환)

### 설명

날짜가 바뀌면 다음 차수를 받을 수 있다. 하루를 빼먹어도 진행은 유지되고, 7일차를 받은 다음 날은 1일차로 돌아간다. 기기 시계를 과거로 돌려도 다시 받을 수 없다. 날짜 기준은 기기 UTC 날짜다.

범위:
- Domain: `Attendance`의 날짜 규칙(진행 유지, 순환, 시계 되돌림 거절), 주기가 끝난 다음 날의 칸 상태
- Manager: `Today`는 기기 UTC 날짜로 센 날 수

### 완료 조건

**EditMode 테스트**

- Given 어제 1일차를 받았고, When 오늘 받으면, Then 2일차다.
- Given 닷새 전에 3일차를 받았고, When 오늘 받으면, Then 4일차다 (진행 유지).
- Given 어제 7일차를 받았고, When 오늘 받으면, Then 1일차다.
- Given 어제 7일차를 받았고, When 오늘 칸 상태를 물으면, Then 1일차는 받을 수 있음이고 7일차는 잠김이다 (모든 칸이 처음으로 돌아간다).
- Given 오늘 7일차를 받았고, When 칸 상태를 물으면, Then 1~7일차 모두 받음이다.
- Given 마지막으로 받은 날짜가 내일이고, When 오늘 받으려 하면, Then 거절된다 (시계 되돌림).

**Play로 확인**

- Given 어제 2일차까지 받은 기록을 PlayerPrefs에 넣어 두고(또는 기기 날짜를 하루 뒤로 옮기고), When 팝업을 열면, Then 1~2일차는 체크, 3일차가 강조된다.
- Given 나흘 전에 2일차까지 받은 기록이 있고, When 팝업을 열면, Then 1~2일차는 체크, 3일차가 강조된다 (결석해도 처음으로 돌아가지 않는다).
- Given 어제 7일차를 받은 기록이 있고, When 팝업을 열면, Then 체크가 모두 사라지고 1일차가 강조된다.
- Given 기기 날짜를 받은 날보다 과거로 돌렸고, When 팝업을 열면, Then 받기 버튼이 막혀 있다.

---

## 이슈 5. HUD 빨간 점과 날짜 변경 반영

### 설명

오늘 받을 보상이 있으면 HUD의 출석 버튼에 빨간 점(RedDot)을 보이고, 받으면 끈다. 게임이 켜진 채 자정(UTC)이 지나면 빨간 점과 열린 팝업이 새 날짜 기준으로 바뀐다.

범위:
- UI: `UI_AttendanceButton`이 `OnAttendanceChanged`와 날짜 변경을 받아 RedDot을 켜고 끈다. 팝업은 열릴 때마다 오늘 기준으로 다시 그린다
- 날짜가 바뀐 뒤 받기가 실패하면 화면을 다시 맞춘다

### 완료 조건

**EditMode 테스트**

- Given 오늘 받은 기록이고, When `CanClaim(오늘)`을 물으면, Then 거짓이고 `CanClaim(내일)`은 참이다.
- Given 받은 기록이 없고, When `CanClaim(오늘)`을 물으면, Then 참이다.

**Play로 확인**

- Given 오늘 아직 받지 않았고, When 게임을 시작하면, Then 출석 버튼에 빨간 점이 보인다.
- Given 빨간 점이 보이고, When 팝업에서 보상을 받으면, Then 빨간 점이 사라진다.
- Given 오늘 보상을 받았고 게임을 켜 둔 채, When 기기 날짜가 UTC 자정을 넘기면, Then 새로 고침 없이 빨간 점이 다시 보인다.
- Given 팝업을 연 채 자정을 넘겼고, When 받기를 누르면, Then 새 날짜의 보상이 지급되거나, 받을 수 없다면 화면이 새 날짜 기준으로 다시 그려진다.
- Given 팝업이 닫혀 있다가, When 자정 이후 다시 열면, Then 새 날짜 기준의 칸 상태가 보인다.

---

## 이슈 밖 (이번 분해에 넣지 않음)

PRD의 Out of Scope(서버 저장·서버 시간 검증, 보상 2배·결석 복구, 푸시 알림, 이벤트·월간 출석, 신규 연출 에셋)는 이슈로 만들지 않았다.
