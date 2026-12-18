using Backend.Application.Common;
using Backend.Application.Common.Dtos;
using Backend.Application.Common.Repositories;
using Backend.Application.Common.Repositories.Dtos;
using Backend.Application.Conversations.Queries.GetConversations.Dtos;

namespace Backend.Application.Conversations.Queries.GetConversations;

/// <summary>
/// 내 대화방 목록 (최근 활동순)
/// </summary>
[Authorize]
public record GetConversationsQuery(int Page, int PageSize) : IRequest<PagedResponseDto<ConversationResponseDto>>;

public class GetConversationsQueryHandler(IConversationRepository _conversations, IUser _user)
	: IRequestHandler<GetConversationsQuery, PagedResponseDto<ConversationResponseDto>>
{
	public async ValueTask<PagedResponseDto<ConversationResponseDto>> Handle(
		GetConversationsQuery request,
		CancellationToken cancellationToken
	)
	{
		PagedResponseDto<ConversationProjectionDto> page = await _conversations.GetPagedAsync(
			_user.RequiredId,
			request.Page,
			request.PageSize,
			cancellationToken
		);

		return new PagedResponseDto<ConversationResponseDto>(page.Count, page.Data.Select(c => c.ToDto()));
	}
}
