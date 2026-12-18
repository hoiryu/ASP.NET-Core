namespace Backend.Domain.Common;

/// <summary>
/// 도메인 이벤트를 모아 두는 객체. Id 타입과 상관없이 모든 Aggregate Root 를 찾을 때 쓴다 (Infrastructure 의 이벤트 발행)
/// </summary>
public interface IHasDomainEvents
{
	IReadOnlyCollection<DomainEvent> DomainEvents { get; }

	void ClearDomainEvents();
}
