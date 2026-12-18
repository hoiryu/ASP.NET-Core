using System.Text.Json.Serialization;
using Backend.Api.Common;
using Backend.Api.Hubs;
using Backend.Application.Common;
using Backend.Application.Common.Behaviours;
using Backend.Application.Users.Commands.RegisterUser;
using Backend.Domain.Common;
using Mediator;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Identity;
using Microsoft.OpenApi;

namespace Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
	extension(IHostApplicationBuilder builder)
	{
		/// <summary>
		/// Mediator(핸들러·Behaviours), 현재 사용자(IUser), 예외 → ProblemDetails, JSON·라우팅 설정
		/// </summary>
		public void AddApiServices()
		{
			// Mediator 소스 생성기가 Application·Domain 어셈블리의 요청·이벤트·핸들러를 찾아 등록 코드를 컴파일 시점에 만든다
			builder.Services.AddMediator(
				(MediatorOptions options) =>
				{
					// 핸들러가 요청 Scope 의 DbContext 를 쓰므로 Scoped
					options.ServiceLifetime = ServiceLifetime.Scoped;
					options.Assemblies = [typeof(RegisterUserCommand), typeof(DomainEvent)];
					// 배열 순서가 실행 순서 (바깥 → 안쪽)
					options.PipelineBehaviors =
					[
						typeof(LoggingBehaviour<,>),
						typeof(UnhandledExceptionBehaviour<,>),
						typeof(AuthorizationBehaviour<,>),
						typeof(ValidationBehaviour<,>),
						typeof(PerformanceBehaviour<,>),
					];
				}
			);

			// 현재 로그인 사용자 (Application 은 IUser 만 앎)
			builder.Services.AddHttpContextAccessor();
			builder.Services.AddScoped<IUser, CurrentUser>();

			// 실시간 채팅
			builder.Services.AddSignalR();
			builder.Services.AddSingleton<IChatNotifier, SignalRChatNotifier>();

			// 브라우저 WebSocket 은 Authorization 헤더를 못 보내 SignalR 클라이언트가 토큰을 쿼리스트링으로 보낸다. Hub 경로에서만 허용
			builder.Services.Configure<BearerTokenOptions>(IdentityConstants.BearerScheme, options =>
				options.Events.OnMessageReceived = context =>
				{
					if (
						context.Request.Path.StartsWithSegments(ChatHub.Path)
						&& context.Request.Query["access_token"] is [{ Length: > 0 } token]
					)
						context.Token = token;

					return Task.CompletedTask;
				}
			);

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
