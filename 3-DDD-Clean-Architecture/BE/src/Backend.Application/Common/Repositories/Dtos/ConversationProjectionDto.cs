using Backend.Domain.Conversations;

namespace Backend.Application.Common.Repositories.Dtos;

/// <summary>
/// 한 참여자가 본 대화방 (IConversationRepository 조회 결과)
/// </summary>
/// <param name="Peer">상대방. 탈퇴했으면 null</param>
public sealed record ConversationProjectionDto(
	ConversationId Id,
	DateTimeOffset CreatedAt,
	DateTimeOffset LastActivityAt,
	long LastReadSequence,
	int UnreadCount,
	ConversationPeerProjectionDto? Peer,
	Message? LastMessage
);
