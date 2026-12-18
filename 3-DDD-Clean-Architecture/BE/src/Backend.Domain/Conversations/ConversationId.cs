namespace Backend.Domain.Conversations;

/// <summary>
/// Conversation 의 강타입 ID
/// </summary>
public readonly record struct ConversationId(Guid Value)
{
	public static ConversationId New() => new(Guid.CreateVersion7());

	public override string ToString() => Value.ToString();
}
