using Backend.Domain.Users.DomainEvents;
using Microsoft.Extensions.Logging;

namespace Backend.Application.Features.Users.DomainEventHandlers;

/// <summary>
/// 가입 로그. 저장 직전에 실행되므로 저장이 실패해도 로그는 남을 수 있다
/// </summary>
public class LogUserRegistered(ILogger<LogUserRegistered> _logger) : INotificationHandler<UserRegisteredEvent>
{
	public ValueTask Handle(UserRegisteredEvent notification, CancellationToken cancellationToken)
	{
		if (_logger.IsEnabled(LogLevel.Information))
			_logger.LogInformation("Registering user {UserId}", notification.UserId.Value);

		return ValueTask.CompletedTask;
	}
}
