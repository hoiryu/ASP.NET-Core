using Backend.Application.Common;
using Backend.Application.Common.Exceptions;
using Backend.Application.Common.Repositories;
using Backend.Application.Common.Repositories.Dtos;
using Backend.Application.Conversations.Queries.GetConversations.Dtos;
using Backend.Domain.Conversations;
using Backend.Domain.Users;

namespace Backend.Application.Conversations.Commands.StartConversation;

/// <summary>
/// 상대와 1:1 대화 시작. 이미 대화방이 있으면 그 대화방을 돌려준다
/// </summary>
[Authorize]
public record StartConversationCommand(Guid PeerId) : IRequest<ConversationResponseDto>;

public class StartConversationCommandHandler(
	IConversationRepository _conversations,
	IUserRepository _users,
	IUnitOfWork _unitOfWork,
	IUser _user,
	TimeProvider _timeProvider
) : IRequestHandler<StartConversationCommand, ConversationResponseDto>
{
	public async ValueTask<ConversationResponseDto> Handle(
		StartConversationCommand request,
		CancellationToken cancellationToken
	)
	{
		UserId me = _user.RequiredId;
		UserId peer = new(request.PeerId);

		if (await _users.GetByIdAsync(peer, cancellationToken) is null)
			throw new NotFoundException("User not found");

		// 두 사람이 동시에 시작하면 유니크 인덱스가 하나만 허용하고, 진 쪽은 다시 실행되어 기존 대화방을 찾는다
		ConversationId id = await _unitOfWork.RetryOnConflictAsync(
			async () =>
			{
				if (await _conversations.FindDirectIdAsync(me, peer, cancellationToken) is ConversationId existing)
					return existing;

				Conversation conversation = Conversation.Start(me, peer, _timeProvider.GetUtcNow());
				_conversations.Add(conversation);
				await _unitOfWork.SaveChangesAsync(cancellationToken);

				return conversation.Id;
			},
			cancellationToken
		);

		ConversationProjectionDto projection = await _conversations.GetProjectionAsync(id, me, cancellationToken)
			?? throw new NotFoundException("Conversation not found");

		return projection.ToDto();
	}
}
