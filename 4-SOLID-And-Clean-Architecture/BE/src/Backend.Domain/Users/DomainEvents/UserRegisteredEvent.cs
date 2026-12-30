using Backend.Domain.Common;
using Backend.Domain.Users.ValueObjects;

namespace Backend.Domain.Users.DomainEvents;

public sealed record UserRegisteredEvent(UserId UserId) : DomainEvent;
