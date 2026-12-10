using Microsoft.Extensions.Logging;
using PersonManager.Application.Common.Exceptions;
using PersonManager.Domain.Common.Exceptions;
using ValidationException = PersonManager.Application.Common.Exceptions.ValidationException;

namespace PersonManager.Application.Common.Behaviours;

/// <summary>
/// 처리 중 예상하지 못한 예외를 요청 이름과 함께 기록하고 다시 던진다
/// 클라이언트 원인 예외(검증·충돌·도메인 규칙·권한)는 4xx 응답으로 처리되므로 기록하지 않는다
/// </summary>
public class UnhandledExceptionBehaviour<TMessage, TResponse>(ILogger<TMessage> _logger)
	: IPipelineBehavior<TMessage, TResponse>
	where TMessage : IMessage
{
	public async ValueTask<TResponse> Handle(
		TMessage message,
		MessageHandlerDelegate<TMessage, TResponse> next,
		CancellationToken cancellationToken
	)
	{
		try
		{
			return await next(message, cancellationToken);
		}
		catch (Exception ex) when (!IsClientError(ex))
		{
			_logger.LogError(ex, "Unhandled Exception for Request {Name}", typeof(TMessage).Name);

			throw;
		}
	}

	private static bool IsClientError(Exception ex) =>
		ex
			is ValidationException
				or ConflictException
				or DomainException
				or ForbiddenAccessException
				or UnauthorizedAccessException;
}
