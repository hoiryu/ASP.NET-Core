namespace Backend.Application.Users.Commands.UpdateCurrentUser;

public class UpdateCurrentUserCommandValidator : AbstractValidator<UpdateCurrentUserCommand>
{
	public UpdateCurrentUserCommandValidator()
	{
		RuleFor(c => c.Name).NotEmpty().WithMessage("[Users] Name can't be blank").When(c => c.Name is not null);

		RuleFor(c => c.Gender).IsInEnum().WithMessage("[Users] Gender value is invalid");
	}
}
