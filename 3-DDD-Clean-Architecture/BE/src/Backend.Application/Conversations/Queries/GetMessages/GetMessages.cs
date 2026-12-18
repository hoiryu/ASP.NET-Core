using Backend.Application.Common;
using Backend.Application.Common.Exceptions;
using Backend.Application.Common.Repositories;
using Backend.Application.Conversations.Queries.GetMessages.Dtos;
using Backend.Domain.Conversations;

namespace Backend.Application.Conversations.Queries.GetMessages;

/// <summary>
/// 메시지 조회. Before: 이전 메시지 더 보기, After: 재연결 후 놓친 메시지 보충, 둘 다 없으면 가장 최근 메시지
/// </summary>
[Authorize]
public record GetMessagesQuery(Guid ConversationId, long? Before, long? After, int Limit)
	: IRequest<MessagePageResponseDto>;

public class GetMessagesQueryHandler(IConversationRepository _conversations, IMessageRepository _messages, IUser _user)
	: IRequestHandler<GetMessagesQuery, MessagePageResponseDto>
{
	public async ValueTask<MessagePageResponseDto> Handle(GetMessagesQuery request, CancellationToken cancellationToken)
	{
		ConversationId id = new(request.ConversationId);
		if (!await _conversations.IsParticipantAsync(id, _user.RequiredId, cancellationToken))
			throw new NotFoundException("Conversation not found");

		// 한 건 더 읽어 다음 페이지가 있는지 확인
		List<Message> messages = await _messages.GetRangeAsync(
			id,
			request.Before,
			request.After,
			request.Limit + 1,
			cancellationToken
		);
		bool hasMore = messages.Count > request.Limit;
		if (hasMore)
			messages.RemoveAt(request.After is null ? 0 : messages.Count - 1);

		return new MessagePageResponseDto([.. messages.Select(m => m.ToDto())], hasMore);
	}
}
