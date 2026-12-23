using Backend.Application.Contracts.Persistence.Common;
using Backend.Domain;

namespace Backend.Application.Contracts.Persistence.Repositories;

public class ILeaveTypeRepository : IGenericRepository<LeaveType>
{
	public Task<LeaveType> CreateAsync(LeaveType entity)
	{
		throw new NotImplementedException();
	}

	public Task<LeaveType> DeleteAsync(LeaveType entity)
	{
		throw new NotImplementedException();
	}

	public Task<LeaveType> GetAsync(Guid id)
	{
		throw new NotImplementedException();
	}

	public Task<LeaveType> GetByIdAsync(LeaveType entity)
	{
		throw new NotImplementedException();
	}

	public Task<LeaveType> UpdateAsync(LeaveType entity)
	{
		throw new NotImplementedException();
	}
}
