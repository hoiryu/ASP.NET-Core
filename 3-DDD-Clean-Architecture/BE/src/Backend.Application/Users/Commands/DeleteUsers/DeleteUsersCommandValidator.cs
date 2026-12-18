namespace Backend.Application.Users.Commands.DeleteUsers;

public class DeleteUsersCommandValidator : AbstractValidator<DeleteUsersCommand>
{
	public DeleteUsersCommandValidator()
	{
		// 빈 filter 는 전체 행이 대상이 되므로 거부
		RuleFor(c => c.Filter).NotEmpty().WithMessage("Filter is required");
	}
}
