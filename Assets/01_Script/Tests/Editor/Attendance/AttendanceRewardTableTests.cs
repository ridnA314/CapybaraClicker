using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;

// 출석 보상 기획 값 한 줄과 보상 표가 정해 둔 규칙대로 검사하고 보상을 내어 주는지 확인하는 테스트.
// "올바른 표"는 확정 보상 표 7칸(젬 10 / 젬 20 / 골드 1,000,000 / 젬 50 / 젬 100 / 젬 500 / 젬 1,000)이다.
public class AttendanceRewardTableTests
{
    // 3일차 칸의 번호(0부터).
    private const int ThirdDay = 2;

    // 07_Data에 있는 출석 보상 표 에셋의 경로.
    private const string RewardTableAssetPath = "Assets/07_Data/AttendanceRewardTable.asset";

    // 확정 보상 표 7칸을 새 목록으로 만든다.
    private static List<AttendanceRewardSpec> CreateValidRewards()
    {
        // 1일차부터 7일차까지 순서대로 넣어 돌려준다.
        return new List<AttendanceRewardSpec>
        {
            new AttendanceRewardSpec(CurrencyType.Gem, 10),
            new AttendanceRewardSpec(CurrencyType.Gem, 20),
            new AttendanceRewardSpec(CurrencyType.Gold, 1000000),
            new AttendanceRewardSpec(CurrencyType.Gem, 50),
            new AttendanceRewardSpec(CurrencyType.Gem, 100),
            new AttendanceRewardSpec(CurrencyType.Gem, 500),
            new AttendanceRewardSpec(CurrencyType.Gem, 1000),
        };
    }

    // 정상

    [Test]
    public void 골드_100으로_만들면_CurrencyType은_골드_Amount는_100이다()
    {
        // 준비: 골드 100인 기획 값 한 줄을 만든다.
        AttendanceRewardSpec spec = new AttendanceRewardSpec(CurrencyType.Gold, 100);

        // 실행: 재화 종류와 수량을 읽는다.
        CurrencyType currencyType = spec.CurrencyType;
        double amount = spec.Amount;

        // 확인: 만들 때 넣은 값 그대로여야 한다.
        Assert.That(currencyType, Is.EqualTo(CurrencyType.Gold));
        Assert.That(amount, Is.EqualTo(100).Within(1e-9));
    }

    [Test]
    public void 올바른_표이면_빈_목록을_돌려준다()
    {
        // 준비: 올바른 표를 만든다.
        List<AttendanceRewardSpec> rewards = CreateValidRewards();

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTable.Validate(rewards);

        // 확인: 잘못된 항목이 없어야 한다.
        Assert.That(errors, Is.Empty);
    }

    [Test]
    public void 올바른_표이면_예외_없이_만들어진다()
    {
        // 준비: 올바른 표를 만든다.
        List<AttendanceRewardSpec> rewards = CreateValidRewards();

        // 실행·확인: 보상 표를 만들 때 예외가 없어야 한다.
        Assert.DoesNotThrow(() => new AttendanceRewardTable(rewards));
    }

    [Test]
    public void 올바른_표에서_칸_0이면_젬_10이다()
    {
        // 준비: 올바른 표로 보상 표를 만든다.
        AttendanceRewardTable table = new AttendanceRewardTable(CreateValidRewards());

        // 실행: 칸 0의 보상을 읽는다.
        Currency reward = table.GetReward(0);

        // 확인: 젬 10이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 10)));
    }

    [Test]
    public void 올바른_표에서_칸_2이면_골드_1000000이다()
    {
        // 준비: 올바른 표로 보상 표를 만든다.
        AttendanceRewardTable table = new AttendanceRewardTable(CreateValidRewards());

        // 실행: 칸 2의 보상을 읽는다.
        Currency reward = table.GetReward(ThirdDay);

        // 확인: 골드 1,000,000이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gold, 1000000)));
    }

