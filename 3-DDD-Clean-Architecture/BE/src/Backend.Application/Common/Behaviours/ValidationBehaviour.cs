using ValidationException = Backend.Application.Common.Exceptions.ValidationException;

namespace Backend.Application.Common.Behaviours;

/// <summary>
/// 요청의 FluentValidation validator 를 모두 실행하고, 실패가 있으면 ValidationException (→ 400)
/// </summary>
public class ValidationBehaviour<TMessage, TResponse>(IEnumerable<IValidator<TMessage>> _validators)
	: IPipelineBehavior<TMessage, TResponse>
	where TMessage : IMessage
{
	public async ValueTask<TResponse> Handle(
		TMessage message,
		MessageHandlerDelegate<TMessage, TResponse> next,
		CancellationToken cancellationToken
	)
	{
		if (_validators.Any())
		{
			var context = new ValidationContext<TMessage>(message);

			// validator 가 같은 Scope 의 DbContext 를 쓰므로 동시에 실행하지 않는다
			List<FluentValidation.Results.ValidationFailure> failures = [];
			foreach (IValidator<TMessage> validator in _validators)
				failures.AddRange((await validator.ValidateAsync(context, cancellationToken)).Errors);

			if (failures.Count != 0)
				throw new ValidationException(failures);
		}

		return await next(message, cancellationToken);
	}
}
