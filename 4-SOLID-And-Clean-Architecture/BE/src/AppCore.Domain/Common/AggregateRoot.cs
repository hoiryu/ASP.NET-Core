namespace AppCore.Domain.Common;

/// <summary>
/// Aggregate 의 진입점. Repository 는 Aggregate Root 단위로만 두고, 내부 Entity 는 Root 의 메서드로만 바꾼다
/// </summary>
public abstract class AggregateRoot<TId> : Entity<TId>, IAggregateRoot
	where TId : struct, IEquatable<TId>
{
	private readonly List<DomainEvent> _domainEvents = [];

	// 감사 기록. 저장할 때 Infrastructure 가 채우므로 저장 전에는 비어 있다. 도메인 규칙에는 쓰지 않는다

	/// <summary>
	/// 생성 시각 (UTC)
	/// </summary>
	public DateTime CreatedAt { get; private set; }

	/// <summary>
	/// 생성한 사용자 Id. 익명 요청(가입 등)이면 null
	/// </summary>
	public Guid? CreatedBy { get; private set; }

	/// <summary>
	/// 마지막 수정 시각 (UTC). 수정한 적이 없으면 CreatedAt 과 같다
	/// </summary>
	public DateTime UpdatedAt { get; private set; }

	/// <summary>
	/// 마지막으로 수정한 사용자 Id. 익명 요청이면 null
	/// </summary>
	public Guid? UpdatedBy { get; private set; }

	public IReadOnlyCollection<DomainEvent> DomainEvents => _domainEvents.AsReadOnly();

	public void ClearDomainEvents() => _domainEvents.Clear();

	/// <summary>
	/// 이벤트를 모아 둔다. 발행은 저장할 때 Infrastructure 가 한다
	/// </summary>
	protected void Raise(DomainEvent domainEvent) => _domainEvents.Add(domainEvent);
}
