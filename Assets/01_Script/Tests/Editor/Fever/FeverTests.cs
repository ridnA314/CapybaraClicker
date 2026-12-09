using NUnit.Framework;

// 피버 엔티티가 클릭을 세고 게이지 값을 계산하는지 확인하는 테스트.
// 기본 피버는 규칙 (30, 8, 2)로 만든다.
public class FeverTests
{
    // 기본 규칙으로 새 피버를 만든다.
    private static Fever CreateFever()
    {
        // 준비: 규칙 (30, 8, 2)로 피버를 만든다.
        return new Fever(new FeverRule(30, 8f, 2));
    }

    // 피버에 클릭을 count번 쌓는다.
    private static void Click(Fever fever, int count)
    {
        // 준비: count번 AddClick을 부른다.
        for (int i = 0; i < count; i++)
        {
            fever.AddClick();
        }
    }

    [Test]
    public void 생성자는_규칙_30_8_2로_만들면_ClickCount가_0이다()
    {
        // 준비와 실행: 규칙 (30, 8, 2)로 피버를 만든다.
        Fever fever = CreateFever();

        // 확인: 클릭 수가 0이어야 한다.
        Assert.That(fever.ClickCount, Is.EqualTo(0));
    }

    [Test]
    public void 새로_만든_피버면_GaugeRatio는_0이다()
    {
        // 준비: 새 피버를 만든다.
        Fever fever = CreateFever();

        // 실행: 게이지 비율을 읽는다.
        float ratio = fever.GaugeRatio;

        // 확인: 0이어야 한다.
        Assert.That(ratio, Is.EqualTo(0f).Within(1e-9));
    }

    [Test]
    public void 새로_만든_피버면_GaugePercent는_0이다()
    {
        // 준비: 새 피버를 만든다.
        Fever fever = CreateFever();

        // 실행: 게이지 퍼센트를 읽는다.
        int percent = fever.GaugePercent;

        // 확인: 0이어야 한다.
        Assert.That(percent, Is.EqualTo(0));
    }

