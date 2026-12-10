using global::Gridify;
using global::Gridify.EntityFramework;
using Microsoft.Extensions.DependencyInjection;
using PersonManager.Application.Common.Dtos;
using ValidationException = PersonManager.Application.Common.Exceptions.ValidationException;

namespace PersonManager.Infrastructure.Gridify;

/// <summary>
/// IListQueryService 의 Gridify 구현. Entity 별 허용 필드는 등록된 IGridifyMapper&lt;T&gt; (*GridifyMapper) 를 쓴다
/// </summary>
internal sealed class GridifyListQueryService(IServiceProvider _serviceProvider) : IListQueryService
{
	// orderBy 가 비면 넣는 기본 정렬 (ORDER BY 없는 OFFSET/FETCH 는 순서 보장 안 됨)
	private const string DefaultOrderBy = "id";

	public async Task<PagedResponseDto<T>> ToPagedResponseAsync<T>(
		IQueryable<T> source,
		ListRequestDto query,
		CancellationToken cancellationToken
	)
	{
		IGridifyMapper<T> mapper = GetMapper<T>();
		GridifyQuery gridifyQuery = new()
		{
			Filter = query.Filter,
			OrderBy = string.IsNullOrWhiteSpace(query.OrderBy) ? DefaultOrderBy : query.OrderBy,
			Page = query.Page,
			PageSize = query.PageSize,
		};
		EnsureValid(gridifyQuery, mapper);

		// COUNT 쿼리 + (WHERE + ORDER BY + OFFSET/FETCH) 쿼리
		Paging<T> paging = await source.GridifyAsync(gridifyQuery, cancellationToken, mapper);

		return new PagedResponseDto<T>(paging.Count, paging.Data);
	}

	public IQueryable<T> ApplyFilter<T>(IQueryable<T> source, string? filter)
	{
		IGridifyMapper<T> mapper = GetMapper<T>();
		EnsureValid(new GridifyQuery { Filter = filter }, mapper);

		return source.ApplyFiltering(filter, mapper);
	}

	public IQueryable<T> ApplyOrderingAndPaging<T>(IQueryable<T> source, ListRequestDto query)
	{
		IGridifyMapper<T> mapper = GetMapper<T>();
		GridifyQuery gridifyQuery = new()
		{
			OrderBy = string.IsNullOrWhiteSpace(query.OrderBy) ? DefaultOrderBy : query.OrderBy,
			Page = query.Page,
			PageSize = query.PageSize,
		};
		EnsureValid(gridifyQuery, mapper);

		return source.ApplyOrderingAndPaging(gridifyQuery, mapper);
	}

	private IGridifyMapper<T> GetMapper<T>() => _serviceProvider.GetRequiredService<IGridifyMapper<T>>();

	// mapper 에 없는 필드·잘못된 문법이면 ValidationException (→ 400)
	private static void EnsureValid<T>(IGridifyQuery query, IGridifyMapper<T> mapper)
	{
		if (!query.IsValid(out var errors, mapper))
			throw new ValidationException("query", errors);
	}
}
