namespace Backend.Domain.Common;

/// <summary>
/// Id 타입과 상관없이 모든 Aggregate Root 를 가리키는 타입. Infrastructure 가 도메인 이벤트 발행과 감사 기록에 쓴다
/// 직접 구현하지 않고 AggregateRoot&lt;TId&gt; 를 상속한다
/// </summary>
public interface IAggregateRoot
{
	DateTime CreatedAt { get; }

	Guid? CreatedBy { get; }

	DateTime UpdatedAt { get; }

	Guid? UpdatedBy { get; }

	IReadOnlyCollection<DomainEvent> DomainEvents { get; }

	void ClearDomainEvents();
}
