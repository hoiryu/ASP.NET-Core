using Backend.Domain.LeaveAllocations.ValueObjects;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Backend.Infrastructure.Persistence.Converters;

internal sealed class LeaveAllocationIdConverter()
	: ValueConverter<LeaveAllocationId, Guid>(id => id.Value, value => new LeaveAllocationId(value));
