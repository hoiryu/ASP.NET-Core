namespace Backend.Application.Conversations.Commands.SendMessage;

/// <summary>
/// 본문 규칙(빈 값·길이)은 Domain 의 MessageContent 가 검사
/// </summary>
public class SendMessageCommandValidator : AbstractValidator<SendMessageCommand>
{
	public SendMessageCommandValidator() => RuleFor(c => c.ClientMessageId).NotEmpty();
}
