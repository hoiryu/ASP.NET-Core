using PersonManager.Application.Common.Dtos;
using PersonManager.Application.Common.Interfaces;
using PersonManager.Application.Countries.Queries.GetCountries.Dtos;
using PersonManager.Domain.Entities;

namespace PersonManager.Application.Countries.Queries.GetCountries;

public record GetCountriesQuery(ListQuery Query) : IRequest<PagedResult<CountryResponseDto>>;

public class GetCountriesQueryHandler(IApplicationDbContext _context, IListQueryService _listQuery)
	: IRequestHandler<GetCountriesQuery, PagedResult<CountryResponseDto>>
{
	public async ValueTask<PagedResult<CountryResponseDto>> Handle(
		GetCountriesQuery request,
		CancellationToken cancellationToken
	)
	{
		PagedResult<Country> countries = await _listQuery.ToPagedResultAsync(
			_context.Countries.AsNoTracking(),
			request.Query,
			cancellationToken
		);

		return new PagedResult<CountryResponseDto>(countries.Count, countries.Data.Select(country => country.ToDto()));
	}
}
