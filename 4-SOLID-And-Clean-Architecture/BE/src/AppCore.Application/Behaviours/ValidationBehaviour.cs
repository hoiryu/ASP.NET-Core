using System.ComponentModel.DataAnnotations;
using ValidationException = AppCore.Application.Exceptions.ValidationException;

namespace AppCore.Application.Behaviours;

/// <summary>
/// 요청 속성의 검증 attribute([Required] 등)를 검사하고, 실패가 있으면 ValidationException (→ 400)
/// positional record 는 [property: Required] 처럼 속성에 붙여야 검사된다. 중첩 객체 안은 검사하지 않는다
/// </summary>
public class ValidationBehaviour<TMessage, TResponse>(IServiceProvider _serviceProvider)
	: IPipelineBehavior<TMessage, TResponse>
	where TMessage : IMessage
{
	public async ValueTask<TResponse> Handle(
		TMessage message,
		MessageHandlerDelegate<TMessage, TResponse> next,
		CancellationToken cancellationToken
	)
	{
		var context = new ValidationContext(message, _serviceProvider, items: null);
		List<ValidationResult> results = [];

		if (
			!await Validator.TryValidateObjectAsync(
				message,
				context,
				results,
				validateAllProperties: true,
				cancellationToken
			)
		)
			throw new ValidationException(results);

		return await next(message, cancellationToken);
	}
}
