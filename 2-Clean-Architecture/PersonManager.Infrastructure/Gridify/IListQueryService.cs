using PersonManager.Application.Common.Dtos;

namespace PersonManager.Infrastructure.Gridify;

/// <summary>
/// 목록 조회 조건(filter·orderBy·page) 적용 (Repository 가 사용). 허용 필드는 Entity 별 *GridifyMapper
/// 허용되지 않은 필드·잘못된 문법이면 ValidationException (→ 400)
/// </summary>
internal interface IListQueryService
{
	/// <summary>
	/// filter·정렬·페이징을 적용해 COUNT 와 현재 페이지를 조회 (orderBy 가 비면 id 순)
	/// </summary>
	Task<PagedResponseDto<T>> ToPagedResponseAsync<T>(
		IQueryable<T> source,
		ListRequestDto query,
		CancellationToken cancellationToken
	);

	/// <summary>
	/// filter 만 적용 (COUNT 대상, 일괄 수정·삭제 대상 선택)
	/// </summary>
	IQueryable<T> ApplyFilter<T>(IQueryable<T> source, string? filter);

	/// <summary>
	/// 정렬·페이징만 적용 (orderBy 가 비면 id 순). 뒤에 Select 로 다른 형태를 조회할 때 사용
	/// </summary>
	IQueryable<T> ApplyOrderingAndPaging<T>(IQueryable<T> source, ListRequestDto query);
}
