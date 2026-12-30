namespace AppCore.Application.Contracts.Persistence;

/// <summary>
/// Repository 들의 변경(추가·수정·삭제)을 한 번에 저장 (Infrastructure 의 ApplicationDbContext 가 구현)
/// 핸들러는 마지막에 한 번만 호출한다 (트랜잭션 하나. 같은 요청의 Identity 계정 변경도 함께 저장)
/// DB 제약 위반·동시 수정 충돌은 Application 예외(ConflictException·ValidationException)로 변환된다
/// </summary>
public interface IUnitOfWork
{
	Task<int> SaveChangesAsync(CancellationToken cancellationToken);

	/// <summary>
	/// 추적 중인 변경을 모두 버린다 (충돌 후 다시 조회해 재시도할 때)
	/// </summary>
	void DiscardChanges();
}
