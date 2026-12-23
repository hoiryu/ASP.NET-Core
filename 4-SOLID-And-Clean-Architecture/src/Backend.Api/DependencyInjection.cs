namespace Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
	extension(IHostApplicationBuilder builder)
	{
		public void AddApiServices()
		{
			builder.Services.AddOpenApi();

			// Handler 가 Scoped 인 Repository/DbContext 를 주입받으므로 Scoped 로 등록
			builder.Services.AddMediator(options =>
			{
				options.ServiceLifetime = ServiceLifetime.Scoped;
			});
		}
	}
}
