using System.ComponentModel.DataAnnotations;

namespace AppCore.Application.Exceptions;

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

	public ValidationException(IEnumerable<ValidationResult> results)
		: this()
	{
		// 속성을 지정하지 않은 결과(요청 전체에 대한 오류)는 "request" 로 묶는다
		Errors = results
			.SelectMany(
				r => r.MemberNames.DefaultIfEmpty("request"),
				(r, name) => (name, message: r.ErrorMessage ?? "")
			)
			.GroupBy(e => e.name, e => e.message)
			.ToDictionary(errorGroup => errorGroup.Key, errorGroup => errorGroup.ToArray());
	}

	/// <summary>
	/// attribute 검증 밖에서 발견한 오류 (Gridify 필드·문법, Identity 규칙, DB 값 오류 등)
	/// </summary>
	public ValidationException(string propertyName, IEnumerable<string> messages, Exception? innerException = null)
		: base("One or more validation failures have occurred.", innerException)
	{
		Errors = new Dictionary<string, string[]> { [propertyName] = [.. messages] };
	}

	public IDictionary<string, string[]> Errors { get; }
}
