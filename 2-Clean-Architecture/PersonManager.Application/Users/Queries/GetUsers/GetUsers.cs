using PersonManager.Application.Common.Dtos;
using PersonManager.Application.Common.Interfaces;
using PersonManager.Application.Users.Queries.GetUsers.Dtos;
using PersonManager.Domain.Entities;

namespace PersonManager.Application.Users.Queries.GetUsers;

public record GetUsersQuery(ListQuery Query) : IRequest<PagedResult<UserResponseDto>>;

public class GetUsersQueryHandler(
	IApplicationDbContext _context,
	IListQueryService _listQuery,
	TimeProvider _timeProvider
) : IRequestHandler<GetUsersQuery, PagedResult<UserResponseDto>>
{
	public async ValueTask<PagedResult<UserResponseDto>> Handle(
		GetUsersQuery request,
		CancellationToken cancellationToken
	)
	{
		// COUNT 쿼리 + (JOIN + WHERE + ORDER BY + OFFSET/FETCH) 쿼리
		PagedResult<User> users = await _listQuery.ToPagedResultAsync(
			_context.Users.AsNoTracking().Include(u => u.Country),
			request.Query,
			cancellationToken
		);

		DateTime now = _timeProvider.LocalNow();
		return new PagedResult<UserResponseDto>(users.Count, users.Data.Select(user => user.ToDto(now)));
	}
}
