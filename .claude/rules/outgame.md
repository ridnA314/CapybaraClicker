---
paths:
  - "Assets/01_Script/OutGame/**/*.cs"
  - "Assets/01_Script/UI/**/*.cs"
---

# 아웃게임 구조

아웃게임은 재화·업그레이드·계정·출석처럼 클릭 한 번과 상관없이 오래 남는 상태와 규칙이다. 새 기능도 아래 구조를 그대로 따른다.

## 폴더

- 도메인(기능)마다 `Assets/01_Script/OutGame/{도메인}/` 폴더를 하나 만들고, 그 안을 계층별 하위 폴더 `2.UseCase`, `3.Manager`, `4.Domain`, `5.Repository`로 나눈다. 쓰지 않는 계층 폴더는 만들지 않는다 (예: 재화에는 `2.UseCase`가 없다).
- 1계층 화면은 `Assets/01_Script/UI/{도메인}/`에 둔다. 클래스 이름은 `UI_`로 시작한다.
- 한 파일에는 클래스 하나(또는 그 클래스의 약속 하나)만 둔다.
- 폴더 이름은 Unity Editor 안에서 바꾼다. 탐색기에서 바꾸면 `.meta`가 따라오지 않는다.

## 다섯 계층

1. **Presentation(UI)**: 프리팹의 uGUI와 TMP에 값을 그리고 버튼 입력을 받는다. 규칙과 저장은 모르고, 바뀐 값을 이벤트로 받아 다시 그린다.
2. **UseCase**: 사용자가 하는 한 가지 일(예: 구매)을 순서대로 처리한다. 매니저 둘 이상에 걸친 일은 여기서 이어 주고, 할 수 있는지(`CanExecute`)와 실행(`Execute`)을 나눠 둔다. 상태는 들지 않는다.
3. **Manager**: 도메인의 현재 상태를 들고 있는 싱글톤이다. 상태를 바꾸는 유일한 입구이며, 바꾼 뒤 저장소에 저장하고 변경 이벤트를 한 번 낸다. 저장하지 않는 한 번뿐인 사건(예: 룰렛의 뽑힌 칸)은 상태 변경 이벤트와 따로 사건 이벤트로 낼 수 있다 (예: `RouletteManager.OnSpun`).
4. **Domain**: 값 객체, 엔티티, 저장소 약속(인터페이스), 기획 값 같은 규칙의 핵심이다. Unity 화면과 저장 방식을 모르는 순수한 코드로 둔다.
5. **Repository**: 저장소 약속의 구현이다. 어디에 어떻게 저장하는지(PlayerPrefs, 서버 등)만 알고, 규칙은 갖지 않는다.

## 참조 방향

- 위에서 아래로만 참조한다: Presentation → UseCase → Manager → Domain, Repository → Domain. 아래 계층은 위 계층을 알지 못한다. 이벤트는 위로 알리지만, 누가 구독하는지는 모른다.
- Presentation은 UseCase를 거치는 것이 기본이다. 예외로 값을 읽고 변경 이벤트를 구독하는 일은 Manager를 바로 쓰고, 이때 Domain은 읽기 전용 약속으로만 받는다.
- 인게임(`Assets/01_Script/InGame`)도 아웃게임을 Manager로만 읽고 바꾼다. Domain의 값 객체는 인자로 주고받을 수 있다.
- 예외로 Manager는 자기 도메인의 Repository 구현을 `Awake`에서 만든다. 만든 뒤에는 Domain의 약속 타입으로만 들고 쓴다.
- 예외로 Domain은 다른 도메인의 Domain 값(값 객체, 종류 enum)을 쓸 수 있다. Manager·UseCase·Repository는 쓰지 않는다.
- Manager끼리는 서로 부르지 않는다. 둘을 엮는 일은 UseCase가 한다.

## 구성 요소

- **값 객체**(Domain): 불변이고, 만들 때 말이 되는 값인지 검사해 잘못된 값은 만들어지지 않게 한다. 값이 같으면 같은 것으로 비교한다. 계산 결과도 값 객체로 돌려준다 (예: `Currency`).
- **엔티티**(Domain): 종류나 ID로 구별하고 상태(레벨 같은 것)를 가진다. 상태를 바꾸는 방법은 엔티티 안에만 두고 바꿀 수 없는 값은 `private set`으로 막는다. 바깥에는 `IReadOnly...` 약속으로 읽기만 내어 준다 (예: `Upgrade`, `IReadOnlyUpgrade`).
- **기획 값**(Domain): 숫자와 이름은 `07_Data`의 ScriptableObject에서 읽기만 하고 코드에 박지 않는다. 빠졌거나 겹친 값은 Manager가 시작할 때 예외로 알린다.
- **저장소**: 약속(`I...Repository`)은 Domain에, 구현(`PlayerPrefs...Repository`)은 Repository에 둔다. 불러올 때 값이 없거나 깨졌으면 예외 대신 기본값으로 돌려주고, 저장은 바뀐 항목만 한다.
- **유스케이스**: 도메인 규칙을 새로 만들지 않고 이미 있는 Manager와 엔티티를 순서대로 부른다. 도중에 실패하면 이미 바꾼 것이 남지 않는지 먼저 확인한 뒤 순서를 정한다.

## 화면

- 화면은 Manager의 이벤트를 `Start`에서 구독하고 `OnDestroy`에서 해제한다. 해제할 때는 Manager가 이미 사라졌을 수 있으니 `null`부터 본다.
- 화면은 `Update`에서 값을 읽지 않고, 이벤트가 올 때만 다시 그린다. 시작할 때는 현재 값으로 한 번 맞춘다.
- 버튼의 활성 여부는 UseCase의 `CanExecute`로 정하고, 누름은 `Execute`로 넘기기만 한다. 결과는 직접 그리지 않고 변경 이벤트로 받는다.
- 재화는 `CurrencyManager`로만 바꾼다. 화면에 보이는 큰 숫자는 `ToFormattedString()`으로 적는다.
