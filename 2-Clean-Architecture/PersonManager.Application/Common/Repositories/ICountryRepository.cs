using PersonManager.Application.Common.Dtos;
using PersonManager.Domain.Entities;

namespace PersonManager.Application.Common.Repositories;

/// <summary>
/// Country 조회·추가·삭제 (Infrastructure 가 구현). 저장은 IUnitOfWork
/// filter·orderBy 의 허용 필드·문법이 틀리면 ValidationException (→ 400)
/// </summary>
public interface ICountryRepository
{
	/// <summary>
	/// filter·정렬·페이징을 적용한 국가와 전체 건수 (조회 전용, 변경 추적 안 함)
	/// </summary>
	Task<PagedResponseDto<Country>> GetPagedAsync(ListRequestDto query, CancellationToken cancellationToken);

	/// <summary>
	/// filter 에 맞는 국가 (변경 추적: 일괄 수정·삭제 대상)
	/// </summary>
	Task<List<Country>> GetByFilterAsync(string filter, CancellationToken cancellationToken);

	/// <summary>
	/// 국가 한 건 (변경 추적: 같은 요청에서 추적 중인 User 의 Country 에 자동 연결). 없으면 null
	/// </summary>
	Task<Country?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

	Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken);

	void AddRange(IEnumerable<Country> countries);

	void RemoveRange(IEnumerable<Country> countries);
}