    [Test]
    public void 새로_만든_피버에서_AddClick을_한_번_부르면_true를_돌려준다()
    {
        // 준비: 새 피버를 만든다.
        Fever fever = CreateFever();

        // 실행: 클릭을 한 번 쌓는다.
        bool result = fever.AddClick();

        // 확인: true여야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void 새로_만든_피버에서_AddClick을_한_번_부르면_ClickCount가_1이다()
    {
        // 준비: 새 피버를 만든다.
        Fever fever = CreateFever();

        // 실행: 클릭을 한 번 쌓는다.
        fever.AddClick();

        // 확인: 클릭 수가 1이어야 한다.
        Assert.That(fever.ClickCount, Is.EqualTo(1));
    }

    [Test]
    public void AddClick을_15번_하면_GaugeRatio는_0_5다()
    {
        // 준비: 새 피버를 만든다.
        Fever fever = CreateFever();

        // 실행: 클릭을 15번 쌓는다.
        Click(fever, 15);

        // 확인: 게이지 비율이 0.5여야 한다.
        Assert.That(fever.GaugeRatio, Is.EqualTo(0.5f).Within(1e-9));
    }

    [Test]
    public void AddClick을_15번_하면_GaugePercent는_50이다()
    {
        // 준비: 새 피버를 만든다.
        Fever fever = CreateFever();

        // 실행: 클릭을 15번 쌓는다.
        Click(fever, 15);

        // 확인: 게이지 퍼센트가 50이어야 한다.
        Assert.That(fever.GaugePercent, Is.EqualTo(50));
    }

    [Test]
    public void AddClick을_29번_하면_ClickCount가_29다()
    {
        // 준비: 새 피버를 만든다.
        Fever fever = CreateFever();

        // 실행: 클릭을 29번 쌓는다.
        Click(fever, 29);

        // 확인: 클릭 수가 29여야 한다.
        Assert.That(fever.ClickCount, Is.EqualTo(29));
    }

    [Test]
    public void AddClick을_29번_하면_GaugePercent는_96이다()
    {
        // 준비: 새 피버를 만든다.
        Fever fever = CreateFever();

        // 실행: 클릭을 29번 쌓는다.
        Click(fever, 29);

        // 확인: 게이지 퍼센트가 96이어야 한다.
        Assert.That(fever.GaugePercent, Is.EqualTo(96));
    }

    [Test]
    public void ToPercent는_29_30이면_96이다()
    {
        // 실행: (29, 30)으로 퍼센트를 계산한다.
        int percent = Fever.ToPercent(29, 30);

        // 확인: 96이어야 한다.
        Assert.That(percent, Is.EqualTo(96));
    }

    [Test]
    public void ToPercent는_0_30이면_0이다()
    {
        // 실행: (0, 30)으로 퍼센트를 계산한다.
        int percent = Fever.ToPercent(0, 30);

        // 확인: 0이어야 한다.
        Assert.That(percent, Is.EqualTo(0));
    }

    [Test]
    public void ToPercent는_30_30이면_100이다()
    {
        // 실행: (30, 30)으로 퍼센트를 계산한다.
        int percent = Fever.ToPercent(30, 30);

        // 확인: 100이어야 한다.
        Assert.That(percent, Is.EqualTo(100));
    }

    [Test]
    public void ToPercent는_3_10이면_30이다()
    {
        // 실행: (3, 10)으로 퍼센트를 계산한다.
        int percent = Fever.ToPercent(3, 10);

        // 확인: 정수 나눗셈이라 30이어야 한다.
        Assert.That(percent, Is.EqualTo(30));
    }

    [Test]
    public void ToPercent는_마이너스_1_30이면_0으로_잘린다()
    {
        // 실행: (-1, 30)으로 퍼센트를 계산한다.
        int percent = Fever.ToPercent(-1, 30);

        // 확인: 예외 없이 0으로 잘려야 한다.
        Assert.That(percent, Is.EqualTo(0));
    }

    [Test]
    public void ToPercent는_31_30이면_100으로_잘린다()
    {
        // 실행: (31, 30)으로 퍼센트를 계산한다.
        int percent = Fever.ToPercent(31, 30);

        // 확인: 예외 없이 100으로 잘려야 한다.
        Assert.That(percent, Is.EqualTo(100));
    }

    [Test]
    public void 새로_만든_피버면_IsActive는_false다()
    {
        // 준비: 새 피버를 만든다.
        Fever fever = CreateFever();

        // 확인: 피버 중이 아니어야 한다.
        Assert.That(fever.IsActive, Is.False);
    }

    [Test]
    public void 새로_만든_피버면_RemainingTime은_0이다()
    {
        // 준비: 새 피버를 만든다.
        Fever fever = CreateFever();

        // 확인: 남은 시간이 0이어야 한다.
        Assert.That(fever.RemainingTime, Is.EqualTo(0f).Within(1e-9));
    }

    [Test]
    public void AddClick을_30번_하면_IsActive는_true다()
    {
        // 준비: 새 피버를 만든다.
        Fever fever = CreateFever();

        // 실행: 클릭을 30번 쌓는다.
        Click(fever, 30);

        // 확인: 피버 중이어야 한다.
        Assert.That(fever.IsActive, Is.True);
    }

    [Test]
    public void AddClick을_30번_하면_ClickCount는_0이다()
    {
        // 준비: 새 피버를 만든다.
        Fever fever = CreateFever();

        // 실행: 클릭을 30번 쌓는다.
        Click(fever, 30);

        // 확인: 클릭 수가 0이어야 한다.
        Assert.That(fever.ClickCount, Is.EqualTo(0));
    }

    [Test]
    public void AddClick을_30번_하면_RemainingTime은_8이다()
    {
        // 준비: 새 피버를 만든다.
        Fever fever = CreateFever();

        // 실행: 클릭을 30번 쌓는다.
        Click(fever, 30);

        // 확인: 남은 시간이 8이어야 한다.
        Assert.That(fever.RemainingTime, Is.EqualTo(8f).Within(1e-9));
    }

    [Test]
    public void AddClick을_30번_하면_GaugePercent는_100이다()
    {
        // 준비: 새 피버를 만든다.
        Fever fever = CreateFever();

        // 실행: 클릭을 30번 쌓는다.
        Click(fever, 30);

        // 확인: 게이지 퍼센트가 100이어야 한다.
        Assert.That(fever.GaugePercent, Is.EqualTo(100));
    }

    [Test]
    public void AddClick을_29번_하면_IsActive는_false다()
    {
        // 준비: 새 피버를 만든다.
        Fever fever = CreateFever();

        // 실행: 클릭을 29번 쌓는다.
        Click(fever, 29);

        // 확인: 피버 중이 아니어야 한다.
        Assert.That(fever.IsActive, Is.False);
    }

    [Test]
    public void AddClick을_29번_한_뒤_30번째는_true를_돌려준다()
    {
        // 준비: 클릭을 29번 쌓은 피버를 만든다.
        Fever fever = CreateFever();
        Click(fever, 29);

        // 실행: 30번째 클릭을 쌓는다.
        bool result = fever.AddClick();

        // 확인: true여야 한다.
        Assert.That(result, Is.True);
    }

    [Test]
    public void ToPercent는_6_8이면_75다()
    {
        // 실행: (6f, 8f)로 퍼센트를 계산한다.
        int percent = Fever.ToPercent(6f, 8f);

        // 확인: 75여야 한다.
        Assert.That(percent, Is.EqualTo(75));
    }

    [Test]
    public void ToPercent는_0_8이면_0이다()
    {
        // 실행: (0f, 8f)로 퍼센트를 계산한다.
        int percent = Fever.ToPercent(0f, 8f);

        // 확인: 0이어야 한다.
        Assert.That(percent, Is.EqualTo(0));
    }

    [Test]
    public void ToPercent는_정수_29_30이면_float_오버로드를_더해도_96이다()
    {
        // 실행: int (29, 30)으로 퍼센트를 계산한다.
        int percent = Fever.ToPercent(29, 30);

        // 확인: 96이어야 한다.
        Assert.That(percent, Is.EqualTo(96));
    }

    [Test]
    public void 피버_중에_AddClick을_부르면_false를_돌려준다()
    {
        // 준비: 피버가 시작된 상태를 만든다.
        Fever fever = CreateFever();
        Click(fever, 30);

        // 실행: 피버 중에 클릭을 쌓는다.
        bool result = fever.AddClick();

        // 확인: false여야 한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 피버_중에_AddClick을_해도_ClickCount는_0이다()
    {
        // 준비: 피버가 시작된 상태를 만든다.
        Fever fever = CreateFever();
        Click(fever, 30);

        // 실행: 피버 중에 클릭을 쌓는다.
        fever.AddClick();

        // 확인: 클릭 수가 0 그대로여야 한다.
        Assert.That(fever.ClickCount, Is.EqualTo(0));
    }

    [Test]
    public void 피버_중에_AddClick을_해도_RemainingTime은_8이다()
    {
        // 준비: 피버가 시작된 상태를 만든다.
        Fever fever = CreateFever();
        Click(fever, 30);

        // 실행: 피버 중에 클릭을 쌓는다.
        fever.AddClick();

        // 확인: 남은 시간이 8 그대로여야 한다.
        Assert.That(fever.RemainingTime, Is.EqualTo(8f).Within(1e-9));
    }

    [Test]
    public void ToPercent는_마이너스_1_8이면_0으로_잘린다()
    {
        // 실행: (-1f, 8f)로 퍼센트를 계산한다.
        int percent = Fever.ToPercent(-1f, 8f);

        // 확인: 예외 없이 0으로 잘려야 한다.
        Assert.That(percent, Is.EqualTo(0));
    }

    [Test]
    public void ToPercent는_9_8이면_100으로_잘린다()
    {
        // 실행: (9f, 8f)로 퍼센트를 계산한다.
        int percent = Fever.ToPercent(9f, 8f);

        // 확인: 예외 없이 100으로 잘려야 한다.
        Assert.That(percent, Is.EqualTo(100));
    }

    [Test]
    public void 새로_만든_피버면_DamageMultiplier는_1이다()
    {
        // 준비: 기본 피버를 만든다.
        Fever fever = CreateFever();

        // 실행: 배율을 읽는다.
        double multiplier = fever.DamageMultiplier;

        // 확인: 1이어야 한다.
        Assert.That(multiplier, Is.EqualTo(1.0).Within(1e-9));
    }

    [Test]
    public void AddClick을_30번_하면_DamageMultiplier는_2이다()
    {
        // 준비: 기본 피버를 만든다.
        Fever fever = CreateFever();

        // 실행: 30번 클릭한다.
        Click(fever, 30);

        // 확인: 배율이 2여야 한다.
        Assert.That(fever.DamageMultiplier, Is.EqualTo(2.0).Within(1e-9));
    }

    [Test]
    public void 규칙_30_8_0_5로_AddClick을_30번_하면_DamageMultiplier는_0_5이다()
    {
        // 준비: 규칙 (30, 8, 0.5)로 피버를 만든다.
        Fever fever = new Fever(new FeverRule(30, 8f, 0.5));

        // 실행: 30번 클릭해 피버를 시작한다.
        Click(fever, 30);

        // 확인: 배율이 0.5여야 한다.
        Assert.That(fever.DamageMultiplier, Is.EqualTo(0.5).Within(1e-9));
    }

    [Test]
    public void AddClick을_29번_하면_DamageMultiplier는_아직_1이다()
    {
        // 준비: 기본 피버를 만든다.
        Fever fever = CreateFever();

        // 실행: 29번 클릭한다.
        Click(fever, 29);

        // 확인: 배율이 1이어야 한다.
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1.0).Within(1e-9));
    }

