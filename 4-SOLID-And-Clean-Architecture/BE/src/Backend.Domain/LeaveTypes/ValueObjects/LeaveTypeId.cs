namespace Backend.Domain.LeaveTypes.ValueObjects;

/// <summary>
/// LeaveType 의 강타입 ID. 다른 Aggregate 는 LeaveType 을 이 ID 로만 참조한다
/// </summary>
public readonly record struct LeaveTypeId(Guid Value)
{
	/// <summary>
	/// 시간순 Guid(v7) 로 새 ID 생성
	/// </summary>
	public static LeaveTypeId Create() => new(Guid.CreateVersion7());

	public override string ToString() => Value.ToString();
}
