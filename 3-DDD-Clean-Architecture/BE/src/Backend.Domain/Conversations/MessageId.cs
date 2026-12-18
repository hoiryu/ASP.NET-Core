namespace Backend.Domain.Conversations;

/// <summary>
/// Message 의 강타입 ID
/// </summary>
public readonly record struct MessageId(Guid Value)
{
	public static MessageId New() => new(Guid.CreateVersion7());

	public override string ToString() => Value.ToString();
}
