using System.ComponentModel.DataAnnotations;
using Backend.Application.Contracts.Identity;
using Backend.Application.Contracts.Persistence.Repositories;
using Backend.Application.Features.Users.Dtos;
using Backend.Domain.Users;
using Backend.Domain.Users.ValueObjects;
using ValidationException = Backend.Application.Exceptions.ValidationException;

namespace Backend.Application.Features.Users.Commands.RegisterUser;

/// <summary>
/// 가입: User 와 로그인 계정(계정명 = email)을 함께 만든다 (User 생성은 가입으로만 한다)
/// attribute 는 입력 형식만 검증 (비밀번호 규칙·email 중복은 Identity, 길이 등 불변식은 Domain 이 검사)
/// </summary>
public record RegisterUserCommand : IRequest<UserResponseDto>
{
	[Required(ErrorMessage = "[Users] Password can't be blank")]
	public string? Password { get; init; }

	[Required(ErrorMessage = "[Users] Name can't be blank")]
	public string? Name { get; init; }

	[Required(ErrorMessage = "[Users] Email can't be blank")]
	[EmailAddress(ErrorMessage = "[Users] Email value should be a valid email")]
	public string? Email { get; init; }

	[Phone(ErrorMessage = "[Users] PhoneNumber value should be a valid phone number")]
	public string? PhoneNumber { get; init; }

	public DateTime? DateOfBirth { get; init; }

	[EnumDataType(typeof(Gender), ErrorMessage = "[Users] Gender value is invalid")]
	public Gender? Gender { get; init; }

	public string? Address { get; init; }
	public bool ReceiveNewsLetters { get; init; }
}

public class RegisterUserCommandHandler(
	IUserRepository _users,
	IIdentityService _identityService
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
			request.Password!, // 필수 값은 [Required] 가 확인
			request.PhoneNumber
		);
		if (result is Failed failed)
			throw new ValidationException("Account", failed.Errors);

		// 가입 직후 계정은 역할이 없다
		return user.ToDto(roles: []);
	}
}