    [Test]
    public void 규칙_1_8_2로_첫_AddClick을_하면_DamageMultiplier는_2이다()
    {
        // 준비: 규칙 (1, 8, 2)로 피버를 만든다.
        Fever fever = new Fever(new FeverRule(1, 8f, 2));

        // 실행: 첫 클릭을 한다.
        fever.AddClick();

        // 확인: 배율이 2여야 한다.
        Assert.That(fever.DamageMultiplier, Is.EqualTo(2.0).Within(1e-9));
    }

    [Test]
    public void 피버_중에_AddClick을_해도_DamageMultiplier는_2_그대로이다()
    {
        // 준비: 기본 피버로 피버를 시작한다.
        Fever fever = CreateFever();
        Click(fever, 30);

        // 실행: 피버 중에 클릭한다.
        fever.AddClick();

        // 확인: 배율이 2 그대로여야 한다.
        Assert.That(fever.DamageMultiplier, Is.EqualTo(2.0).Within(1e-9));
    }

    [Test]
    public void 피버를_시작한_피버에서_Tick_2f를_하면_true를_돌려준다()
    {
        // 준비: 피버를 시작한 피버를 만든다.
        Fever fever = CreateFever();
        Click(fever, 30);

        // 실행: Tick(2f)를 한다.
        bool changed = fever.Tick(2f);

        // 확인: true여야 한다.
        Assert.That(changed, Is.EqualTo(true));
    }

