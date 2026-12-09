using System;

// 한 번 돌린 결과(뽑힌 칸 번호와 보상)를 담은, 만든 뒤에는 바뀌지 않는 값 객체.
public readonly struct RouletteSpinResult : IEquatable<RouletteSpinResult>
{
    // 뽑힌 칸 번호와 그 칸의 보상으로 결과를 만든다.
    public RouletteSpinResult(int slot, Currency reward)
    {
        // 받은 값을 그대로 담는다.
        Slot = slot;
        Reward = reward;
    }

    // 뽑힌 칸 번호(0부터).
    public int Slot { get; }

    // 뽑힌 칸의 보상.
    public Currency Reward { get; }

    // 칸 번호와 보상이 모두 같으면 같은 값이다.
    public bool Equals(RouletteSpinResult other)
    {
        // 두 값을 모두 비교한다.
        return Slot == other.Slot && Reward == other.Reward;
    }

    // RouletteSpinResult일 때만 값으로 비교한다.
    public override bool Equals(object obj)
    {
        // 같은 타입이면 값으로 비교한다.
        return obj is RouletteSpinResult other && Equals(other);
    }

    // 칸 번호와 보상을 섞은 해시.
    public override int GetHashCode()
    {
        // 두 값을 섞는다.
        return HashCode.Combine(Slot, Reward);
    }

    // 값이 같은지 본다.
    public static bool operator ==(RouletteSpinResult left, RouletteSpinResult right)
    {
        // 값으로 비교한다.
        return left.Equals(right);
    }

    // 값이 다른지 본다.
    public static bool operator !=(RouletteSpinResult left, RouletteSpinResult right)
    {
        // 같지 않은지 본다.
        return !left.Equals(right);
    }
}
