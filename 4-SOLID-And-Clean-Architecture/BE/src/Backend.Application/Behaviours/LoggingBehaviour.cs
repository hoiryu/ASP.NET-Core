using System.Collections;
using Backend.Application.Contracts.Identity;
using Microsoft.Extensions.Logging;

namespace Backend.Application.Behaviours;

/// <summary>
/// 요청 시작 로그 (요청 이름·사용자)와, 생성·수정·삭제 요청의 영향받은 행 수 로그
/// 요청 본문은 비밀번호 등이 있을 수 있어 남기지 않는다
/// </summary>
public class LoggingBehaviour<TMessage, TResponse>(ILogger<TMessage> _logger, IUser _user)
	: IPipelineBehavior<TMessage, TResponse>
	where TMessage : IMessage
{
	public async ValueTask<TResponse> Handle(
		TMessage message,
		MessageHandlerDelegate<TMessage, TResponse> next,
		CancellationToken cancellationToken
	)
	{
		string name = typeof(TMessage).Name;

		if (_logger.IsEnabled(LogLevel.Information))
			_logger.LogInformation("Request: {Name} {@UserId}", name, _user.Id ?? string.Empty);

		var response = await next(message, cancellationToken);

		// 반환값이 행 수(int, 수정·삭제)나 생성된 항목 목록(생성)이면 영향받은 행 수로 기록
		int? affectedCount = response switch
		{
			int count => count,
			ICollection collection => collection.Count,
			_ => null,
		};

		if (affectedCount is not null && _logger.IsEnabled(LogLevel.Information))
			_logger.LogInformation("Request: {Name} affected {AffectedCount}", name, affectedCount);

		return response;
	}
}
