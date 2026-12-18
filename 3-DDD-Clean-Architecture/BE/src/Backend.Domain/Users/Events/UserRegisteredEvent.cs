using Backend.Domain.Common;

namespace Backend.Domain.Users.Events;

public sealed record UserRegisteredEvent(UserId UserId) : DomainEvent;