    [Test]
    public void 피버를_시작한_피버에서_Tick_2f를_하면_RemainingTime은_6이다()
    {
        // 준비: 피버를 시작한 피버를 만든다.
        Fever fever = CreateFever();
        Click(fever, 30);

        // 실행: Tick(2f)를 한다.
        fever.Tick(2f);

        // 확인: 남은 시간이 6이어야 한다.
        Assert.That(fever.RemainingTime, Is.EqualTo(6f).Within(1e-9));
    }

    [Test]
    public void 피버를_시작한_피버에서_Tick_2f를_하면_GaugeRatio는_0_75다()
    {
        // 준비: 피버를 시작한 피버를 만든다.
        Fever fever = CreateFever();
        Click(fever, 30);

        // 실행: Tick(2f)를 한다.
        fever.Tick(2f);

        // 확인: 게이지 비율이 0.75여야 한다.
        Assert.That(fever.GaugeRatio, Is.EqualTo(0.75f).Within(1e-9));
    }

    [Test]
    public void 피버를_시작한_피버에서_Tick_2f를_하면_GaugePercent는_75다()
    {
        // 준비: 피버를 시작한 피버를 만든다.
        Fever fever = CreateFever();
        Click(fever, 30);

        // 실행: Tick(2f)를 한다.
        fever.Tick(2f);

        // 확인: 퍼센트가 75여야 한다.
        Assert.That(fever.GaugePercent, Is.EqualTo(75));
    }

