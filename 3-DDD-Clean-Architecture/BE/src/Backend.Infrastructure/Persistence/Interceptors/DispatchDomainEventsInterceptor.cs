using Backend.Domain.Common;
using Mediator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Backend.Infrastructure.Persistence.Interceptors;

/// <summary>
/// 저장 직전에 추적 중인 Aggregate 의 도메인 이벤트를 발행한다
/// 핸들러의 변경은 같은 SaveChanges(트랜잭션)로 저장되고, 핸들러가 실패하면 저장도 취소된다
/// 핸들러 안에서 SaveChangesAsync 를 호출하지 않는다. 메일 발송 같은 외부 작업은 저장 실패 시 되돌릴 수 없으므로 여기서 하지 않는다
/// </summary>
internal sealed class DispatchDomainEventsInterceptor(IPublisher _publisher) : SaveChangesInterceptor
{
	/// <summary>
	/// 이벤트 핸들러가 비동기라 동기 저장에서는 발행할 수 없다. 이벤트가 조용히 누락되지 않도록 막는다
	/// </summary>
	public override InterceptionResult<int> SavingChanges(
		DbContextEventData eventData,
		InterceptionResult<int> result
	) =>
		eventData.Context is DbContext context && GetAggregatesWithEvents(context).Count > 0
			? throw new InvalidOperationException("Use SaveChangesAsync to dispatch domain events.")
			: result;

	public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
		DbContextEventData eventData,
		InterceptionResult<int> result,
		CancellationToken cancellationToken = default
	)
	{
		if (eventData.Context is DbContext context)
			await DispatchAsync(context, cancellationToken);

		return result;
	}

	private async Task DispatchAsync(DbContext context, CancellationToken cancellationToken)
	{
		// 핸들러가 다른 Aggregate 를 바꿔 새 이벤트가 생길 수 있으므로 없어질 때까지 반복
		while (GetAggregatesWithEvents(context) is { Count: > 0 } aggregates)
		{
			List<DomainEvent> domainEvents = [.. aggregates.SelectMany(a => a.DomainEvents)];
			aggregates.ForEach(a => a.ClearDomainEvents());

			// object 로 넘겨 실제 이벤트 타입의 핸들러를 찾게 한다
			foreach (object domainEvent in domainEvents)
				await _publisher.Publish(domainEvent, cancellationToken);
		}
	}

	private static List<IHasDomainEvents> GetAggregatesWithEvents(DbContext context) =>
		[
			.. context
				.ChangeTracker.Entries<IHasDomainEvents>()
				.Select(e => e.Entity)
				.Where(a => a.DomainEvents.Count > 0),
		];
}
