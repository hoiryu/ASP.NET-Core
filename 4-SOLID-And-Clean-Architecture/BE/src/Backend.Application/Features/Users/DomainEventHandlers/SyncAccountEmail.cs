using Backend.Application.Contracts.Identity;
using Backend.Domain.Users.DomainEvents;

namespace Backend.Application.Features.Users.DomainEventHandlers;

/// <summary>
/// User 의 email 이 바뀌면 로그인 계정의 email·계정명도 맞춘다 (기존 토큰 무효화). 저장 직전에 실행되어 같은 트랜잭션으로 저장된다
/// </summary>
public class SyncAccountEmail(IIdentityService _identityService) : INotificationHandler<UserEmailChangedEvent>
{
	public async ValueTask Handle(UserEmailChangedEvent notification, CancellationToken cancellationToken) =>
		await _identityService.ChangeEmailAsync(notification.UserId, notification.NewEmail);
}
