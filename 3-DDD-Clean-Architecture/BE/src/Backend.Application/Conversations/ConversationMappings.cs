using Backend.Application.Common.Repositories.Dtos;
using Backend.Application.Conversations.Queries.GetConversations.Dtos;
using Backend.Application.Conversations.Queries.GetMessages.Dtos;
using Backend.Domain.Conversations;

namespace Backend.Application.Conversations;

/// <summary>
/// Conversation·Message → DTO 변환
/// </summary>
internal static class ConversationMappings
{
	extension(Message message)
	{
		public MessageResponseDto ToDto() =>
			new()
			{
				Id = message.Id.Value,
				ConversationId = message.ConversationId.Value,
				SenderId = message.SenderId?.Value,
				Content = message.Content.Value,
				Sequence = message.Sequence,
				ClientMessageId = message.ClientMessageId,
				SentAt = message.SentAt,
			};
	}

	extension(ConversationProjectionDto conversation)
	{
		public ConversationResponseDto ToDto() =>
			new()
			{
				Id = conversation.Id.Value,
				Peer = conversation.Peer is { } peer
					? new ConversationPeerResponseDto(peer.Id.Value, peer.Name, peer.LastReadSequence)
					: null,
				LastMessage = conversation.LastMessage?.ToDto(),
				LastReadSequence = conversation.LastReadSequence,
				UnreadCount = conversation.UnreadCount,
				CreatedAt = conversation.CreatedAt,
				LastActivityAt = conversation.LastActivityAt,
			};
	}
}
