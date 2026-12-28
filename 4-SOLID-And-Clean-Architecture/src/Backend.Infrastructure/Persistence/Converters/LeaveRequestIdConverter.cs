using Backend.Domain.LeaveRequests.ValueObjects;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Backend.Infrastructure.Persistence.Converters;

internal sealed class LeaveRequestIdConverter()
	: ValueConverter<LeaveRequestId, Guid>(id => id.Value, value => new LeaveRequestId(value));