    [Test]
    public void 생성자로_만든_뒤_원본_목록의_3일차_칸을_바꿔도_만들_때의_값을_돌려준다()
    {
        // 준비: 올바른 표로 보상 표를 만든 뒤 원본 목록의 3일차 칸을 젬 1로 바꾼다.
        List<AttendanceRewardSpec> rewards = CreateValidRewards();
        AttendanceRewardTable table = new AttendanceRewardTable(rewards);
        rewards[ThirdDay] = new AttendanceRewardSpec(CurrencyType.Gem, 1);

        // 실행: 3일차 보상을 읽는다.
        Currency reward = table.GetReward(ThirdDay);

        // 확인: 만들 때의 골드 1,000,000이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gold, 1000000)));
    }

    [Test]
    public void 보상_표_에셋을_검사하면_빈_목록을_돌려준다()
    {
        // 준비: 07_Data의 보상 표 에셋을 읽는다.
        AttendanceRewardTableSO asset = AssetDatabase.LoadAssetAtPath<AttendanceRewardTableSO>(RewardTableAssetPath);
        Assert.That(asset, Is.Not.Null, $"{RewardTableAssetPath}에 보상 표 에셋이 없습니다.");

        // 실행: 에셋의 표를 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTable.Validate(asset.Rewards);

        // 확인: 잘못된 항목이 없어야 한다.
        Assert.That(errors, Is.Empty);
    }

    // 경계

