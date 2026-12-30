using Backend.Application.Exceptions;

namespace Backend.Application.Contracts.Persistence;

public static class UnitOfWorkExtensions
{
	private const int MaxAttempts = 10;

	extension(IUnitOfWork unitOfWork)
	{
		/// <summary>
		/// 동시 요청과 충돌(ConflictException)하면 추적 중인 변경을 버리고 처음부터 다시 실행한다
		/// action 은 조회부터 SaveChangesAsync 까지 모두 포함해야 한다. 끝까지 충돌하면 ConflictException (→ 409)
		/// </summary>
		public async Task<T> RetryOnConflictAsync<T>(Func<Task<T>> action, CancellationToken cancellationToken)
		{
			for (int attempt = 1; ; attempt++)
			{
				try
				{
					return await action();
				}
				catch (ConflictException) when (attempt < MaxAttempts)
				{
					unitOfWork.DiscardChanges();
					// 충돌한 요청들이 다시 동시에 부딪히지 않도록 무작위로 대기
					await Task.Delay(Random.Shared.Next(5, 20 * attempt), cancellationToken);
				}
			}
		}
	}
}
