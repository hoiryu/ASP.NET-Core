using Backend.Domain.Common;

namespace Backend.Domain.Conversations;

/// <summary>
/// 메시지 본문 Value Object. 비어 있지 않고 최대 길이를 넘지 않는다
/// </summary>
public sealed record MessageContent
{
	public const int MaxLength = 2000;

	private MessageContent(string value) => Value = value;

	public string Value { get; }

	public static MessageContent Create(string? value)
	{
		string content = Guard.NotBlank(value, "[Conversations] Message can't be blank");
		Guard.MaxLength(content, MaxLength, $"[Conversations] Message can't exceed {MaxLength} characters");

		return new MessageContent(content);
	}

	public override string ToString() => Value;
}
