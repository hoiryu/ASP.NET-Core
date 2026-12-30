namespace AppCore.Api.Common;

/// <summary>
/// 목록 조회 쿼리스트링 (filter, orderBy, page, pageSize) 바인딩용
/// page, pageSize 가 필수 파라미터가 되지 않도록 nullable 로 받는다 (기본값은 엔드포인트가 채움)
/// </summary>
public sealed class PagedQueryParameters
{
	public string? Filter { get; init; }
	public string? OrderBy { get; init; }
	public int? Page { get; init; }
	public int? PageSize { get; init; }
}
