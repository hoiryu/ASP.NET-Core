namespace PersonManager.Application.Countries.Queries.GetCountries.Dtos;

public record CountryResponseDto
{
	public Guid Id { get; init; }
	public string? Name { get; init; }
}
