using System.Text.Json.Serialization;
using PersonManager.Application.Common;
using PersonManager.Application.Common.Repositories;
using PersonManager.Domain.Entities;

namespace PersonManager.Application.Countries.Commands.UpdateCountries;

/// <summary>
/// filter 에 맞는 국가 일괄 수정. body 는 바꿀 값, filter 는 쿼리스트링 (엔드포인트가 채움)
/// </summary>
public record UpdateCountriesCommand : IRequest<int>
{
	[JsonIgnore]
	public string? Filter { get; init; }

	public string? Name { get; init; }
}

public class UpdateCountriesCommandHandler(ICountryRepository _countries, IUnitOfWork _unitOfWork)
	: IRequestHandler<UpdateCountriesCommand, int>
{
	public async ValueTask<int> Handle(UpdateCountriesCommand request, CancellationToken cancellationToken)
	{
		// 대상을 읽어 Entity 메서드로 변경 → SaveChanges 한 번 (트랜잭션 하나라서 하나라도 실패하면 전체 롤백)
		List<Country> countries = await _countries.GetByFilterAsync(request.Filter!, cancellationToken);

		foreach (Country country in countries)
			request.ApplyTo(country);

		// 이름을 여러 행에 같은 값으로 바꾸거나 이미 있는 값이면 유니크 인덱스 위반 (ConflictException → 409)
		await _unitOfWork.SaveChangesAsync(cancellationToken);

		return countries.Count;
	}
}
