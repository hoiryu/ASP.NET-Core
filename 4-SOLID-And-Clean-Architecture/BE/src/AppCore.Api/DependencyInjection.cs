using System.Text.Json.Serialization;
using AppCore.Api.Common;
using AppCore.Application.Behaviours;
using AppCore.Application.Contracts.Identity;
using Microsoft.OpenApi;

namespace Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
	extension(IHostApplicationBuilder builder)
	{
		/// <summary>
		/// Mediator(Behaviours), 현재 사용자(IUser), 예외 → ProblemDetails, JSON·라우팅, OpenAPI 설정
		/// </summary>
		public void AddApiServices()
		{
			builder.Services.AddMediator(options =>
			{
				// Handler 가 Scoped 인 Repository/DbContext 를 주입받으므로 Scoped 로 등록
				options.ServiceLifetime = ServiceLifetime.Scoped;
				// 배열 순서가 실행 순서 (바깥 → 안쪽)
				options.PipelineBehaviors =
				[
					typeof(LoggingBehaviour<,>),
					typeof(UnhandledExceptionBehaviour<,>),
					typeof(AuthorizationBehaviour<,>),
					typeof(ValidationBehaviour<,>),
					typeof(PerformanceBehaviour<,>),
				];
			});

			// 현재 로그인 사용자 (Application 은 IUser 만 앎)
			builder.Services.AddHttpContextAccessor();
			builder.Services.AddScoped<IUser, CurrentUser>();

			// 오류 응답을 ProblemDetails(RFC 9457) 형식으로 통일
			builder.Services.AddProblemDetails();
			builder.Services.AddExceptionHandler<ProblemDetailsExceptionHandler>();

			// Enum 을 문자열로 직렬화
			builder.Services.ConfigureHttpJsonOptions(options =>
				options.SerializerOptions.Converters.Add(new JsonStringEnumConverter())
			);

			// 생성되는 URL 을 소문자로
			builder.Services.AddRouting(options => options.LowercaseUrls = true);

			// OpenAPI 문서 생성 + Bearer 인증 스킴 (Swagger UI 의 Authorize 버튼)
			builder.Services.AddOpenApi(options =>
				options.AddDocumentTransformer(
					(document, _, _) =>
					{
						document.Components ??= new OpenApiComponents();
						document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
						// Identity 토큰은 JWT 가 아니므로 BearerFormat 은 생략
						document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
						{
							Type = SecuritySchemeType.Http,
							Scheme = "bearer",
							Description = "POST /api/users/login 의 accessToken",
						};
						// 모든 요청에 토큰 첨부 (익명 엔드포인트는 무시)
						document.Security =
						[
							new OpenApiSecurityRequirement
							{
								[new OpenApiSecuritySchemeReference("Bearer", document)] = [],
							},
						];
						return Task.CompletedTask;
					}
				)
			);
		}
	}
}
