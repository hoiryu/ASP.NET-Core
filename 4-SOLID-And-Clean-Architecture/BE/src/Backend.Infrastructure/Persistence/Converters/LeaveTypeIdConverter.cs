using Backend.Domain.LeaveTypes.ValueObjects;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Backend.Infrastructure.Persistence.Converters;

internal sealed class LeaveTypeIdConverter()
	: ValueConverter<LeaveTypeId, Guid>(id => id.Value, value => new LeaveTypeId(value));
