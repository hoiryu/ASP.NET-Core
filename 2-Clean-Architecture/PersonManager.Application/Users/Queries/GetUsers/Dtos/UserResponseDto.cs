using PersonManager.Application.Countries.Queries.GetCountries.Dtos;
using PersonManager.Domain.Enums;

namespace PersonManager.Application.Users.Queries.GetUsers.Dtos;

public record UserResponseDto
{
	public Guid Id { get; init; }
	public string? Name { get; init; }
	public string? Email { get; init; }
	public DateTime? DateOfBirth { get; init; }
	public Gender? Gender { get; init; }
	public CountryResponseDto? Country { get; init; }
	public string? Address { get; init; }
	public bool ReceiveNewsLetters { get; init; }
	public double? Age { get; init; }
}
