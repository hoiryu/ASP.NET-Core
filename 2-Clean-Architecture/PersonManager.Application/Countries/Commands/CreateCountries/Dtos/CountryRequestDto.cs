namespace PersonManager.Application.Countries.Commands.CreateCountries.Dtos;

/// <summary>
/// 국가 생성 요청의 배열 원소 (CreateCountriesCommand.Countries)
/// </summary>
public record CountryRequestDto
{
	public string? Name { get; init; }
}
