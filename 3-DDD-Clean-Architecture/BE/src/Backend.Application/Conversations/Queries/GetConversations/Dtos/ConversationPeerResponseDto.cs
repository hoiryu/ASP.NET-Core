namespace Backend.Application.Conversations.Queries.GetConversations.Dtos;

/// <param name="LastReadSequence">상대방이 읽은 마지막 순번 (읽음 표시용)</param>
public sealed record ConversationPeerResponseDto(Guid Id, string Name, long LastReadSequence);
