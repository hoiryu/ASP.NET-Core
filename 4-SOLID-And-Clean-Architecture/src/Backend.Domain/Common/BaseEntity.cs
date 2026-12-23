namespace Backend.Domain.Common;

/// <summary>
/// 모든 Entity 의 기반 (템플릿의 BaseEntity, 키는 Guid)
/// Id 는 저장할 때 EF Core 가 SQL Server 정렬 순서에 맞는 순차 Guid 로 생성한다
/// </summary>
public abstract class BaseEntity
{
	public Guid Id { get; protected set; }

	public DateTime CreatedAt { get; protected set; }

	public DateTime UpdatedAt { get; protected set; }
}
