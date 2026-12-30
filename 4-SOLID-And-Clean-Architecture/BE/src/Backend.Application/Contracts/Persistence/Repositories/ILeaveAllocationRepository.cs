using Backend.Domain.LeaveAllocations;
using Backend.Domain.LeaveAllocations.ValueObjects;

namespace Backend.Application.Contracts.Persistence.Repositories;

/// <summary>
/// LeaveAllocation 조회·추가·삭제 (Infrastructure 가 구현). 저장은 IUnitOfWork
/// </summary>
public interface ILeaveAllocationRepository
{
	/// <summary>
	/// 휴가 할당 한 건 (변경 추적). 없으면 null
	/// </summary>
	Task<LeaveAllocation?> GetByIdAsync(LeaveAllocationId id, CancellationToken cancellationToken);

	void Add(LeaveAllocation leaveAllocation);

	void Remove(LeaveAllocation leaveAllocation);
}
