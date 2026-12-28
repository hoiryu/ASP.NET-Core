using Backend.Domain.Users;
using Backend.Domain.Users.ValueObjects;

namespace Backend.Infrastructure.Persistence.Seeds;

// Seed JSON 한 행. Entity 는 setter 가 private 이라 JSON 으로 바로 만들 수 없어 이 형태로 읽어 HasData 에 넘긴다
// (HasData 는 속성 이름으로 매칭하므로 Entity 와 이름·타입을 맞춘다)

// users.json 의 Domain 값 (PhoneNumber·PasswordHash·Role 은 무시)
internal sealed record UserSeedRow(
	Guid Id,
	string Name,
	string Email,
	DateTime? DateOfBirth,
	Gender? Gender,
	string? Address,
	bool ReceiveNewsLetters
)
{
	// 마이그레이션마다 바뀌지 않도록 고정값을 쓴다
	private static readonly DateTime SeededAt = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	/// <summary>
	/// HasData 용 값. Id·Email 을 Domain 타입으로 바꾼다
	/// </summary>
	public object ToSeed() =>
		new
		{
			Id = new UserId(Id),
			Name,
			Email = Domain.Users.ValueObjects.Email.Create(Email),
			DateOfBirth,
			Gender,
			Address,
			ReceiveNewsLetters,
			CreatedAt = SeededAt,
			UpdatedAt = SeededAt,
		};
}

// roles.json 한 행. 정규화 값·stamp 는 ToSeed 에서 계산
internal sealed record RoleSeedRow(Guid Id, string Name)
{
	/// <summary>
	/// HasData 용 값. stamp 는 마이그레이션마다 바뀌지 않도록 Id 에서 만든 고정값을 쓴다
	/// </summary>
	public object ToSeed() =>
		new
		{
			Id,
			Name,
			NormalizedName = Name.ToUpperInvariant(),
			ConcurrencyStamp = Id.ToString(),
		};
}

// users.json 의 계정 역할 (Role = roles.json 의 Name, 없으면 역할 없음 = 일반 사용자)
internal sealed record UserRoleSeedRow(Guid Id, string? Role);

// users.json 의 계정 값 (계정명 = email). 나머지 Identity 값은 ToSeed 에서 계산
internal sealed record ApplicationUserSeedRow(Guid Id, string Email, string? PhoneNumber, string PasswordHash)
{
	/// <summary>
	/// HasData 용 값. 정규화 값은 Identity 기본 정규화(UpperInvariantLookupNormalizer)와 같게,
	/// stamp 는 마이그레이션마다 바뀌지 않도록 Id 에서 만든 고정값을 쓴다
	/// </summary>
	public object ToSeed() =>
		new
		{
			Id,
			UserId = new UserId(Id),
			UserName = Email,
			NormalizedUserName = Email.ToUpperInvariant(),
			Email,
			NormalizedEmail = Email.ToUpperInvariant(),
			EmailConfirmed = true,
			PasswordHash,
			SecurityStamp = Id.ToString("N").ToUpperInvariant(),
			ConcurrencyStamp = Id.ToString(),
			PhoneNumber,
			PhoneNumberConfirmed = false,
			TwoFactorEnabled = false,
			LockoutEnabled = true,
			AccessFailedCount = 0,
		};
}
