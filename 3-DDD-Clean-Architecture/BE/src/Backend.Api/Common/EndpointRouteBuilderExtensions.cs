using System.Diagnostics.CodeAnalysis;

namespace Backend.Api.Common;

/// <summary>
/// 핸들러 메서드 이름을 엔드포인트 이름(OpenAPI operationId)으로 쓰는 Map* (익명 람다는 이름이 없어 거부)
/// </summary>
public static class EndpointRouteBuilderExtensions
{
	extension(IEndpointRouteBuilder builder)
	{
		public RouteHandlerBuilder MapGet(Delegate handler, [StringSyntax("Route")] string pattern = "") =>
			builder.MapGet(pattern, EnsureNamed(handler)).WithName(handler.Method.Name);

		public RouteHandlerBuilder MapPost(Delegate handler, [StringSyntax("Route")] string pattern = "") =>
			builder.MapPost(pattern, EnsureNamed(handler)).WithName(handler.Method.Name);

		public RouteHandlerBuilder MapPut(Delegate handler, [StringSyntax("Route")] string pattern = "") =>
			builder.MapPut(pattern, EnsureNamed(handler)).WithName(handler.Method.Name);

		public RouteHandlerBuilder MapPatch(Delegate handler, [StringSyntax("Route")] string pattern = "") =>
			builder.MapPatch(pattern, EnsureNamed(handler)).WithName(handler.Method.Name);

		public RouteHandlerBuilder MapDelete(Delegate handler, [StringSyntax("Route")] string pattern = "") =>
			builder.MapDelete(pattern, EnsureNamed(handler)).WithName(handler.Method.Name);
	}

	private static Delegate EnsureNamed(Delegate handler) =>
		handler.Method.Name.Contains('<')
			? throw new ArgumentException("The endpoint handler must be a named method.", nameof(handler))
			: handler;
}
