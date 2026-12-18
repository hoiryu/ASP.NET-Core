using Backend.Application.Common;
using Backend.Application.Common.Dtos;
using Backend.Application.Common.Repositories;
using Backend.Application.Common.Repositories.Dtos;
using Backend.Application.Users.Queries.GetUsers.Dtos;
using Backend.Domain.Users;

namespace Backend.Application.Users.Queries.GetUsers;

/// <summary>
/// 사용자 목록. 이메일·주소 등 개인정보가 들어 있어 관리자 전용 (일반 사용자는 SearchUsersQuery)
/// </summary>
[Authorize(Roles = Roles.Admin)]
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
		PagedResponseDto<UserWithRolesProjectionDto> users = await _users.GetPagedAsync(
			request.Query,
			cancellationToken
		);

		DateTime now = _timeProvider.LocalNow();
		return new PagedResponseDto<UserResponseDto>(
			users.Count,
			users.Data.Select(item => item.User.ToDto(now, item.Roles))
		);
	}
}
