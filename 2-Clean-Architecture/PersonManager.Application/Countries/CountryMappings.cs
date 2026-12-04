using PersonManager.Application.Countries.Commands.UpdateCountries;
using PersonManager.Application.Countries.Queries.GetCountries.Dtos;
using PersonManager.Domain.Entities;

namespace PersonManager.Application.Countries;

/// <summary>
/// Country ↔ DTO·Command 변환
/// </summary>
internal static class CountryMappings
{
	extension(Country country)
	{
		public CountryResponseDto ToDto() => new() { Id = country.Id, Name = country.Name };
	}

	extension(UpdateCountriesCommand command)
	{
		/// <summary>
		/// 요청의 null 이 아닌 값만 Entity 메서드로 변경 (null 은 "변경하지 않음")
		/// </summary>
		public void ApplyTo(Country country)
		{
			if (command.Name is not null)
				country.Rename(command.Name);
		}
	}
}
