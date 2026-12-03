---
paths:
  - "Assets/01_Script/InGame/**"
  - "Assets/01_Script/UI/**"
---

## 인게임 구조

스크립트는 Assets/01_Script 아래 Core, InGame, OutGame, UI 폴더로 나눈다.

### 클릭 흐름

- Clicker(손 클릭)와 AutoClicker(오리)가 SClickInfo(Damage, HitPoint, ClickType)를 만들어 Capybara.Hit(SClickInfo)을 부른다.
- ClickType은 EClickType.Manual(손 클릭)과 EClickType.Auto(오리 공격) 둘이다. 오리는 위치가 따로 없어 HitPoint에 카피바라 위치를 넣는다.
- Capybara.Hit은 GameManager.GetGold로 골드를 올리고 FeedBackContainer.PlayAllFeedBacks로 연출을 재생한다. 연출이 아닌 게임 데이터 변경은 Hit에서만 한다.
- GameManager는 클릭 파워, 자동 파워, 골드, 젬을 들고 있고 골드·젬이 바뀔 때만 OnGoldChanged, OnGemChanged 이벤트를 보낸다. UI_Currency는 이 이벤트를 구독해 바뀔 때만 텍스트를 고친다. 골드 숫자는 NumberExtension의 ToFormattedString()으로 1.50K, 2.30M처럼 줄여 적는다.

### 피드백

- 피드백은 IFeedback.Play(SClickInfo)를 구현하는 컴포넌트다. 파일은 Assets/01_Script/InGame/FeedBack/Feedbacks에 <이름>FeedBack.cs로 둔다.
- Capybara 오브젝트의 FeedBackContainer가 자신과 자식의 IFeedback을 Awake에서 한 번 모아 클릭마다 모두 재생한다. 새 피드백은 이 오브젝트나 그 자식에 붙이면 코드 수정 없이 재생된다.
- 피드백은 연출만 한다. 골드 등 게임 데이터를 바꾸지 않고, 다른 피드백, Capybara, GameManager를 참조하지 않는다.
- 같은 대상에 Tween을 다시 시작하면 이전 Tween을 끊고 기준값에서 시작한다. 필수 Inspector 칸이 비어 있으면 Debug.LogError를 남기고 컴포넌트를 끈다.
- 손 클릭과 오리 공격은 연출 강도를 다르게 한다. ScaleFeedBack, TiltFeedBack, CameraShakeFeedBack, SoundFeedBack은 오리일 때 비율을 곱해 약하게, FlashFeedBack은 기본으로 오리에서 건너뛴다.
- 새 피드백을 만들 때는 .claude/skills/add-feedback을 쓴다.

### 풀링과 팩토리

- 대미지 숫자(DamageFloater)와 이펙트는 LeanPool로 재사용한다. Instantiate와 Destroy 대신 FeedBackFactory.CreateDamageFloater, FeedBackFactory.CreateEffect로 꺼내고, 끝나면 LeanPool.Despawn으로 돌려보낸다.
- 풀에서 재사용되므로 색, 크기처럼 바뀌는 값은 꺼낼 때마다 처음 상태로 되돌린다.
- DamageFloater는 Show(SClickInfo)로 HitPoint에 "+" + ToFormattedString() 대미지를 띄운다. 손 클릭은 흰색·크기 1, 오리 공격은 하늘색·크기 0.85다.

### 정렬 레이어

- Sorting Layer는 아래에서 위로 Default, Capybara, Effect 순서다.
- Default는 Stage 배경과 장식, Capybara는 카피바라와 오리, Effect는 대미지 숫자와 파티클 이펙트다. 이펙트는 카피바라에 가려지지 않아야 하므로 항상 Effect에 둔다.
- 외부 이펙트 에셋(Assets/Lana Studio)은 직접 고치지 않고 Assets/02_Prefab/Ingame에 Variant를 만들어 Effect 레이어로 바꿔 쓴다.
