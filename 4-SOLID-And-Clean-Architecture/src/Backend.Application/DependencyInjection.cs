using System.Reflection;
using Microsoft.Extensions.Hosting;

namespace Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
	extension(IHostApplicationBuilder builder)
	{
		public void AddApplicationServices()
		{
			builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
		}
	}
}
