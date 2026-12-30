using Backend.Domain.LeaveRequests;
using Backend.Domain.LeaveRequests.ValueObjects;

namespace Backend.Application.Contracts.Persistence.Repositories;

/// <summary>
/// LeaveRequest 조회·추가·삭제 (Infrastructure 가 구현). 저장은 IUnitOfWork
/// </summary>
public interface ILeaveRequestRepository
{
	/// <summary>
	/// 휴가 신청 한 건 (변경 추적). 없으면 null
	/// </summary>
	Task<LeaveRequest?> GetByIdAsync(LeaveRequestId id, CancellationToken cancellationToken);

	void Add(LeaveRequest leaveRequest);

	void Remove(LeaveRequest leaveRequest);
}
