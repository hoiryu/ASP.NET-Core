using System.Reflection;

namespace Backend.Api.Common;

public static class WebApplicationExtensions
{
	extension(WebApplication app)
	{
		/// <summary>
		/// 어셈블리의 IEndpointGroup 구현을 모두 찾아 그룹으로 등록 (경로 /api/{클래스 이름 소문자}, OpenAPI 태그는 클래스 이름)
		/// </summary>
		public WebApplication MapEndpoints(Assembly assembly)
		{
			MethodInfo mapGroup = typeof(WebApplicationExtensions).GetMethod(
				nameof(MapGroup),
				BindingFlags.NonPublic | BindingFlags.Static
			)!;

			IEnumerable<Type> groupTypes = assembly
				.GetExportedTypes()
				.Where(t => t.IsClass && !t.IsAbstract && t.IsAssignableTo(typeof(IEndpointGroup)));

			foreach (Type type in groupTypes)
				mapGroup.MakeGenericMethod(type).Invoke(null, [app]);

			return app;
		}
	}

	private static void MapGroup<TGroup>(WebApplication app)
		where TGroup : IEndpointGroup
	{
		string name = typeof(TGroup).Name;
		// 템플릿은 /api/{클래스 이름} 이지만 기존 API 경로(소문자)를 유지
		string prefix = TGroup.RoutePrefix ?? $"/api/{name.ToLowerInvariant()}";

		TGroup.Map(app.MapGroup(prefix).WithTags(name));
	}
}
