using System.Text.Json.Serialization;
using Backend.Application.Common;
using Backend.Application.Common.Exceptions;
using Backend.Application.Common.Repositories;
using Backend.Application.Conversations.Queries.GetMessages.Dtos;
using Backend.Domain.Conversations;
using Backend.Domain.Users;

namespace Backend.Application.Conversations.Commands.SendMessage;

/// <summary>
/// 메시지 전송. ClientMessageId 는 클라이언트가 메시지마다 만드는 값으로, 같은 값으로 재전송하면 처음 저장된 메시지를 돌려준다
/// </summary>
[Authorize]
public record SendMessageCommand : IRequest<MessageResponseDto>
{
	[JsonIgnore]
	public Guid ConversationId { get; init; }

	public string? Content { get; init; }
	public Guid ClientMessageId { get; init; }
}

public class SendMessageCommandHandler(
	IConversationRepository _conversations,
	IMessageRepository _messages,
	IUnitOfWork _unitOfWork,
	IChatNotifier _notifier,
	IUser _user,
	TimeProvider _timeProvider
) : IRequestHandler<SendMessageCommand, MessageResponseDto>
{
	public async ValueTask<MessageResponseDto> Handle(SendMessageCommand request, CancellationToken cancellationToken)
	{
		ConversationId id = new(request.ConversationId);
		UserId me = _user.RequiredId;
		MessageContent content = MessageContent.Create(request.Content);
		List<UserId> recipients = [];

		// 동시에 보내면 순번이 겹쳐 한쪽이 충돌하고, 다음 순번으로 다시 실행된다
		MessageResponseDto message = await _unitOfWork.RetryOnConflictAsync(
			async () =>
			{
				Conversation conversation = await _conversations.GetForParticipantAsync(id, me, cancellationToken)
					?? throw new NotFoundException("Conversation not found");

				Message? sent = await _messages.FindByClientMessageIdAsync(
					id,
					me,
					request.ClientMessageId,
					cancellationToken
				);
				if (sent is not null)
					return sent.ToDto(); // 재전송: 이미 알렸으므로 받는 사람 없음

				Message created = conversation.Post(me, content, request.ClientMessageId, _timeProvider.GetUtcNow());
				_messages.Add(created);
				await _unitOfWork.SaveChangesAsync(cancellationToken);

				// 보낸 사람도 포함 (다른 기기·탭 동기화)
				recipients = [.. conversation.Participants.Select(p => p.Id)];
				return created.ToDto();
			},
			cancellationToken
		);

		if (recipients.Count > 0)
			await _notifier.MessageReceivedAsync(recipients, message);

		return message;
	}
}
