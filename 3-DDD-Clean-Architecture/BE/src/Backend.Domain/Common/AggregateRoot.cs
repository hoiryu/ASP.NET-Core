namespace Backend.Domain.Common;

/// <summary>
/// Aggregate 의 진입점. Repository 는 Aggregate Root 단위로만 두고, 내부 Entity 는 Root 의 메서드로만 바꾼다
/// </summary>
public abstract class AggregateRoot<TId> : Entity<TId>, IHasDomainEvents
	where TId : struct, IEquatable<TId>
{
	private readonly List<DomainEvent> _domainEvents = [];

	public IReadOnlyCollection<DomainEvent> DomainEvents => _domainEvents.AsReadOnly();

	public void ClearDomainEvents() => _domainEvents.Clear();

	/// <summary>
	/// 이벤트를 모아 둔다. 발행은 저장할 때 Infrastructure 가 한다
	/// </summary>
	protected void Raise(DomainEvent domainEvent) => _domainEvents.Add(domainEvent);
}
