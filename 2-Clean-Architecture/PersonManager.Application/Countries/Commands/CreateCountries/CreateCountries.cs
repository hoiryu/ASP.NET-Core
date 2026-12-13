using PersonManager.Application.Common;
using PersonManager.Application.Common.Repositories;
using PersonManager.Application.Countries.Commands.CreateCountries.Dtos;
using PersonManager.Application.Countries.Queries.GetCountries.Dtos;
using PersonManager.Domain.Entities;

namespace PersonManager.Application.Countries.Commands.CreateCountries;

/// <summary>
/// 국가 일괄 생성 (요청 body 는 배열, 한 건도 배열로 전달)
/// </summary>
public record CreateCountriesCommand(List<CountryRequestDto?>? Countries) : IRequest<List<CountryResponseDto>>;

public class CreateCountriesCommandHandler(ICountryRepository _countries, IUnitOfWork _unitOfWork)
	: IRequestHandler<CreateCountriesCommand, List<CountryResponseDto>>
{
	public async ValueTask<List<CountryResponseDto>> Handle(
		CreateCountriesCommand request,
		CancellationToken cancellationToken
	)
	{
		// 이름 중복(요청 안, DB 에 이미 있는 값)은 유니크 인덱스가 막아 전체 롤백 (ConflictException → 409)
		List<Country> countries =
		[
			with(capacity: request.Countries!.Count),
			.. request.Countries.Select(item => Country.Create(item!.Name)),
		];

		_countries.AddRange(countries);
		await _unitOfWork.SaveChangesAsync(cancellationToken);

		return [.. countries.Select(country => country.ToDto())];
	}
}
