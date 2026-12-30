using AppCore.Domain.Common;
using AppCore.Domain.Users.ValueObjects;

namespace AppCore.Domain.Users.DomainEvents;

public sealed record UserEmailChangedEvent(UserId UserId, Email NewEmail) : DomainEvent;
