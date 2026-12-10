using PersonManager.Domain.Common.Enums;
using PersonManager.Domain.Common.Exceptions;
using PersonManager.Domain.Common;

namespace PersonManager.Domain.Entities;

public class User : BaseEntity
{
	public const int NameMaxLength = 40;
	public const int EmailMaxLength = 40;
	public const int AddressMaxLength = 200;

	// EF Core 가 DB 에서 읽을 때 사용. 코드에서는 Create 로만 만든다
	private User() { }

	public string Name { get; private set; } = null!;

	public string Email { get; private set; } = null!;

	public DateTime? DateOfBirth { get; private set; }

	public Gender? Gender { get; private set; }

	public string? Address { get; private set; }

	public bool ReceiveNewsLetters { get; private set; }

	public Guid? CountryId { get; private set; }

	public Country? Country { get; private set; }

	/// <summary>
	/// 규칙을 모두 만족하는 User 생성 (Id 는 저장할 때 EF Core 가 생성)
	/// </summary>
	public static User Create(
		string? name,
		string? email,
		DateTime? dateOfBirth,
		Gender? gender,
		Guid? countryId,
		string? address,
		bool receiveNewsLetters
	) =>
		new()
		{
			Name = ValidateName(name),
			Email = ValidateEmail(email),
			DateOfBirth = dateOfBirth,
			Gender = ValidateGender(gender),
			CountryId = countryId,
			Address = ValidateAddress(address),
			ReceiveNewsLetters = receiveNewsLetters,
		};

	public void Rename(string name) => Name = ValidateName(name);

	public void ChangeEmail(string email) => Email = ValidateEmail(email);

	public void ChangeDateOfBirth(DateTime? dateOfBirth) => DateOfBirth = dateOfBirth;

	public void ChangeGender(Gender? gender) => Gender = ValidateGender(gender);

	/// <summary>
	/// 소속 국가 변경 (존재 여부는 유스케이스가 확인). Country 내비게이션은 다시 읽을 때 반영된다
	/// </summary>
	public void ChangeCountry(Guid? countryId) => CountryId = countryId;

	public void ChangeAddress(string? address) => Address = ValidateAddress(address);

	public void ChangeNewsLetterSubscription(bool receiveNewsLetters) => ReceiveNewsLetters = receiveNewsLetters;

	/// <summary>
	/// now 기준 나이 (년, 소수 포함). 생년월일이 없으면 null
	/// </summary>
	public double? GetAge(DateTime now) =>
		DateOfBirth is DateTime dateOfBirth ? (now - dateOfBirth).TotalDays / 365.25 : null;

	private static string ValidateName(string? name)
	{
		Guard.NotBlank(name, "[Users] Name can't be blank");
		return Guard.MaxLength(name, NameMaxLength, $"[Users] Name can't exceed {NameMaxLength} characters")!;
	}

	/// <summary>
	/// '@' 가 정확히 하나이고 처음·끝이 아님 (DataAnnotations 의 EmailAddress 와 같은 기준)
	/// </summary>
	private static string ValidateEmail(string? email)
	{
		Guard.NotBlank(email, "[Users] Email can't be blank");
		Guard.MaxLength(email, EmailMaxLength, $"[Users] Email can't exceed {EmailMaxLength} characters");

		int at = email!.IndexOf('@');
		if (
			at <= 0
			|| at != email.LastIndexOf('@')
			|| at == email.Length - 1
			|| email.Contains('\r')
			|| email.Contains('\n')
		)
			throw new DomainException("[Users] Email value should be a valid email");

		return email;
	}

	private static Gender? ValidateGender(Gender? gender) =>
		Guard.DefinedEnum(gender, "[Users] Gender value is invalid");

	private static string? ValidateAddress(string? address) =>
		Guard.MaxLength(address, AddressMaxLength, $"[Users] Address can't exceed {AddressMaxLength} characters");
}
