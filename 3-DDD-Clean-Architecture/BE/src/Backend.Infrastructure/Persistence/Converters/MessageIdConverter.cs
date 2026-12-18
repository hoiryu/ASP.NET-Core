using Backend.Domain.Conversations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Backend.Infrastructure.Persistence.Converters;

internal sealed class MessageIdConverter()
	: ValueConverter<MessageId, Guid>(id => id.Value, value => new MessageId(value));
