using PersonManager.Application.Common.Repositories;
using PersonManager.Application.Countries.Dtos;

namespace PersonManager.Application.Countries;

internal static class CountryValidationExtensions
{
	extension<T>(IRuleBuilder<T, CountryReferenceDto?> ruleBuilder)
	{
		/// <summary>
		/// 참조하는 country id 가 DB 에 있는지 확인 (country 를 지정하지 않으면 통과)
		/// </summary>
		public IRuleBuilderOptions<T, CountryReferenceDto?> MustExist(ICountryRepository countries) =>
			ruleBuilder
				.MustAsync(
					async (country, cancellationToken) =>
						country is null || await countries.ExistsAsync(country.Id, cancellationToken)
				)
				.WithMessage("Given country id doesn't exist");
	}
}
