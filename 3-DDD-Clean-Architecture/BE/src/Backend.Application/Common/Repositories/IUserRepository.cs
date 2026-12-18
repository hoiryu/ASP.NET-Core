using Backend.Application.Common.Dtos;
using Backend.Application.Common.Repositories.Dtos;
using Backend.Domain.Users;

namespace Backend.Application.Common.Repositories;

/// <summary>
/// User 조회·추가·삭제 (Infrastructure 가 구현). 저장은 IUnitOfWork
/// filter·orderBy 의 허용 필드·문법이 틀리면 ValidationException (→ 400)
/// </summary>
public interface IUserRepository
{
	/// <summary>
	/// filter·정렬·페이징을 적용한 사용자 + 역할과 전체 건수 (조회 전용, 변경 추적 안 함)
	/// </summary>
	Task<PagedResponseDto<UserWithRolesProjectionDto>> GetPagedAsync(
		ListRequestDto query,
		CancellationToken cancellationToken
	);

	/// <summary>
	/// 사용자 한 명 + 역할 (조회 전용). 없으면 null
	/// </summary>
	Task<UserWithRolesProjectionDto?> GetWithRolesAsync(UserId id, CancellationToken cancellationToken);

	/// <summary>
	/// 이름에 keyword 가 들어간 사용자를 이름순으로 최대 limit 명. exclude 는 뺀다 (조회 전용)
	/// </summary>
	Task<List<UserSummaryProjectionDto>> SearchByNameAsync(
		string keyword,
		UserId exclude,
		int limit,
		CancellationToken cancellationToken
	);

	/// <summary>
	/// filter 에 맞는 사용자 (변경 추적: 일괄 수정·삭제 대상)
	/// </summary>
	Task<List<User>> GetByFilterAsync(string filter, CancellationToken cancellationToken);

	/// <summary>
	/// 사용자 한 명 (변경 추적). 없으면 null
	/// </summary>
	Task<User?> GetByIdAsync(UserId id, CancellationToken cancellationToken);

	void Add(User user);

	void RemoveRange(IEnumerable<User> users);
}