    [Test]
    public void 피버가_끝난_피버에서_AddClick을_30번_하면_다시_피버가_시작된다()
    {
        // 준비: 피버를 시작했다가 끝낸 피버를 만든다.
        Fever fever = CreateFever();
        Click(fever, 30);
        fever.Tick(8f);

        // 실행: 다시 30번 클릭한다.
        Click(fever, 30);

        // 확인: IsActive가 true여야 한다.
        Assert.That(fever.IsActive, Is.EqualTo(true));
    }

    [Test]
    public void 피버를_시작한_피버에서_Tick_7_99f를_하면_IsActive는_true다()
    {
        // 준비: 피버를 시작한 피버를 만든다.
        Fever fever = CreateFever();
        Click(fever, 30);

        // 실행: Tick(7.99f)를 한다.
        fever.Tick(7.99f);

        // 확인: 아직 피버 중이어야 한다.
        Assert.That(fever.IsActive, Is.EqualTo(true));
    }

    [Test]
    public void 피버를_시작한_피버에서_Tick_8f를_하면_IsActive는_false다()
    {
        // 준비: 피버를 시작한 피버를 만든다.
        Fever fever = CreateFever();
        Click(fever, 30);

        // 실행: Tick(8f)를 한다.
        fever.Tick(8f);

        // 확인: 피버가 끝나야 한다.
        Assert.That(fever.IsActive, Is.EqualTo(false));
    }

    [Test]
    public void 피버를_시작한_피버에서_Tick_8f를_하면_true를_돌려준다()
    {
        // 준비: 피버를 시작한 피버를 만든다.
        Fever fever = CreateFever();
        Click(fever, 30);

        // 실행: Tick(8f)를 한다.
        bool changed = fever.Tick(8f);

        // 확인: true여야 한다.
        Assert.That(changed, Is.EqualTo(true));
    }

    [Test]
    public void 피버를_시작한_피버에서_Tick_8f를_하면_ClickCount는_0이다()
    {
        // 준비: 피버를 시작한 피버를 만든다.
        Fever fever = CreateFever();
        Click(fever, 30);

        // 실행: Tick(8f)를 한다.
        fever.Tick(8f);

        // 확인: 클릭 수가 0이어야 한다.
        Assert.That(fever.ClickCount, Is.EqualTo(0));
    }

