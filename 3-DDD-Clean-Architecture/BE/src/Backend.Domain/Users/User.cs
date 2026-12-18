using Backend.Domain.Common;
using Backend.Domain.Users.Events;

namespace Backend.Domain.Users;

public sealed class User : AggregateRoot<UserId>
{
	public const int NameMaxLength = 40;
	public const int AddressMaxLength = 200;

	// EF Core 가 DB 에서 읽을 때 사용. 코드에서는 Create 로만 만든다
	private User() { }

	public string Name { get; private set; } = null!;

	public Email Email { get; private set; } = null!;

	public DateTime? DateOfBirth { get; private set; }

	public Gender? Gender { get; private set; }

	public string? Address { get; private set; }

	public bool ReceiveNewsLetters { get; private set; }

	/// <summary>
	/// 규칙을 모두 만족하는 User 생성
	/// </summary>
	public static User Create(
		string? name,
		Email email,
		DateTime? dateOfBirth,
		Gender? gender,
		string? address,
		bool receiveNewsLetters
	)
	{
		User user = new()
		{
			Id = UserId.New(),
			Name = ValidateName(name),
			Email = email,
			DateOfBirth = dateOfBirth,
			Gender = ValidateGender(gender),
			Address = ValidateAddress(address),
			ReceiveNewsLetters = receiveNewsLetters,
		};
		user.Raise(new UserRegisteredEvent(user.Id));

		return user;
	}

	public void Rename(string name) => Name = ValidateName(name);

	/// <summary>
	/// 이메일 변경. 같은 값이면 아무 일도 하지 않는다
	/// </summary>
	public void ChangeEmail(Email email)
	{
		if (Email == email)
			return;

		Email = email;
		Raise(new UserEmailChangedEvent(Id, email));
	}

	public void ChangeDateOfBirth(DateTime? dateOfBirth) => DateOfBirth = dateOfBirth;

	public void ChangeGender(Gender? gender) => Gender = ValidateGender(gender);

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

	private static Gender? ValidateGender(Gender? gender) =>
		Guard.DefinedEnum(gender, "[Users] Gender value is invalid");

	private static string? ValidateAddress(string? address) =>
		Guard.MaxLength(address, AddressMaxLength, $"[Users] Address can't exceed {AddressMaxLength} characters");
}
