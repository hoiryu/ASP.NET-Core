using FluentValidation.Results;

namespace Backend.Application.Common.Exceptions;

/// <summary>
/// 요청 값 검증 실패 → 400 (ValidationProblemDetails, errors: 속성 이름 → 메시지 목록)
/// </summary>
public class ValidationException : Exception
{
	public ValidationException()
		: base("One or more validation failures have occurred.")
	{
		Errors = new Dictionary<string, string[]>();
	}

	public ValidationException(IEnumerable<ValidationFailure> failures)
		: this()
	{
		Errors = failures
			.GroupBy(e => e.PropertyName, e => e.ErrorMessage)
			.ToDictionary(failureGroup => failureGroup.Key, failureGroup => failureGroup.ToArray());
	}

	/// <summary>
	/// validator 밖에서 발견한 오류 (Gridify 필드·문법, Identity 규칙, DB 값 오류 등)
	/// </summary>
	public ValidationException(string propertyName, IEnumerable<string> messages, Exception? innerException = null)
		: base("One or more validation failures have occurred.", innerException)
	{
		Errors = new Dictionary<string, string[]> { [propertyName] = [.. messages] };
	}

	public IDictionary<string, string[]> Errors { get; }
}
