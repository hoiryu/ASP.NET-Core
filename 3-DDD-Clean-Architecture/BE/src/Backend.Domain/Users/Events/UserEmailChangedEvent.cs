using Backend.Domain.Common;

namespace Backend.Domain.Users.Events;

public sealed record UserEmailChangedEvent(UserId UserId, Email NewEmail) : DomainEvent;
