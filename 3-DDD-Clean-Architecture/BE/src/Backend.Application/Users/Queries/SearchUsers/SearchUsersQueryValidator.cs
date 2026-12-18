using Backend.Domain.Users;

namespace Backend.Application.Users.Queries.SearchUsers;

public class SearchUsersQueryValidator : AbstractValidator<SearchUsersQuery>
{
	public SearchUsersQueryValidator()
	{
		RuleFor(q => q.Keyword).NotEmpty().MaximumLength(User.NameMaxLength);
	}
}
