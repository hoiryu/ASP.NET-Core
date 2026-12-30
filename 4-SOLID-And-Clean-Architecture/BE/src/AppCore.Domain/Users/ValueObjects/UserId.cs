namespace AppCore.Domain.Users.ValueObjects;

/// <summary>
/// User 의 강타입 ID. 다른 Entity 의 Guid 와 섞어 쓰는 실수를 컴파일 시점에 막는다
/// </summary>
public readonly record struct UserId(Guid Value)
{
	/// <summary>
	/// 시간순 Guid(v7) 로 새 ID 생성. 저장 전에 Id 가 정해져 도메인 이벤트에 담을 수 있다
	/// </summary>
	public static UserId Create() => new(Guid.CreateVersion7());

	public override string ToString() => Value.ToString();
}
