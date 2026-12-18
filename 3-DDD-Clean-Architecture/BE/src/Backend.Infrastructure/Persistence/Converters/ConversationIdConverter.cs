using Backend.Domain.Conversations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Backend.Infrastructure.Persistence.Converters;

internal sealed class ConversationIdConverter()
	: ValueConverter<ConversationId, Guid>(id => id.Value, value => new ConversationId(value));
