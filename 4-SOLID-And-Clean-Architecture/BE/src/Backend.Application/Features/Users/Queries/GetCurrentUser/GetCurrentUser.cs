using Backend.Application.Behaviours;
using Backend.Application.Contracts.Identity;
using Backend.Application.Contracts.Persistence.Repositories;
using Backend.Application.Contracts.Persistence.Repositories.Dtos;
using Backend.Application.Features.Users.Dtos;
using Backend.Domain.Users.ValueObjects;

namespace Backend.Application.Features.Users.Queries.GetCurrentUser;

/// <summary>
/// 로그인한 사용자 본인 정보 조회
/// </summary>
[Authorize]
public record GetCurrentUserQuery : IRequest<UserResponseDto>;

public class GetCurrentUserQueryHandler(IUserRepository _users, IUser _user)
	: IRequestHandler<GetCurrentUserQuery, UserResponseDto>
{
	public async ValueTask<UserResponseDto> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
	{
		// [Authorize] 가 로그인을 보장하므로 Id 는 있다
		UserId userId = new(Guid.Parse(_user.Id!));

		// 토큰 발급 뒤 삭제된 사용자면 로그인 안 된 것으로 본다 (401)
		// 역할은 토큰 claim 이 아닌 DB 기준 (발급 뒤 바뀐 역할 반영, AuthorizationBehaviour 와 같음)
		UserWithRolesProjectionDto current = await _users.GetWithRolesAsync(userId, cancellationToken)
			?? throw new UnauthorizedAccessException();

		return current.User.ToDto(current.Roles);
	}
}
