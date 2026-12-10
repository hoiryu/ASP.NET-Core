using PersonManager.Application.Common.Dtos;
using PersonManager.Application.Common.Repositories;
using PersonManager.Application.Common.Repositories.Dtos;
using PersonManager.Application.Users.Queries.GetUsers.Dtos;

namespace PersonManager.Application.Users.Queries.GetUsers;

public record GetUsersQuery(ListRequestDto Query) : IRequest<PagedResponseDto<UserResponseDto>>;

public class GetUsersQueryHandler(IUserRepository _users, TimeProvider _timeProvider)
	: IRequestHandler<GetUsersQuery, PagedResponseDto<UserResponseDto>>
{
	public async ValueTask<PagedResponseDto<UserResponseDto>> Handle(
		GetUsersQuery request,
		CancellationToken cancellationToken
	)
	{
		// COUNT 쿼리 + (사용자 + 역할 JOIN + WHERE + ORDER BY + OFFSET/FETCH) 쿼리
		PagedResponseDto<UserWithRolesProjectionDto> users = await _users.GetPagedAsync(request.Query, cancellationToken);

		DateTime now = _timeProvider.LocalNow();
		return new PagedResponseDto<UserResponseDto>(
			users.Count,
			users.Data.Select(item => item.User.ToDto(now, item.Roles))
		);
	}
}