    [Test]
    public void 피버를_시작한_피버에서_Tick_8f를_하면_DamageMultiplier는_1이다()
    {
        // 준비: 피버를 시작한 피버를 만든다.
        Fever fever = CreateFever();
        Click(fever, 30);

        // 실행: Tick(8f)를 한다.
        fever.Tick(8f);

        // 확인: 배율이 1이어야 한다.
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1.0).Within(1e-9));
    }

    [Test]
    public void 피버를_시작한_피버에서_Tick_8f를_하면_GaugePercent는_0이다()
    {
        // 준비: 피버를 시작한 피버를 만든다.
        Fever fever = CreateFever();
        Click(fever, 30);

        // 실행: Tick(8f)를 한다.
        fever.Tick(8f);

        // 확인: 퍼센트가 0이어야 한다.
        Assert.That(fever.GaugePercent, Is.EqualTo(0));
    }

    [Test]
    public void 피버를_시작한_피버에서_Tick_4f를_두_번_하면_IsActive는_false다()
    {
        // 준비: 피버를 시작한 피버를 만든다.
        Fever fever = CreateFever();
        Click(fever, 30);

        // 실행: Tick(4f)를 두 번 한다.
        fever.Tick(4f);
        fever.Tick(4f);

        // 확인: 피버가 끝나야 한다.
        Assert.That(fever.IsActive, Is.EqualTo(false));
    }

    [Test]
    public void 피버를_시작한_피버에서_Tick_100f를_하면_IsActive는_false다()
    {
        // 준비: 피버를 시작한 피버를 만든다.
        Fever fever = CreateFever();
        Click(fever, 30);

        // 실행: Tick(100f)를 한다.
        fever.Tick(100f);

        // 확인: 피버가 끝나야 한다.
        Assert.That(fever.IsActive, Is.EqualTo(false));
    }

    [Test]
    public void 피버를_시작한_피버에서_Tick_100f_뒤_AddClick을_하면_ClickCount는_1이다()
    {
        // 준비: 피버를 시작한 피버를 만든다.
        Fever fever = CreateFever();
        Click(fever, 30);

        // 실행: Tick(100f) 뒤 클릭한다.
        fever.Tick(100f);
        fever.AddClick();

        // 확인: 클릭 수가 1이어야 한다.
        Assert.That(fever.ClickCount, Is.EqualTo(1));
    }

    [Test]
    public void 피버를_시작한_피버에서_Tick_100f_뒤_AddClick을_하면_IsActive는_false다()
    {
        // 준비: 피버를 시작한 피버를 만든다.
        Fever fever = CreateFever();
        Click(fever, 30);

        // 실행: Tick(100f) 뒤 클릭한다.
        fever.Tick(100f);
        fever.AddClick();

        // 확인: 충전 중이어야 한다.
        Assert.That(fever.IsActive, Is.EqualTo(false));
    }

    [Test]
    public void 클릭_10번_한_충전_중_피버에서_Tick_5f를_하면_false를_돌려준다()
    {
        // 준비: 클릭 10번 한 충전 중 피버를 만든다.
        Fever fever = CreateFever();
        Click(fever, 10);

        // 실행: Tick(5f)를 한다.
        bool changed = fever.Tick(5f);

        // 확인: false여야 한다.
        Assert.That(changed, Is.EqualTo(false));
    }

    [Test]
    public void 클릭_10번_한_충전_중_피버에서_Tick_5f를_해도_ClickCount는_10_그대로다()
    {
        // 준비: 클릭 10번 한 충전 중 피버를 만든다.
        Fever fever = CreateFever();
        Click(fever, 10);

        // 실행: Tick(5f)를 한다.
        fever.Tick(5f);

        // 확인: 클릭 수가 10이어야 한다.
        Assert.That(fever.ClickCount, Is.EqualTo(10));
    }

    [Test]
    public void 피버를_시작한_피버에서_Tick_0f를_하면_false를_돌려준다()
    {
        // 준비: 피버를 시작한 피버를 만든다.
        Fever fever = CreateFever();
        Click(fever, 30);

        // 실행: Tick(0f)를 한다.
        bool changed = fever.Tick(0f);

        // 확인: false여야 한다.
        Assert.That(changed, Is.EqualTo(false));
    }

    [Test]
    public void 피버를_시작한_피버에서_Tick_마이너스_1f를_하면_false를_돌려준다()
    {
        // 준비: 피버를 시작한 피버를 만든다.
        Fever fever = CreateFever();
        Click(fever, 30);

        // 실행: Tick(-1f)를 한다.
        bool changed = fever.Tick(-1f);

        // 확인: false여야 한다.
        Assert.That(changed, Is.EqualTo(false));
    }

    [Test]
    public void 피버를_시작한_피버에서_Tick_0f와_Tick_마이너스_1f를_해도_RemainingTime은_8_그대로다()
    {
        // 준비: 피버를 시작한 피버를 만든다.
        Fever fever = CreateFever();
        Click(fever, 30);

        // 실행: Tick(0f)와 Tick(-1f)를 한다.
        fever.Tick(0f);
        fever.Tick(-1f);

        // 확인: 남은 시간이 8이어야 한다.
        Assert.That(fever.RemainingTime, Is.EqualTo(8f).Within(1e-9));
    }
}
