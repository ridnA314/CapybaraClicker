using System;

// 마지막으로 룰렛을 돌린 날짜. "없음"과 "정상" 두 상태를 가진다. ("깨짐"은 태스크 3에서 더한다)
public readonly struct LastSpinDate : IEquatable<LastSpinDate>
{
    // 한 번도 돌리지 않은 "없음" 상태. default(LastSpinDate)와 같다.
    public static readonly LastSpinDate None;

    // 시각을 버린 날짜.
    private readonly DateTime _date;

    // 날짜를 담은 "정상" 상태를 만든다.
    private LastSpinDate(DateTime date)
    {
        // 날짜가 있음으로 두고 날짜를 담는다.
        HasValue = true;
        _date = date;
    }

    // 시각을 버리고 날짜만 담은 "정상" 상태를 만든다.
    public static LastSpinDate From(DateTime date)
    {
        // 시각을 버린 날짜로 만든다.
        return new LastSpinDate(date.Date);
    }

    // 날짜가 있는("정상") 상태인지.
    public bool HasValue { get; }

    // 마지막으로 돌린 날짜(시각 00:00:00). "없음"에서 읽으면 InvalidOperationException을 던진다.
    public DateTime Date
    {
        get
        {
            // "없음"에서 읽으면 예외를 던진다.
            if (!HasValue)
            {
                throw new InvalidOperationException("마지막으로 돌린 날짜가 없는 상태에서는 Date를 읽을 수 없다.");
            }

            // 담아 둔 날짜를 돌려준다.
            return _date;
        }
    }

    // 상태와 날짜가 모두 같으면 같은 값이다.
    public bool Equals(LastSpinDate other)
    {
        // 상태와 날짜를 모두 비교한다.
        return HasValue == other.HasValue && _date == other._date;
    }

    // LastSpinDate일 때만 값으로 비교한다.
    public override bool Equals(object obj)
    {
        // 같은 타입이면 값으로 비교한다.
        return obj is LastSpinDate other && Equals(other);
    }

    // 상태와 날짜를 섞은 해시.
    public override int GetHashCode()
    {
        // 두 값을 섞는다.
        return HashCode.Combine(HasValue, _date);
    }

    // 값이 같은지 본다.
    public static bool operator ==(LastSpinDate left, LastSpinDate right)
    {
        // 값으로 비교한다.
        return left.Equals(right);
    }

    // 값이 다른지 본다.
    public static bool operator !=(LastSpinDate left, LastSpinDate right)
    {
        // 같지 않은지 본다.
        return !left.Equals(right);
    }
}
