using Mediator;

namespace Backend.Domain.Common;

/// <summary>
/// 도메인에서 일어난 일 (이름은 과거형). 처리는 Application 의 INotificationHandler 가 한다
/// </summary>
public abstract record DomainEvent : INotification;
