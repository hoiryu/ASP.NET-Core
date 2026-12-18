using Backend.Application.Common;
using Backend.Application.Common.Repositories;
using Backend.Domain.Users;
using Backend.Infrastructure.Gridify;
using Backend.Infrastructure.Identity;
using Backend.Infrastructure.Persistence;
using Backend.Infrastructure.Persistence.Interceptors;
using Backend.Infrastructure.Persistence.Repositories;
using EntityFramework.Exceptions.SqlServer;
using Gridify;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
	extension(IHostApplicationBuilder builder)
	{
		/// <summary>
		/// DbContext(IUnitOfWork)·Repository, 현재 시각(TimeProvider), 목록 조회(Gridify), Identity(MapIdentityApi 용)·Bearer 인증·인가 등록
		/// </summary>
		public void AddInfrastructureServices()
		{
			builder.Services.AddScoped<DispatchDomainEventsInterceptor>();
			builder.Services.AddDbContext<ApplicationDbContext>(
				(provider, options) =>
					options
						// 저장 직전에 도메인 이벤트 발행
						.AddInterceptors(provider.GetRequiredService<DispatchDomainEventsInterceptor>())
						.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
						.UseSnakeCaseNamingConvention()
						// DB 오류를 타입 예외로 변환 (유니크 위반 → UniqueConstraintException 등). SaveChangesAsync 가 다시 Application 예외로 변환 (DbExceptionExtensions)
						.UseExceptionProcessor()
						// 실패 예외는 위로 전파되어 ExceptionHandler 가 처리·기록하므로 EF 자체 에러 로그는 Debug 로 낮춤
						.ConfigureWarnings(w =>
							w.Log(
								(RelationalEventId.CommandError, LogLevel.Debug),
								(CoreEventId.SaveChangesFailed, LogLevel.Debug)
							)
						)
			);

			// 저장(IUnitOfWork)과 Repository 는 요청마다 같은 DbContext 인스턴스 → Identity 저장과 트랜잭션을 공유
			builder.Services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<ApplicationDbContext>());
			builder.Services.AddScoped<IUserRepository, UserRepository>();
			builder.Services.AddScoped<IConversationRepository, ConversationRepository>();
			builder.Services.AddScoped<IMessageRepository, MessageRepository>();

			// 현재 시각 (테스트에서는 FakeTimeProvider 로 교체)
			builder.Services.AddSingleton(TimeProvider.System);

			// 목록 조회 filter·정렬·페이징 (Gridify). EF Core 에서 필터 값을 SQL 파라미터로 전달. 매퍼는 상태가 없어 하나만 공유
			GridifyGlobalConfiguration.EnableEntityFrameworkCompatibilityLayer();
			builder.Services.AddSingleton<IGridifyMapper<User>, UserGridifyMapper>();
			builder.Services.AddSingleton<IListQueryService, GridifyListQueryService>();

			// 인증: MapIdentityApi 의 login 이 Bearer 토큰 발급
			builder
				.Services.AddAuthentication(IdentityConstants.BearerScheme)
				.AddBearerToken(IdentityConstants.BearerScheme);
			builder.Services.AddAuthorizationBuilder();

			builder
				.Services.AddIdentityCore<ApplicationUser>(options =>
				{
					// 영문 소문자 + 숫자 8자 이상 (seed 비밀번호 1q2w3e4r 수준)
					options.Password.RequiredLength = 8;
					options.Password.RequireUppercase = false;
					options.Password.RequireNonAlphanumeric = false;
					options.Lockout.MaxFailedAccessAttempts = 5;
					// 계정명 = email 이라 email 도 유일
					options.User.RequireUniqueEmail = true;
				})
				.AddRoles<ApplicationRole>()
				.AddEntityFrameworkStores<ApplicationDbContext>()
				// MapIdentityApi 가 쓰는 SignInManager·토큰 제공자·이메일 발송기(NoOp)
				// 토큰 제공자(Default·Email·Phone·Authenticator)도 여기서 등록
				.AddApiEndpoints();

			builder.Services.AddTransient<IIdentityService, IdentityService>();
		}
	}
}
