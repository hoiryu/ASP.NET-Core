using Backend.Domain.Users.ValueObjects;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Backend.Infrastructure.Persistence.Converters;

internal sealed class EmailConverter()
	: ValueConverter<Email, string>(email => email.Value, value => Email.Create(value));
