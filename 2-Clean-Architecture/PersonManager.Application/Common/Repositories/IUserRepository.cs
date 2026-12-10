using PersonManager.Application.Common.Dtos;
using PersonManager.Application.Common.Repositories.Dtos;
using PersonManager.Domain.Entities;

namespace PersonManager.Application.Common.Repositories;

/// <summary>
/// User 조회·추가·삭제 (Infrastructure 가 구현). 저장은 IUnitOfWork
/// filter·orderBy 의 허용 필드·문법이 틀리면 ValidationException (→ 400)
/// </summary>
public interface IUserRepository
{
	/// <summary>
	/// filter·정렬·페이징을 적용한 사용자 + 역할과 전체 건수 (조회 전용, 변경 추적 안 함)
	/// </summary>
	Task<PagedResponseDto<UserWithRolesProjectionDto>> GetPagedAsync(ListRequestDto query, CancellationToken cancellationToken);

	/// <summary>
	/// 사용자 한 명 + 역할 (조회 전용). 없으면 null
	/// </summary>
	Task<UserWithRolesProjectionDto?> GetWithRolesAsync(Guid id, CancellationToken cancellationToken);

	/// <summary>
	/// filter 에 맞는 사용자 (변경 추적: 일괄 수정·삭제 대상)
	/// </summary>
	Task<List<User>> GetByFilterAsync(string filter, CancellationToken cancellationToken);

	void Add(User user);

	void RemoveRange(IEnumerable<User> users);
}
