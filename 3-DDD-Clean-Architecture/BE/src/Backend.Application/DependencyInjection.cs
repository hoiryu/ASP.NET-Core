using System.Reflection;
using Microsoft.Extensions.Hosting;

namespace Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
	extension(IHostApplicationBuilder builder)
	{
		/// <summary>
		/// FluentValidation validator 등록
		/// Mediator(핸들러·Behaviours)는 소스 생성기가 있는 Api 의 AddApiServices 에서 등록한다 (AddMediator 가 그 프로젝트에 생성됨)
		/// </summary>
		public void AddApplicationServices()
		{
			builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
		}
	}
}
