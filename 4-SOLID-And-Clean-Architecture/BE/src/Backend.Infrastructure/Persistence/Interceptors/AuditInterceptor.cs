using Backend.Application.Contracts.Identity;
using Backend.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Backend.Infrastructure.Persistence.Interceptors;

/// <summary>
/// 저장 직전에 Aggregate Root 의 생성·수정 시각(UTC)과 사용자를 채운다. 생성할 때는 수정 값도 같은 값으로 채운다
/// 이벤트 핸들러의 변경도 기록하도록 DispatchDomainEventsInterceptor 뒤에 등록한다
/// </summary>
internal sealed class AuditInterceptor(IUser _user, TimeProvider _timeProvider) : SaveChangesInterceptor
{
	public override InterceptionResult<int> SavingChanges(
		DbContextEventData eventData,
		InterceptionResult<int> result
	)
	{
		Stamp(eventData.Context);
		return result;
	}

	public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
		DbContextEventData eventData,
		InterceptionResult<int> result,
		CancellationToken cancellationToken = default
	)
	{
		Stamp(eventData.Context);
		return ValueTask.FromResult(result);
	}

	private void Stamp(DbContext? context)
	{
		if (context is null)
			return;

		DateTime now = _timeProvider.GetUtcNow().UtcDateTime;
		Guid? userId = Guid.TryParse(_user.Id, out Guid id) ? id : null;

		foreach (EntityEntry<IAggregateRoot> entry in context.ChangeTracker.Entries<IAggregateRoot>())
		{
			if (entry.State is not (EntityState.Added or EntityState.Modified))
				continue;

			if (entry.State is EntityState.Added)
			{
				entry.Property(a => a.CreatedAt).CurrentValue = now;
				entry.Property(a => a.CreatedBy).CurrentValue = userId;
			}

			entry.Property(a => a.UpdatedAt).CurrentValue = now;
			entry.Property(a => a.UpdatedBy).CurrentValue = userId;
		}
	}
}
