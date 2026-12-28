using System.Diagnostics;
using Backend.Application.Contracts.Identity;
using Microsoft.Extensions.Logging;

namespace Backend.Application.Behaviours;

/// <summary>
/// 500ms 를 넘는 요청을 경고로 기록 (요청 이름·사용자). 요청 본문은 남기지 않는다
/// </summary>
public class PerformanceBehaviour<TMessage, TResponse>(
	ILogger<TMessage> _logger,
	IUser _user,
	IIdentityService _identityService
) : IPipelineBehavior<TMessage, TResponse>
	where TMessage : IMessage
{
	private const long ThresholdMilliseconds = 500;

	public async ValueTask<TResponse> Handle(
		TMessage message,
		MessageHandlerDelegate<TMessage, TResponse> next,
		CancellationToken cancellationToken
	)
	{
		long start = Stopwatch.GetTimestamp();

		var response = await next(message, cancellationToken);

		long elapsedMilliseconds = (long)Stopwatch.GetElapsedTime(start).TotalMilliseconds;

		if (elapsedMilliseconds > ThresholdMilliseconds)
		{
			string userId = _user.Id ?? string.Empty;
			string? userName = string.IsNullOrEmpty(userId) ? null : await _identityService.GetUserNameAsync(userId);

			_logger.LogWarning(
				"Long Running Request: {Name} ({ElapsedMilliseconds} milliseconds) {@UserId} {@UserName}",
				typeof(TMessage).Name,
				elapsedMilliseconds,
				userId,
				userName
			);
		}

		return response;
	}
}
