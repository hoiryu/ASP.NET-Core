using Backend.Application.Common.Exceptions;
using Backend.Domain.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Api.Common;

/// <summary>
/// 클라이언트 원인 예외를 4xx ProblemDetails 로 변환 (DB 제약 위반은 Infrastructure 가 Application 예외로 변환해 던진다)
/// 매핑하지 않은 예외는 처리하지 않아 기본 500 응답으로 넘어간다
/// </summary>
public sealed class ProblemDetailsExceptionHandler(IProblemDetailsService _problemDetailsService) : IExceptionHandler
{
	public async ValueTask<bool> TryHandleAsync(
		HttpContext httpContext,
		Exception exception,
		CancellationToken cancellationToken
	)
	{
		// title 을 지정하지 않으면 상태 코드 이름(Bad Request, Conflict 등)으로 자동 설정된다 (RFC 9457)
		ProblemDetails? problemDetails = exception switch
		{
			// validator·Gridify 필드·Identity 규칙·DB 값 오류 → errors: 속성 이름 → 메시지 목록
			// (ProblemDetails) 캐스트: 없으면 아래 new() 분기들도 ValidationProblemDetails 로 추론되어 title 이 검증 오류 문구가 된다
			ValidationException validation => (ProblemDetails)
				new ValidationProblemDetails(validation.Errors) { Status = StatusCodes.Status400BadRequest },

			// Entity 규칙(불변식) 위반
			DomainException => new() { Status = StatusCodes.Status400BadRequest, Detail = exception.Message },

			// 로그인 필요 ([Authorize] 요청을 익명으로 보냄)
			UnauthorizedAccessException => new() { Status = StatusCodes.Status401Unauthorized },

			// 역할·정책 없음
			ForbiddenAccessException => new() { Status = StatusCodes.Status403Forbidden },

			// 대상이 없거나 접근할 수 없음
			NotFoundException => new() { Status = StatusCodes.Status404NotFound, Detail = exception.Message },

			// DB 제약 위반 (유니크 값 중복, 참조 중인 데이터), 이미 있는 계정
			ConflictException => new() { Status = StatusCodes.Status409Conflict, Detail = exception.Message },

			// 요청 바인딩 실패 (빈 body, 잘못된 JSON 등). Development 에서만 예외로 던져지고, 그 외 환경은 예외 없이 400
			BadHttpRequestException badRequest => new() { Status = badRequest.StatusCode, Detail = exception.Message },
			_ => null,
		};

		if (problemDetails is null)
			return false;

		httpContext.Response.StatusCode = problemDetails.Status!.Value;

		return await _problemDetailsService.TryWriteAsync(
			new ProblemDetailsContext
			{
				HttpContext = httpContext,
				Exception = exception,
				ProblemDetails = problemDetails,
			}
		);
	}
}
