namespace AppCore.Application.Features.Common.Dtos;

/// <summary>
/// 목록 조회 조건 (filter·orderBy 는 Gridify 문법 문자열, page 는 1부터)
/// </summary>
public sealed record PagedRequestDto(string? Filter, string? OrderBy, int Page, int PageSize)
{
	public const int DefaultPage = 1;
	public const int DefaultPageSize = 20;
	public const int MaxPageSize = 100;
}
