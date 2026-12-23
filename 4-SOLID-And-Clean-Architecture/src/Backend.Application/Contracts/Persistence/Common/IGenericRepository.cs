namespace Backend.Application.Contracts.Persistence.Common;

public interface IGenericRepository<T>
	where T : class
{
	Task<T> CreateAsync(T entity);

	Task<T> GetAsync(Guid id);

	Task<T> GetByIdAsync(T entity);

	Task<T> UpdateAsync(T entity);

	Task<T> DeleteAsync(T entity);
}
