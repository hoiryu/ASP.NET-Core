using PersonManager.Application.Common;
using PersonManager.Application.Common.Repositories;
using PersonManager.Application.Countries.Dtos;
using PersonManager.Application.Users.Queries.GetUsers.Dtos;
using PersonManager.Domain.Common.Enums;
using PersonManager.Domain.Entities;
using ValidationException = PersonManager.Application.Common.Exceptions.ValidationException;

namespace PersonManager.Application.Users.Commands.RegisterUser;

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
	public CountryReferenceDto? Country { get; init; }
	public string? Address { get; init; }
	public bool ReceiveNewsLetters { get; init; }
}

public class RegisterUserCommandHandler(
	IUserRepository _users,
	ICountryRepository _countries,
	IIdentityService _identityService,
	TimeProvider _timeProvider
) : IRequestHandler<RegisterUserCommand, UserResponseDto>
{
	public async ValueTask<UserResponseDto> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
	{
		User user = User.Create(
			request.Name,
			request.Email,
			request.DateOfBirth,
			request.Gender,
			request.Country?.Id,
			request.Address,
			request.ReceiveNewsLetters
		);
		_users.Add(user); // 추가 시 Id 가 정해짐

		// 계정 생성이 같은 DbContext 로 SaveChanges 하므로 User 와 계정이 트랜잭션 하나로 저장된다 (실패하면 둘 다 저장 안 됨)
		Result result = await _identityService.CreateUserAsync(
			user.Id,
			user.Email,
			request.Password!, // 필수 값은 validator 가 확인
			request.PhoneNumber
		);
		if (result is Failed failed)
			throw new ValidationException("Account", failed.Errors);

		// 응답에 Country 를 담기 위해 조회 (추적 중인 user.Country 에 자동 연결)
		if (user.CountryId is Guid countryId)
			await _countries.GetByIdAsync(countryId, cancellationToken);

		// 가입 직후 계정은 역할이 없다
		return user.ToDto(_timeProvider.LocalNow(), roles: []);
	}
}
