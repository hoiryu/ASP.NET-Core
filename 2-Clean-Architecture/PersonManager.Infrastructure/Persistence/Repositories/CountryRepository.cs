using Microsoft.EntityFrameworkCore;
using PersonManager.Application.Common.Dtos;
using PersonManager.Application.Common.Repositories;
using PersonManager.Domain.Entities;
using PersonManager.Infrastructure.Gridify;

namespace PersonManager.Infrastructure.Persistence.Repositories;

internal sealed class CountryRepository(ApplicationDbContext _context, IListQueryService _listQuery)
	: ICountryRepository
{
	public Task<PagedResponseDto<Country>> GetPagedAsync(ListRequestDto query, CancellationToken cancellationToken) =>
		_listQuery.ToPagedResponseAsync(_context.Countries.AsNoTracking(), query, cancellationToken);

	public Task<List<Country>> GetByFilterAsync(string filter, CancellationToken cancellationToken) =>
		_listQuery.ApplyFilter(_context.Countries, filter).ToListAsync(cancellationToken);

	public Task<Country?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
		_context.Countries.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

	public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken) =>
		_context.Countries.AnyAsync(c => c.Id == id, cancellationToken);

	public void AddRange(IEnumerable<Country> countries) => _context.Countries.AddRange(countries);

	public void RemoveRange(IEnumerable<Country> countries) => _context.Countries.RemoveRange(countries);
}
