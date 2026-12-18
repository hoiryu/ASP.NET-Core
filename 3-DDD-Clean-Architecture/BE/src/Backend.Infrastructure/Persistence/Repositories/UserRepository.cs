using Backend.Application.Common.Dtos;
using Backend.Application.Common.Repositories;
using Backend.Application.Common.Repositories.Dtos;
using Backend.Domain.Users;
using Backend.Infrastructure.Gridify;
using Microsoft.EntityFrameworkCore;

namespace Backend.Infrastructure.Persistence.Repositories;

/// <summary>
/// Domain User 조회·추가·삭제. ApplicationDbContext 가 상속한 Users 는 Identity 계정이라 Set&lt;User&gt;() 를 쓴다
/// </summary>
internal sealed class UserRepository(ApplicationDbContext _context, IListQueryService _listQuery) : IUserRepository
{
	private DbSet<User> Users => _context.Set<User>();

	public async Task<PagedResponseDto<UserWithRolesProjectionDto>> GetPagedAsync(
		ListRequestDto query,
		CancellationToken cancellationToken
	)
	{
		IQueryable<User> filtered = _listQuery.ApplyFilter(Users.AsNoTracking(), query.Filter);

		// COUNT 쿼리
		int count = await filtered.CountAsync(cancellationToken);

		// 사용자 페이지와 역할을 LEFT JOIN 으로 한 쿼리에
		List<UserWithRolesProjectionDto> data = await WithRoles(_listQuery.ApplyOrderingAndPaging(filtered, query))
			.ToListAsync(cancellationToken);

		return new PagedResponseDto<UserWithRolesProjectionDto>(count, data);
	}

	public Task<UserWithRolesProjectionDto?> GetWithRolesAsync(UserId id, CancellationToken cancellationToken) =>
		WithRoles(Users.AsNoTracking().Where(u => u.Id == id)).FirstOrDefaultAsync(cancellationToken);

	public Task<List<UserSummaryProjectionDto>> SearchByNameAsync(
		string keyword,
		UserId exclude,
		int limit,
		CancellationToken cancellationToken
	) =>
		Users
			.AsNoTracking()
			.Where(u => u.Id != exclude && u.Name.Contains(keyword))
			.OrderBy(u => u.Name)
			.ThenBy(u => u.Id)
			.Take(limit)
			.Select(u => new UserSummaryProjectionDto(u.Id, u.Name))
			.ToListAsync(cancellationToken);

	public Task<List<User>> GetByFilterAsync(string filter, CancellationToken cancellationToken) =>
		_listQuery.ApplyFilter(Users, filter).ToListAsync(cancellationToken);

	public Task<User?> GetByIdAsync(UserId id, CancellationToken cancellationToken) =>
		Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

	public void Add(User user) => Users.Add(user);

	public void RemoveRange(IEnumerable<User> users) => Users.RemoveRange(users);

	// 사용자마다 로그인 계정의 역할 이름(asp_net_user_roles JOIN asp_net_roles)을 함께 조회
	private IQueryable<UserWithRolesProjectionDto> WithRoles(IQueryable<User> users) =>
		users.Select(u => new UserWithRolesProjectionDto(
			u,
			(
				from account in _context.Users
				join userRole in _context.UserRoles on account.Id equals userRole.UserId
				join role in _context.Roles on userRole.RoleId equals role.Id
				where account.UserId == u.Id
				orderby role.Name
				select role.Name!
			).ToList()
		));
}
