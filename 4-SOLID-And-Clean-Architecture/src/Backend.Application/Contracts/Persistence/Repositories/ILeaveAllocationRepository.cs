using Backend.Application.Contracts.Persistence.Common;
using Backend.Domain;

namespace Backend.Application.Contracts.Persistence.Repositories;

public class ILeaveAllocationRepository : IGenericRepository<LeaveAllocation>
{
	public Task<LeaveAllocation> CreateAsync(LeaveAllocation entity)
	{
		throw new NotImplementedException();
	}

	public Task<LeaveAllocation> DeleteAsync(LeaveAllocation entity)
	{
		throw new NotImplementedException();
	}

	public Task<LeaveAllocation> GetAsync(Guid id)
	{
		throw new NotImplementedException();
	}

	public Task<LeaveAllocation> GetByIdAsync(LeaveAllocation entity)
	{
		throw new NotImplementedException();
	}

	public Task<LeaveAllocation> UpdateAsync(LeaveAllocation entity)
	{
		throw new NotImplementedException();
	}
}
