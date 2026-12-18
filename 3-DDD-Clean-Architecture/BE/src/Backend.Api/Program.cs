using Backend.Api.Common;
using Backend.Api.Hubs;
using Serilog;
using Serilog.Events;

// 1단계: 호스트 구성 전에 쓰는 임시 로거 (호스트 구성 중 예외 기록용)
// 호스트가 아직 없으므로 appsettings 를 직접 읽어 파일 저장 설정을 2단계와 공유
var bootstrapConfiguration = new ConfigurationBuilder()
	.SetBasePath(Directory.GetCurrentDirectory()) // 호스트의 ContentRoot 와 같은 위치
	.AddJsonFile("appsettings.json", optional: true)
	.AddJsonFile(
		$"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"}.json",
		optional: true
	)
	.Build();

Log.Logger = new LoggerConfiguration()
	.ReadFrom.Configuration(bootstrapConfiguration)
	.WriteTo.Console()
	.CreateBootstrapLogger();

try
{
	var builder = WebApplication.CreateBuilder(args);

	#region Register with IoC Container
	builder.AddApplicationServices(); // FluentValidation
	builder.AddInfrastructureServices(); // DbContext(IApplicationDbContext), TimeProvider, Gridify, Identity·Bearer 인증
	builder.AddApiServices(); // Mediator(핸들러·Behaviours), IUser, 예외 → ProblemDetails, JSON·라우팅
	#endregion

	#region Serilog
	// 2단계: appsettings·DI 를 반영한 최종 로거로 임시 로거를 대체
	builder.Services.AddSerilog(
		(services, lc) =>
			lc
				.ReadFrom.Configuration(builder.Configuration) // appsettings 의 "Serilog" 섹션 (최소 레벨)
				.ReadFrom.Services(services)
				.Enrich.FromLogContext()
				.WriteTo.Console()
	);
	#endregion

	var app = builder.Build();

	app.UseStaticFiles(); // Static Files
	// UseStaticFiles 보다 뒤에서 처리해서 Static File 로그는 제외
	// 요청당 한 줄: 메서드, 경로+쿼리, 상태 코드, 소요 시간
	app.UseSerilogRequestLogging(o =>
	{
		o.IncludeQueryInRequestPath = true; // 모든 요청 완료 로그에 클라이언트 정보 추가
		// Hub 요청은 쿼리에 access token 이 있을 수 있어 경로만 기록
		o.GetMessageTemplateProperties = (http, requestPath, elapsedMs, statusCode) =>
			[
				new LogEventProperty("RequestMethod", new ScalarValue(http.Request.Method)),
				new LogEventProperty(
					"RequestPath",
					new ScalarValue(
						http.Request.Path.StartsWithSegments(ChatHub.Path) ? http.Request.Path.Value : requestPath
					)
				),
				new LogEventProperty("StatusCode", new ScalarValue(statusCode)),
				new LogEventProperty("Elapsed", new ScalarValue(elapsedMs)),
			];
		o.EnrichDiagnosticContext = (diag, http) =>
		{
			diag.Set("ClientIp", http.Connection.RemoteIpAddress?.ToString());
			diag.Set("UserAgent", http.Request.Headers.UserAgent.ToString());
		};
	});
	// 요청 로그보다 안쪽에 둬야 요청 로그에 변환된 상태 코드(400)가 기록된다
	app.UseExceptionHandler();
	app.UseRouting(); // Routing 매칭 지점 표시
	// UseRouting 을 직접 호출하므로 인증·인가도 그 뒤에 명시 (매칭된 Endpoint 의 RequireAuthorization 을 읽음)
	app.UseAuthentication();
	app.UseAuthorization();
	// IEndpointGroup 구현(Endpoints/)을 모두 등록
	app.MapEndpoints(typeof(Program).Assembly);
	// 토큰이 만료되면 연결도 끊는다 (클라이언트는 토큰 갱신 후 재연결)
	app.MapHub<ChatHub>(ChatHub.Path, options => options.CloseOnAuthenticationExpiration = true);

	// API 문서는 개발 환경에서만 노출
	if (app.Environment.IsDevelopment())
	{
		app.MapOpenApi(); // /openapi/v1.json
		app.UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/v1.json", "v1")); // /swagger
	}

	// 프레임워크 시작 로그(Microsoft.Hosting.Lifetime)는 appsettings 에서 숨기고, 주소·환경만 한 줄로 직접 출력
	app.Lifetime.ApplicationStarted.Register(() =>
	{
		if (app.Logger.IsEnabled(LogLevel.Information))
			app.Logger.LogInformation(
				"Now listening on {Addresses} ({EnvName})",
				string.Join(", ", app.Urls),
				app.Environment.EnvironmentName
			);
	});

	app.Run();
	return 0;
}
catch (Exception ex) when (ex is not HostAbortedException) // dotnet ef 가 호스트를 중단할 때 던지는 예외는 제외
{
	Log.Fatal(ex, "Application terminated unexpectedly");
	return 1; // 비정상 종료 코드 (컨테이너·오케스트레이터가 실패로 인식)
}
finally
{
	Log.CloseAndFlush(); // 버퍼에 남은 로그를 모두 쓰고 종료
}
