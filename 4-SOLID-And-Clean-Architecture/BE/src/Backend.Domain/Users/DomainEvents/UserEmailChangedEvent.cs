using Backend.Domain.Common;
using Backend.Domain.Users.ValueObjects;

namespace Backend.Domain.Users.DomainEvents;

public sealed record UserEmailChangedEvent(UserId UserId, Email NewEmail) : DomainEvent;
