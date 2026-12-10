using PersonManager.Application.Common.Repositories;
using PersonManager.Application.Countries;

namespace PersonManager.Application.Users.Commands.UpdateUsers;

public class UpdateUsersCommandValidator : AbstractValidator<UpdateUsersCommand>
{
	public UpdateUsersCommandValidator(ICountryRepository countries)
	{
		// 빈 filter 는 전체 행이 대상이 되므로 거부
		RuleFor(c => c.Filter).NotEmpty().WithMessage("Filter is required");

		RuleFor(c => c.Name).NotEmpty().WithMessage("[Users] Name can't be blank").When(c => c.Name is not null);

		RuleFor(c => c.Email)
			.Cascade(CascadeMode.Stop)
			.NotEmpty()
			.WithMessage("[Users] Email can't be blank")
			.EmailAddress()
			.WithMessage("[Users] Email value should be a valid email")
			.When(c => c.Email is not null);

		RuleFor(c => c.Gender).IsInEnum().WithMessage("[Users] Gender value is invalid");

		RuleFor(c => c.Country).MustExist(countries);
	}
}
