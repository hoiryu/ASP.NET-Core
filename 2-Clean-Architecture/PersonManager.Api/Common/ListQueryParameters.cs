using PersonManager.Application.Common.Dtos;

namespace PersonManager.Api.Common;

/// <summary>
/// 목록 조회 쿼리스트링 (filter, orderBy, page, pageSize) 바인딩용
/// page, pageSize 가 필수 파라미터가 되지 않도록 nullable 로 받는다
/// </summary>
public sealed class ListQueryParameters
{
	public string? Filter { get; init; }
	public string? OrderBy { get; init; }
	public int? Page { get; init; }
	public int? PageSize { get; init; }

	/// <summary>
	/// 값이 없는 page, pageSize 는 ListRequestDto 기본값(1, 20)을 유지
	/// </summary>
	public ListRequestDto ToListRequestDto()
	{
		var query = new ListRequestDto(Filter, OrderBy);

		if (Page is int page)
			query = query with { Page = page };
		if (PageSize is int pageSize)
			query = query with { PageSize = pageSize };

		return query;
	}
}
