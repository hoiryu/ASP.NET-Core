using Backend.Domain.LeaveTypes;
using Backend.Domain.LeaveTypes.ValueObjects;

namespace Backend.Application.Contracts.Persistence.Repositories;

/// <summary>
/// LeaveType 조회·추가·삭제 (Infrastructure 가 구현). 저장은 IUnitOfWork
/// </summary>
public interface ILeaveTypeRepository
{
	/// <summary>
	/// 휴가 유형 한 건 (변경 추적). 없으면 null
	/// </summary>
	Task<LeaveType?> GetByIdAsync(LeaveTypeId id, CancellationToken cancellationToken);

	void Add(LeaveType leaveType);

	void Remove(LeaveType leaveType);
}
