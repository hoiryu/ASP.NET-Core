namespace Backend.Application.Conversations.Queries.GetConversations;

public class GetConversationsQueryValidator : AbstractValidator<GetConversationsQuery>
{
	public GetConversationsQueryValidator()
	{
		// 상한은 OFFSET 계산(page * pageSize)이 int 범위를 넘지 않게 한다
		RuleFor(q => q.Page).InclusiveBetween(1, 1_000_000);
		RuleFor(q => q.PageSize).InclusiveBetween(1, 100);
	}
}
