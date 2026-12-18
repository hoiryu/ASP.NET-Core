namespace Backend.Application.Conversations.Queries.GetMessages;

public class GetMessagesQueryValidator : AbstractValidator<GetMessagesQuery>
{
	public GetMessagesQueryValidator()
	{
		RuleFor(q => q.Limit).InclusiveBetween(1, 100);
		RuleFor(q => q.Before).GreaterThan(0);
		RuleFor(q => q.After)
			.GreaterThanOrEqualTo(0)
			.Must((query, after) => after is null || query.Before is null)
			.WithMessage("Use either before or after, not both");
	}
}
