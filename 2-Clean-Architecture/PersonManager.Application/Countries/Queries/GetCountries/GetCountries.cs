using PersonManager.Application.Common.Dtos;
using PersonManager.Application.Common.Repositories;
using PersonManager.Application.Countries.Queries.GetCountries.Dtos;
using PersonManager.Domain.Entities;

namespace PersonManager.Application.Countries.Queries.GetCountries;

public record GetCountriesQuery(ListRequestDto Query) : IRequest<PagedResponseDto<CountryResponseDto>>;

public class GetCountriesQueryHandler(ICountryRepository _countries)
	: IRequestHandler<GetCountriesQuery, PagedResponseDto<CountryResponseDto>>
{
	public async ValueTask<PagedResponseDto<CountryResponseDto>> Handle(
		GetCountriesQuery request,
		CancellationToken cancellationToken
	)
	{
		// COUNT 쿼리 + (WHERE + ORDER BY + OFFSET/FETCH) 쿼리
		PagedResponseDto<Country> countries = await _countries.GetPagedAsync(request.Query, cancellationToken);

		return new PagedResponseDto<CountryResponseDto>(countries.Count, countries.Data.Select(country => country.ToDto()));
	}
}
