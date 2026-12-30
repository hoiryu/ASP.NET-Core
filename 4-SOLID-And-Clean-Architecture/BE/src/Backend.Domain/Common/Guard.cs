namespace Backend.Domain.Common;

/// <summary>
/// Entity 불변식 검사 공통 함수 (위반하면 DomainException)
/// </summary>
internal static class Guard
{
	public static string NotBlank(string? value, string message) =>
		string.IsNullOrWhiteSpace(value) ? throw new DomainException(message) : value;

	public static string? MaxLength(string? value, int maxLength, string message) =>
		value is not null && value.Length > maxLength ? throw new DomainException(message) : value;

	public static int NotNegative(int value, string message) =>
		value < 0 ? throw new DomainException(message) : value;

	public static TEnum? DefinedEnum<TEnum>(TEnum? value, string message)
		where TEnum : struct, Enum =>
		value is TEnum v && !Enum.IsDefined(v) ? throw new DomainException(message) : value;
}