    [Test]
    public void 올바른_표에서_마지막_칸_6이면_젬_1000이다()
    {
        // 준비: 올바른 표로 보상 표를 만든다.
        AttendanceRewardTable table = new AttendanceRewardTable(CreateValidRewards());

        // 실행: 마지막 칸의 보상을 읽는다.
        Currency reward = table.GetReward(Attendance.SlotCount - 1);

        // 확인: 젬 1,000이어야 한다.
        Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 1000)));
    }

    [Test]
    public void 칸_번호가_SlotCount_7이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 올바른 표로 보상 표를 만든다.
        AttendanceRewardTable table = new AttendanceRewardTable(CreateValidRewards());

        // 실행·확인: 칸 번호 SlotCount로 읽으면 범위 밖 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => table.GetReward(Attendance.SlotCount));
    }

    [Test]
    public void 칸이_6개이면_칸_수_항목_하나를_돌려준다()
    {
        // 준비: 마지막 칸을 빼 칸이 6개인 표를 만든다.
        List<AttendanceRewardSpec> rewards = CreateValidRewards();
        rewards.RemoveAt(rewards.Count - 1);

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTable.Validate(rewards);

        // 확인: 칸 수 항목 하나만 있어야 한다.
        Assert.That(errors, Has.Count.EqualTo(1).And.Some.Contains("칸 수"));
    }

    [Test]
    public void 칸이_8개이면_칸_수_항목_하나를_돌려준다()
    {
        // 준비: 올바른 칸 하나를 더해 칸이 8개인 표를 만든다.
        List<AttendanceRewardSpec> rewards = CreateValidRewards();
        rewards.Add(new AttendanceRewardSpec(CurrencyType.Gem, 10));

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTable.Validate(rewards);

        // 확인: 칸 수 항목 하나만 있어야 한다.
        Assert.That(errors, Has.Count.EqualTo(1).And.Some.Contains("칸 수"));
    }

    [Test]
    public void 빈_목록이면_칸_수_항목_하나를_돌려준다()
    {
        // 준비: 칸이 하나도 없는 표를 만든다.
        List<AttendanceRewardSpec> rewards = new List<AttendanceRewardSpec>();

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTable.Validate(rewards);

        // 확인: 칸 수 항목 하나만 있어야 한다.
        Assert.That(errors, Has.Count.EqualTo(1).And.Some.Contains("칸 수"));
    }

    [Test]
    public void Validate는_3일차_수량이_0이면_3일차_수량_항목_하나를_돌려준다()
    {
        // 준비: 3일차 수량만 0인 표를 만든다.
        List<AttendanceRewardSpec> rewards = CreateValidRewards();
        rewards[ThirdDay] = new AttendanceRewardSpec(CurrencyType.Gold, 0);

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTable.Validate(rewards);

        // 확인: 3일차 수량 항목 하나만 있어야 한다.
        Assert.That(errors, Has.Count.EqualTo(1).And.Some.Contains("3일차").And.Some.Contains("수량"));
    }

    [Test]
    public void 모든_칸의_수량이_1이면_빈_목록을_돌려준다()
    {
        // 준비: 재화 종류는 그대로 두고 모든 칸의 수량을 1로 바꾼 표를 만든다.
        List<AttendanceRewardSpec> rewards = CreateValidRewards();
        for (int i = 0; i < rewards.Count; i++)
        {
            rewards[i] = new AttendanceRewardSpec(rewards[i].CurrencyType, 1);
        }

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTable.Validate(rewards);

        // 확인: 잘못된 항목이 없어야 한다.
        Assert.That(errors, Is.Empty);
    }

    [Test]
    public void Validate는_3일차_재화_종류가_CurrencyType_Count이면_3일차_재화_종류_항목_하나를_돌려준다()
    {
        // 준비: 3일차 재화 종류만 Count인 표를 만든다.
        List<AttendanceRewardSpec> rewards = CreateValidRewards();
        rewards[ThirdDay] = new AttendanceRewardSpec(CurrencyType.Count, 1000000);

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTable.Validate(rewards);

        // 확인: 3일차 재화 종류 항목 하나만 있어야 한다.
        Assert.That(errors, Has.Count.EqualTo(1).And.Some.Contains("3일차").And.Some.Contains("재화 종류"));
    }

    [Test]
    public void Validate는_1일차_수량이_0이면_1일차_수량_항목_하나를_돌려준다()
    {
        // 준비: 첫 칸인 1일차 수량만 0인 표를 만든다.
        List<AttendanceRewardSpec> rewards = CreateValidRewards();
        rewards[0] = new AttendanceRewardSpec(CurrencyType.Gem, 0);

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTable.Validate(rewards);

        // 확인: 1일차 수량 항목 하나만 있어야 한다.
        Assert.That(errors, Has.Count.EqualTo(1).And.Some.Contains("1일차 수량"));
    }

    [Test]
    public void Validate는_7일차_수량이_0이면_7일차_수량_항목_하나를_돌려준다()
    {
        // 준비: 마지막 칸인 7일차 수량만 0인 표를 만든다.
        List<AttendanceRewardSpec> rewards = CreateValidRewards();
        rewards[Attendance.SlotCount - 1] = new AttendanceRewardSpec(CurrencyType.Gem, 0);

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTable.Validate(rewards);

        // 확인: 7일차 수량 항목 하나만 있어야 한다.
        Assert.That(errors, Has.Count.EqualTo(1).And.Some.Contains("7일차 수량"));
    }

    // 예외

    [Test]
    public void Validate는_null이면_ArgumentNullException을_던진다()
    {
        // 준비: 비어 있는 표를 둔다.
        List<AttendanceRewardSpec> rewards = null;

        // 실행·확인: null을 검사하면 ArgumentNullException이 나야 한다.
        Assert.Throws<ArgumentNullException>(() => AttendanceRewardTable.Validate(rewards));
    }

    [Test]
    public void Validate는_3일차_칸이_null이면_3일차_칸이_비어_있음_항목_하나를_돌려준다()
    {
        // 준비: 3일차 칸만 null인 표를 만든다.
        List<AttendanceRewardSpec> rewards = CreateValidRewards();
        rewards[ThirdDay] = null;

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTable.Validate(rewards);

        // 확인: 3일차 칸이 비어 있다는 항목 하나만 있어야 한다.
        Assert.That(errors, Has.Count.EqualTo(1).And.Some.Contains("3일차").And.Some.Contains("비어"));
    }

    [Test]
    public void Validate는_3일차_수량이_음수이면_3일차_수량_항목_하나를_돌려준다()
    {
        // 준비: 3일차 수량만 음수인 표를 만든다.
        List<AttendanceRewardSpec> rewards = CreateValidRewards();
        rewards[ThirdDay] = new AttendanceRewardSpec(CurrencyType.Gold, -1);

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTable.Validate(rewards);

        // 확인: 3일차 수량 항목 하나만 있어야 한다.
        Assert.That(errors, Has.Count.EqualTo(1).And.Some.Contains("3일차").And.Some.Contains("수량"));
    }

    [Test]
    public void Validate는_3일차_수량이_NaN이면_3일차_수량_항목_하나를_돌려준다()
    {
        // 준비: 3일차 수량만 NaN인 표를 만든다.
        List<AttendanceRewardSpec> rewards = CreateValidRewards();
        rewards[ThirdDay] = new AttendanceRewardSpec(CurrencyType.Gold, double.NaN);

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTable.Validate(rewards);

        // 확인: 3일차 수량 항목 하나만 있어야 한다.
        Assert.That(errors, Has.Count.EqualTo(1).And.Some.Contains("3일차").And.Some.Contains("수량"));
    }

    [Test]
    public void Validate는_3일차_수량이_무한대이면_3일차_수량_항목_하나를_돌려준다()
    {
        // 준비: 3일차 수량만 무한대인 표를 만든다.
        List<AttendanceRewardSpec> rewards = CreateValidRewards();
        rewards[ThirdDay] = new AttendanceRewardSpec(CurrencyType.Gold, double.PositiveInfinity);

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTable.Validate(rewards);

        // 확인: 3일차 수량 항목 하나만 있어야 한다.
        Assert.That(errors, Has.Count.EqualTo(1).And.Some.Contains("3일차").And.Some.Contains("수량"));
    }

    [Test]
    public void Validate는_3일차_재화_종류가_CurrencyType_마이너스_1이면_3일차_재화_종류_항목_하나를_돌려준다()
    {
        // 준비: 3일차 재화 종류만 정의되지 않은 값(-1)인 표를 만든다.
        List<AttendanceRewardSpec> rewards = CreateValidRewards();
        rewards[ThirdDay] = new AttendanceRewardSpec((CurrencyType)(-1), 1000000);

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTable.Validate(rewards);

        // 확인: 3일차 재화 종류 항목 하나만 있어야 한다.
        Assert.That(errors, Has.Count.EqualTo(1).And.Some.Contains("3일차").And.Some.Contains("재화 종류"));
    }

    [Test]
    public void 칸이_6개이고_3일차_수량이_0이면_칸_수와_3일차_수량_두_항목을_모두_돌려준다()
    {
        // 준비: 마지막 칸을 빼고 3일차 수량을 0으로 바꾼 표를 만든다.
        List<AttendanceRewardSpec> rewards = CreateValidRewards();
        rewards.RemoveAt(rewards.Count - 1);
        rewards[ThirdDay] = new AttendanceRewardSpec(CurrencyType.Gold, 0);

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTable.Validate(rewards);

        // 확인: 칸 수 항목과 3일차 수량 항목이 함께 있어야 한다.
        Assert.That(errors, Has.Count.EqualTo(2).And.Some.Contains("칸 수").And.Some.Contains("3일차"));
    }

    [Test]
    public void 생성자는_null이면_ArgumentNullException을_던진다()
    {
        // 준비: 비어 있는 표를 둔다.
        List<AttendanceRewardSpec> rewards = null;

        // 실행·확인: null로 보상 표를 만들면 ArgumentNullException이 나야 한다.
        Assert.Throws<ArgumentNullException>(() => new AttendanceRewardTable(rewards));
    }

    [Test]
    public void 생성자는_칸이_6개이면_ArgumentException을_던진다()
    {
        // 준비: 마지막 칸을 빼 칸이 6개인 표를 만든다.
        List<AttendanceRewardSpec> rewards = CreateValidRewards();
        rewards.RemoveAt(rewards.Count - 1);

        // 실행·확인: 잘못된 표로 보상 표를 만들면 ArgumentException이 나야 한다.
        Assert.Throws<ArgumentException>(() => new AttendanceRewardTable(rewards));
    }

    [Test]
    public void 생성자는_칸이_6개이고_3일차_수량이_0이면_ArgumentException_메시지에_두_항목이_모두_들어_있다()
    {
        // 준비: 마지막 칸을 빼고 3일차 수량을 0으로 바꾼 표를 만든다.
        List<AttendanceRewardSpec> rewards = CreateValidRewards();
        rewards.RemoveAt(rewards.Count - 1);
        rewards[ThirdDay] = new AttendanceRewardSpec(CurrencyType.Gold, 0);

        // 실행: 잘못된 표로 보상 표를 만들며 나는 예외를 받는다.
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new AttendanceRewardTable(rewards));

        // 확인: 메시지에 칸 수 항목과 3일차 수량 항목이 모두 들어 있어야 한다.
        Assert.That(exception.Message, Does.Contain("칸 수").And.Contain("3일차"));
    }

    [Test]
    public void 칸_번호가_마이너스_1이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 올바른 표로 보상 표를 만든다.
        AttendanceRewardTable table = new AttendanceRewardTable(CreateValidRewards());

        // 실행·확인: 칸 번호 -1로 읽으면 범위 밖 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => table.GetReward(-1));
    }

    [Test]
    public void Validate는_3일차_수량이_음의_무한대이면_3일차_수량_항목_하나를_돌려준다()
    {
        // 준비: 3일차 수량만 음의 무한대인 표를 만든다.
        List<AttendanceRewardSpec> rewards = CreateValidRewards();
        rewards[ThirdDay] = new AttendanceRewardSpec(CurrencyType.Gold, double.NegativeInfinity);

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTable.Validate(rewards);

        // 확인: 3일차 수량 항목 하나만 있어야 한다.
        Assert.That(errors, Has.Count.EqualTo(1).And.Some.Contains("3일차 수량"));
    }

    [Test]
    public void Validate는_3일차_재화_종류와_수량이_모두_잘못되면_3일차_재화_종류와_3일차_수량_두_항목을_모두_돌려준다()
    {
        // 준비: 3일차 재화 종류는 Count, 수량은 0인 표를 만든다.
        List<AttendanceRewardSpec> rewards = CreateValidRewards();
        rewards[ThirdDay] = new AttendanceRewardSpec(CurrencyType.Count, 0);

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTable.Validate(rewards);

        // 확인: 3일차 재화 종류 항목과 3일차 수량 항목이 함께 있어야 한다.
        Assert.That(errors, Has.Count.EqualTo(2).And.Some.Contains("3일차 재화 종류").And.Some.Contains("3일차 수량"));
    }

    [Test]
    public void Validate는_2일차_수량이_0이고_5일차_재화_종류가_CurrencyType_Count이면_2일차_수량과_5일차_재화_종류_두_항목을_모두_돌려준다()
    {
        // 준비: 2일차 수량은 0, 5일차 재화 종류는 Count인 표를 만든다.
        List<AttendanceRewardSpec> rewards = CreateValidRewards();
        rewards[1] = new AttendanceRewardSpec(CurrencyType.Gem, 0);
        rewards[4] = new AttendanceRewardSpec(CurrencyType.Count, 100);

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTable.Validate(rewards);

        // 확인: 2일차 수량 항목과 5일차 재화 종류 항목이 함께 있어야 한다.
        Assert.That(errors, Has.Count.EqualTo(2).And.Some.Contains("2일차 수량").And.Some.Contains("5일차 재화 종류"));
    }

    [Test]
    public void Validate는_칸이_6개이고_3일차_칸이_null이면_칸_수와_3일차_칸이_비어_있음_두_항목을_모두_돌려준다()
    {
        // 준비: 마지막 칸을 빼고 3일차 칸을 null로 바꾼 표를 만든다.
        List<AttendanceRewardSpec> rewards = CreateValidRewards();
        rewards.RemoveAt(rewards.Count - 1);
        rewards[ThirdDay] = null;

        // 실행: 표를 검사한다.
        IReadOnlyList<string> errors = AttendanceRewardTable.Validate(rewards);

        // 확인: 칸 수 항목과 3일차 칸이 비어 있다는 항목이 함께 있어야 한다.
        Assert.That(errors, Has.Count.EqualTo(2).And.Some.Contains("칸 수").And.Some.Contains("3일차 칸이 비어"));
    }
}
