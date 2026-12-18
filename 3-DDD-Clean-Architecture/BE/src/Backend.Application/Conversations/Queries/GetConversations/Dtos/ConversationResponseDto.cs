using Backend.Application.Conversations.Queries.GetMessages.Dtos;

namespace Backend.Application.Conversations.Queries.GetConversations.Dtos;

public sealed record ConversationResponseDto
{
	public Guid Id { get; init; }

	/// <summary>
	/// 상대방. 탈퇴했으면 null
	/// </summary>
	public ConversationPeerResponseDto? Peer { get; init; }
	public MessageResponseDto? LastMessage { get; init; }

	/// <summary>
	/// 내가 읽은 마지막 순번
	/// </summary>
	public long LastReadSequence { get; init; }
	public int UnreadCount { get; init; }
	public DateTimeOffset CreatedAt { get; init; }
	public DateTimeOffset LastActivityAt { get; init; }
}
