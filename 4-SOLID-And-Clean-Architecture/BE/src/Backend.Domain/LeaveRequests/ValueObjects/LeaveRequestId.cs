namespace Backend.Domain.LeaveRequests.ValueObjects;

/// <summary>
/// LeaveRequest 의 강타입 ID
/// </summary>
public readonly record struct LeaveRequestId(Guid Value)
{
	/// <summary>
	/// 시간순 Guid(v7) 로 새 ID 생성
	/// </summary>
	public static LeaveRequestId Create() => new(Guid.CreateVersion7());

	public override string ToString() => Value.ToString();
}
