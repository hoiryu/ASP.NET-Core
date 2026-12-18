using Backend.Application.Common;
using Backend.Application.Common.Repositories;
using Backend.Application.Common.Repositories.Dtos;
using Backend.Application.Users.Queries.SearchUsers.Dtos;

namespace Backend.Application.Users.Queries.SearchUsers;

/// <summary>
/// 대화 상대 찾기: 이름에 Keyword 가 들어간 다른 사용자 (이름순, 최대 20명)
/// </summary>
[Authorize]
public record SearchUsersQuery(string? Keyword) : IRequest<IReadOnlyList<UserSummaryResponseDto>>;

public class SearchUsersQueryHandler(IUserRepository _users, IUser _user)
	: IRequestHandler<SearchUsersQuery, IReadOnlyList<UserSummaryResponseDto>>
{
	private const int MaxResults = 20;

	public async ValueTask<IReadOnlyList<UserSummaryResponseDto>> Handle(
		SearchUsersQuery request,
		CancellationToken cancellationToken
	)
	{
		List<UserSummaryProjectionDto> users = await _users.SearchByNameAsync(
			request.Keyword!.Trim(),
			_user.RequiredId,
			MaxResults,
			cancellationToken
		);

		return [.. users.Select(u => new UserSummaryResponseDto(u.Id.Value, u.Name))];
	}
}
