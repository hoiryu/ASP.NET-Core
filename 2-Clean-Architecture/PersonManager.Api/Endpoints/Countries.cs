using Mediator;
using PersonManager.Api.Common;
using PersonManager.Application.Common.Dtos;
using PersonManager.Application.Countries.Commands.CreateCountries;
using PersonManager.Application.Countries.Commands.CreateCountries.Dtos;
using PersonManager.Application.Countries.Commands.DeleteCountries;
using PersonManager.Application.Countries.Commands.UpdateCountries;
using PersonManager.Application.Countries.Queries.GetCountries;
using PersonManager.Application.Countries.Queries.GetCountries.Dtos;

namespace PersonManager.Api.Endpoints;

/// <summary>
/// /api/countries: 국가 일괄 생성·조회·일괄 수정·일괄 삭제 (로그인 필요)
/// </summary>
public class Countries : IEndpointGroup
{
	public static void Map(RouteGroupBuilder groupBuilder)
	{
		groupBuilder.RequireAuthorization();

		groupBuilder.MapPost(CreateCountries);
		groupBuilder.MapGet(GetCountries);
		groupBuilder.MapPatch(UpdateCountries);
		groupBuilder.MapDelete(DeleteCountries);
	}

	/// <summary>
	/// 국가 일괄 생성 (body 는 배열, 한 건도 배열로 전달)
	/// </summary>
	public static async Task<List<CountryResponseDto>> CreateCountries(
		ISender sender,
		List<CountryRequestDto?>? countries
	) => await sender.Send(new CreateCountriesCommand(countries));

	public static async Task<PagedResponseDto<CountryResponseDto>> GetCountries(
		ISender sender,
		[AsParameters] ListQueryParameters query
	) => await sender.Send(new GetCountriesQuery(query.ToListRequestDto()));

	/// <summary>
	/// filter 에 맞는 국가 일괄 수정 (orderBy·page·pageSize 는 무시)
	/// </summary>
	public static async Task<int> UpdateCountries(ISender sender, string? filter, UpdateCountriesCommand command) =>
		await sender.Send(command with { Filter = filter });

	/// <summary>
	/// filter 에 맞는 국가 일괄 삭제 (orderBy·page·pageSize 는 무시)
	/// </summary>
	public static async Task<int> DeleteCountries(ISender sender, string? filter) =>
		await sender.Send(new DeleteCountriesCommand(filter));
}
