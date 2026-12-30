namespace Backend.Domain.Common;

/// <summary>
/// 모든 Entity 의 기반. 속성 값이 아니라 Id 로 구분되어, 타입과 Id 가 같으면 같은 Entity 이다
/// Aggregate 내부 Entity 의 Id 는 그 Aggregate 안에서만 유일하므로, 다른 Aggregate 의 것과 비교하지 않는다
/// </summary>
/// <typeparam name="TId">강타입 ID (UserId 등)</typeparam>
public abstract class Entity<TId> : IEquatable<Entity<TId>>
	where TId : struct, IEquatable<TId>
{
	public TId Id { get; protected init; }

	public static bool operator ==(Entity<TId>? left, Entity<TId>? right) => Equals(left, right);

	public static bool operator !=(Entity<TId>? left, Entity<TId>? right) => !Equals(left, right);

	/// <summary>
	/// Id 가 아직 없으면(기본값) 같은 인스턴스일 때만 같다
	/// </summary>
	public bool Equals(Entity<TId>? other) =>
		ReferenceEquals(this, other)
		|| (other is not null && GetType() == other.GetType() && !Id.Equals(default) && Id.Equals(other.Id));

	public sealed override bool Equals(object? obj) => Equals(obj as Entity<TId>);

	public sealed override int GetHashCode() => HashCode.Combine(GetType(), Id);
}
