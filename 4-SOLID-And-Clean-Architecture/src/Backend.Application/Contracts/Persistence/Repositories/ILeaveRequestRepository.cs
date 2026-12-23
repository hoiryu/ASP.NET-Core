using Backend.Application.Contracts.Persistence.Common;
using Backend.Domain;

namespace Backend.Application.Contracts.Persistence.Repositories;

public class ILeaveRequestRepository : IGenericRepository<LeaveRequest>
{
	public Task<LeaveRequest> CreateAsync(LeaveRequest entity)
	{
		throw new NotImplementedException();
	}

	public Task<LeaveRequest> DeleteAsync(LeaveRequest entity)
	{
		throw new NotImplementedException();
	}

	public Task<LeaveRequest> GetAsync(Guid id)
	{
		throw new NotImplementedException();
	}

	public Task<LeaveRequest> GetByIdAsync(LeaveRequest entity)
	{
		throw new NotImplementedException();
	}

	public Task<LeaveRequest> UpdateAsync(LeaveRequest entity)
	{
		throw new NotImplementedException();
	}
}
