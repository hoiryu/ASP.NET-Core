namespace Backend.Application.Conversations.Commands.StartConversation;

public class StartConversationCommandValidator : AbstractValidator<StartConversationCommand>
{
	public StartConversationCommandValidator() => RuleFor(c => c.PeerId).NotEmpty();
}
