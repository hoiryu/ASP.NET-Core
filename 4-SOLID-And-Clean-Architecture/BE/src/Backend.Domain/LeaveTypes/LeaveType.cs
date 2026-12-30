using Backend.Domain.Common;
using Backend.Domain.LeaveTypes.ValueObjects;

namespace Backend.Domain.LeaveTypes;

/// <summary>
/// 휴가 유형 (연차·병가 등)과 기본 일수
/// </summary>
public sealed class LeaveType : AggregateRoot<LeaveTypeId>
{
	public const int NameMaxLength = 100;

	// EF Core 가 DB 에서 읽을 때 사용. 코드에서는 Create 로만 만든다
	private LeaveType() { }

	public string Name { get; private set; } = null!;

	public int DefaultDays { get; private set; }

	/// <summary>
	/// 규칙을 모두 만족하는 LeaveType 생성
	/// </summary>
	public static LeaveType Create(string? name, int defaultDays) =>
		new()
		{
			Id = LeaveTypeId.Create(),
			Name = ValidateName(name),
			DefaultDays = ValidateDefaultDays(defaultDays),
		};

	public void Rename(string? name) => Name = ValidateName(name);

	public void ChangeDefaultDays(int defaultDays) => DefaultDays = ValidateDefaultDays(defaultDays);

	private static string ValidateName(string? name)
	{
		Guard.NotBlank(name, "[LeaveTypes] Name can't be blank");
		return Guard.MaxLength(name, NameMaxLength, $"[LeaveTypes] Name can't exceed {NameMaxLength} characters")!;
	}

	private static int ValidateDefaultDays(int defaultDays) =>
		Guard.NotNegative(defaultDays, "[LeaveTypes] DefaultDays can't be negative");
}
