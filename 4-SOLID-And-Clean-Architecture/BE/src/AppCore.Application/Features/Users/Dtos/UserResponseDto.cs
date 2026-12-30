using AppCore.Domain.Users;

namespace AppCore.Application.Features.Users.Dtos;

public record UserResponseDto
{
	public Guid Id { get; init; }
	public string? Name { get; init; }
	public string? Email { get; init; }
	public DateTime? DateOfBirth { get; init; }
	public Gender? Gender { get; init; }
	public string? Address { get; init; }
	public bool ReceiveNewsLetters { get; init; }

	/// <summary>
	/// 로그인 계정의 역할 (없으면 빈 배열)
	/// </summary>
	public IReadOnlyList<string> Roles { get; init; } = [];
}
