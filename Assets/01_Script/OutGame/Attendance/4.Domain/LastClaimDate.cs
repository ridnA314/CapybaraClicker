using System;

// 마지막 수령 날짜. 이 이슈에서는 "없음"과 "정상" 두 상태만 가진다. (이슈 6에서 "깨짐"을 더한다)
public readonly struct LastClaimDate : IEquatable<LastClaimDate>
{
    // 한 번도 받지 않은 "없음" 상태. default(LastClaimDate)와 같다.
    public static readonly LastClaimDate None;

    // 저장된 값이 있는데 읽을 수 없는 "깨짐" 상태. None, 정상과 모두 다르다.
    public static LastClaimDate Broken => new LastClaimDate(true);

    // 시각을 버린 날짜.
    private readonly DateTime _date;

    // "깨짐" 상태인지 담는다.
    private readonly bool _isBroken;

    // "깨짐" 상태를 만든다.
    private LastClaimDate(bool isBroken)
    {
        // 날짜 없이 깨짐으로 둔다.
        HasValue = false;
        _date = default;
        _isBroken = isBroken;
    }

    // 날짜를 담은 "정상" 상태를 만든다.
    private LastClaimDate(DateTime date)
    {
        // 날짜가 있음으로 두고 날짜를 담는다.
        HasValue = true;
        _date = date;
        _isBroken = false;
    }

    // 시각을 버리고 날짜만 담은 "정상" 상태를 만든다.
    public static LastClaimDate From(DateTime date)
    {
        // 시각을 버린 날짜로 만든다.
        return new LastClaimDate(date.Date);
    }

    // 날짜가 있는("정상") 상태인지.
    public bool HasValue { get; }

    // "깨짐" 상태인지. None과 정상에서는 false다.
    public bool IsBroken => _isBroken;

    // 마지막 수령 날짜(시각 00:00:00). "없음"에서 읽으면 InvalidOperationException을 던진다.
    public DateTime Date
    {
        get
        {
            // "없음"에서 읽으면 예외를 던진다.
            if (!HasValue)
            {
                throw new InvalidOperationException("마지막 수령 날짜가 없는 상태에서는 Date를 읽을 수 없다.");
            }

            // 담아 둔 날짜를 돌려준다.
            return _date;
        }
    }

    // 상태와 날짜가 모두 같으면 같은 값이다.
    public bool Equals(LastClaimDate other)
    {
        // 상태와 날짜가 모두 같은지 본다.
        return HasValue == other.HasValue && _isBroken == other._isBroken && _date == other._date;
    }

    // LastClaimDate일 때만 값으로 비교한다.
    public override bool Equals(object obj)
    {
        throw new NotImplementedException();
    }

    // 상태와 날짜를 섞은 해시.
    public override int GetHashCode()
    {
        throw new NotImplementedException();
    }

    // 값이 같은지 본다.
    public static bool operator ==(LastClaimDate left, LastClaimDate right)
    {
        throw new NotImplementedException();
    }

    // 값이 다른지 본다.
    public static bool operator !=(LastClaimDate left, LastClaimDate right)
    {
        throw new NotImplementedException();
    }
}
