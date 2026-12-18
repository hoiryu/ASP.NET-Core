using Backend.Domain.Conversations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Backend.Infrastructure.Persistence.Converters;

internal sealed class MessageContentConverter()
	: ValueConverter<MessageContent, string>(content => content.Value, value => MessageContent.Create(value));
