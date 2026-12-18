using Backend.Application.Common;
using Backend.Application.Common.Repositories;
using Backend.Application.Users.Queries.GetUsers.Dtos;
using Backend.Domain.Users;
using ValidationException = Backend.Application.Common.Exceptions.ValidationException;

namespace Backend.Application.Users.Commands.RegisterUser;

/// <summary>
/// 가입: User 와 로그인 계정(계정명 = email)을 함께 만든다 (User 생성은 가입으로만 한다)
/// </summary>
public record RegisterUserCommand : IRequest<UserResponseDto>
{
	public string? Password { get; init; }
	public string? Name { get; init; }
	public string? Email { get; init; }
	public string? PhoneNumber { get; init; }
	public DateTime? DateOfBirth { get; init; }
	public Gender? Gender { get; init; }
	public string? Address { get; init; }
	public bool ReceiveNewsLetters { get; init; }
}

public class RegisterUserCommandHandler(
	IUserRepository _users,
	IIdentityService _identityService,
	TimeProvider _timeProvider
) : IRequestHandler<RegisterUserCommand, UserResponseDto>
{
	public async ValueTask<UserResponseDto> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
	{
		User user = User.Create(
			request.Name,
			Email.Create(request.Email),
			request.DateOfBirth,
			request.Gender,
			request.Address,
			request.ReceiveNewsLetters
		);
		_users.Add(user);

		// 계정 생성이 같은 DbContext 로 SaveChanges 하므로 User 와 계정이 트랜잭션 하나로 저장된다 (실패하면 둘 다 저장 안 됨)
		Result result = await _identityService.CreateUserAsync(
			user.Id,
			user.Email,
			request.Password!, // 필수 값은 validator 가 확인
			request.PhoneNumber
		);
		if (result is Failed failed)
			throw new ValidationException("Account", failed.Errors);

		// 가입 직후 계정은 역할이 없다
		return user.ToDto(_timeProvider.LocalNow(), roles: []);
	}
}
