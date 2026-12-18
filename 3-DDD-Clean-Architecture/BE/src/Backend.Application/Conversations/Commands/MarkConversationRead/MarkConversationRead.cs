using System.Text.Json.Serialization;
using Backend.Application.Common;
using Backend.Application.Common.Exceptions;
using Backend.Application.Common.Repositories;
using Backend.Application.Conversations.Commands.MarkConversationRead.Dtos;
using Backend.Domain.Conversations;
using Backend.Domain.Users;

namespace Backend.Application.Conversations.Commands.MarkConversationRead;

/// <summary>
/// Sequence 까지 읽음 처리. 이미 더 뒤까지 읽었으면 바꾸지 않고 현재 상태를 돌려준다
/// </summary>
[Authorize]
public record MarkConversationReadCommand : IRequest<ReadReceiptResponseDto>
{
	[JsonIgnore]
	public Guid ConversationId { get; init; }

	public long Sequence { get; init; }
}

public class MarkConversationReadCommandHandler(
	IConversationRepository _conversations,
	IUnitOfWork _unitOfWork,
	IChatNotifier _notifier,
	IUser _user
) : IRequestHandler<MarkConversationReadCommand, ReadReceiptResponseDto>
{
	public async ValueTask<ReadReceiptResponseDto> Handle(
		MarkConversationReadCommand request,
		CancellationToken cancellationToken
	)
	{
		ConversationId id = new(request.ConversationId);
		UserId me = _user.RequiredId;
		List<UserId> recipients = [];

		ReadReceiptResponseDto receipt = await _unitOfWork.RetryOnConflictAsync(
			async () =>
			{
				Conversation conversation = await _conversations.GetForParticipantAsync(id, me, cancellationToken)
					?? throw new NotFoundException("Conversation not found");

				if (conversation.MarkRead(me, request.Sequence))
				{
					await _unitOfWork.SaveChangesAsync(cancellationToken);
					recipients = [.. conversation.Participants.Select(p => p.Id)];
				}

				long lastRead = conversation.Participants.Single(p => p.Id == me).LastReadSequence;
				return new ReadReceiptResponseDto(id.Value, me.Value, lastRead);
			},
			cancellationToken
		);

		if (recipients.Count > 0)
			await _notifier.ConversationReadAsync(recipients, receipt);

		return receipt;
	}
}
