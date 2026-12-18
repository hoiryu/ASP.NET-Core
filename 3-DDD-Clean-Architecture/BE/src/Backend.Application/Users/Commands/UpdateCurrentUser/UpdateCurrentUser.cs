using Backend.Application.Common;
using Backend.Application.Common.Repositories;
using Backend.Application.Common.Repositories.Dtos;
using Backend.Application.Users.Queries.GetUsers.Dtos;
using Backend.Domain.Users;

namespace Backend.Application.Users.Commands.UpdateCurrentUser;

/// <summary>
/// 본인 정보 수정 (null 은 변경 안 함). 로그인 계정명인 email 은 바꿀 수 없다
/// </summary>
[Authorize]
public record UpdateCurrentUserCommand : IRequest<UserResponseDto>
{
	public string? Name { get; init; }
	public DateTime? DateOfBirth { get; init; }
	public Gender? Gender { get; init; }
	public string? Address { get; init; }
	public bool? ReceiveNewsLetters { get; init; }
}

public class UpdateCurrentUserCommandHandler(
	IUserRepository _users,
	IUnitOfWork _unitOfWork,
	IUser _user,
	TimeProvider _timeProvider
) : IRequestHandler<UpdateCurrentUserCommand, UserResponseDto>
{
	public async ValueTask<UserResponseDto> Handle(
		UpdateCurrentUserCommand request,
		CancellationToken cancellationToken
	)
	{
		UserId id = _user.RequiredId;

		// 토큰 발급 뒤 삭제된 사용자면 로그인 안 된 것으로 본다 (401)
		User user = await _users.GetByIdAsync(id, cancellationToken) ?? throw new UnauthorizedAccessException();

		request.ApplyTo(user);
		await _unitOfWork.SaveChangesAsync(cancellationToken);

		UserWithRolesProjectionDto updated = await _users.GetWithRolesAsync(id, cancellationToken)
			?? throw new UnauthorizedAccessException();

		return updated.User.ToDto(_timeProvider.LocalNow(), updated.Roles);
	}
}
