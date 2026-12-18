namespace Backend.Application.Conversations.Queries.GetMessages.Dtos;

public sealed record MessageResponseDto
{
	public Guid Id { get; init; }
	public Guid ConversationId { get; init; }

	/// <summary>
	/// 보낸 사람. 탈퇴했으면 null
	/// </summary>
	public Guid? SenderId { get; init; }
	public required string Content { get; init; }
	public long Sequence { get; init; }
	public Guid ClientMessageId { get; init; }
	public DateTimeOffset SentAt { get; init; }
}
