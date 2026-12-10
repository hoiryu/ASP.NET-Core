using System.ComponentModel.DataAnnotations;
using PersonManager.Application.Common.Repositories;
using PersonManager.Application.Countries;

namespace PersonManager.Application.Users.Commands.RegisterUser;

/// <summary>
/// 입력 형식 검증 (비밀번호 규칙·email 중복은 Identity, 길이 등 불변식은 Domain 이 검사)
/// </summary>
public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
	private static readonly PhoneAttribute PhoneAttribute = new();

	public RegisterUserCommandValidator(ICountryRepository countries)
	{
		RuleFor(c => c.Password).NotEmpty().WithMessage("[Users] Password can't be blank");

		RuleFor(c => c.Name).NotEmpty().WithMessage("[Users] Name can't be blank");

		RuleFor(c => c.Email)
			.Cascade(CascadeMode.Stop)
			.NotEmpty()
			.WithMessage("[Users] Email can't be blank")
			.EmailAddress()
			.WithMessage("[Users] Email value should be a valid email");

		RuleFor(c => c.PhoneNumber)
			.Must(phoneNumber => PhoneAttribute.IsValid(phoneNumber))
			.WithMessage("[Users] PhoneNumber value should be a valid phone number")
			.When(c => c.PhoneNumber is not null);

		RuleFor(c => c.Gender).IsInEnum().WithMessage("[Users] Gender value is invalid");

		RuleFor(c => c.Country).MustExist(countries);
	}
}
