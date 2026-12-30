using Backend.Domain.Common;

namespace Backend.Domain.Users.ValueObjects;

/// <summary>
/// 이메일 주소 Value Object. 만들어진 값은 항상 유효하고, 값이 같으면 같은 이메일이다
/// </summary>
public sealed record Email
{
	public const int MaxLength = 40;

	private Email(string value) => Value = value;

	public string Value { get; }

	/// <summary>
	/// '@' 가 정확히 하나이고 처음·끝이 아님 (DataAnnotations 의 EmailAddress 와 같은 기준). 위반하면 DomainException
	/// </summary>
	public static Email Create(string? value)
	{
		string email = Guard.NotBlank(value, "[Users] Email can't be blank");
		Guard.MaxLength(email, MaxLength, $"[Users] Email can't exceed {MaxLength} characters");

		int at = email.IndexOf('@');
		if (
			at <= 0
			|| at != email.LastIndexOf('@')
			|| at == email.Length - 1
			|| email.Contains('\r')
			|| email.Contains('\n')
		)
			throw new DomainException("[Users] Email value should be a valid email");

		return new Email(email);
	}

	public override string ToString() => Value;
}
