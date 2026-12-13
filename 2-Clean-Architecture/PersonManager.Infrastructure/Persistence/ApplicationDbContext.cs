using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PersonManager.Application.Common;
using PersonManager.Domain.Entities;
using PersonManager.Infrastructure.Persistence.Seeds;
using PersonManager.Infrastructure.Identity;

namespace PersonManager.Infrastructure.Persistence;

/// <summary>
/// Identity 테이블을 포함한 DbContext (Application 은 Repository 와 IUnitOfWork 로만 사용)
/// 상속한 Users 는 Identity 계정(ApplicationUser)이라, Domain User 는 Set&lt;User&gt;() 로 접근한다 (UserRepository)
/// </summary>
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
	: IdentityDbContext<ApplicationUser, ApplicationRole, Guid>(options),
		IUnitOfWork
{
	public DbSet<Country> Countries => Set<Country>();

	/// <summary>
	/// 핸들러·UserManager 의 모든 저장에서 DB 제약 위반을 Application 예외로 변환 (유니크 위반 → ConflictException 등)
	/// SaveChangesAsync(CancellationToken) 도 이 메서드를 거친다
	/// </summary>
	public override Task<int> SaveChangesAsync(
		bool acceptAllChangesOnSuccess,
		CancellationToken cancellationToken = default
	) => base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken).TranslateDbExceptions();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		// Identity 테이블 매핑. 아래 설정이 덮어쓰도록 먼저 호출
		base.OnModelCreating(modelBuilder);

		modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

		// Identity 테이블 이름 (IdentityDbContext 가 AspNet* 로 직접 지정해 snake_case 규칙이 적용되지 않음)
		modelBuilder.Entity<ApplicationUser>().ToTable("asp_net_users");
		modelBuilder.Entity<ApplicationRole>().ToTable("asp_net_roles");
		modelBuilder.Entity<IdentityRoleClaim<Guid>>().ToTable("asp_net_role_claims");
		modelBuilder.Entity<IdentityUserRole<Guid>>().ToTable("asp_net_user_roles");
		modelBuilder.Entity<IdentityUserClaim<Guid>>().ToTable("asp_net_user_claims");
		modelBuilder.Entity<IdentityUserLogin<Guid>>().ToTable("asp_net_user_logins");
		modelBuilder.Entity<IdentityUserToken<Guid>>().ToTable("asp_net_user_tokens");

		string countriesJsonPath = Path.Combine(AppContext.BaseDirectory, "Persistence", "Seeds", "countries.json");
		string countriesJsonData = File.ReadAllText(countriesJsonPath);

		string usersJsonPath = Path.Combine(AppContext.BaseDirectory, "Persistence", "Seeds", "users.json");
		string usersJsonData = File.ReadAllText(usersJsonPath);

		string rolesJsonPath = Path.Combine(AppContext.BaseDirectory, "Persistence", "Seeds", "roles.json");
		string rolesJsonData = File.ReadAllText(rolesJsonPath);

		// Gender 등 enum 을 문자열("Male")로 읽음
		JsonSerializerOptions jsonOptions = new() { Converters = { new JsonStringEnumConverter() } };

		List<CountrySeedRow> countries = JsonSerializer.Deserialize<List<CountrySeedRow>>(
			countriesJsonData,
			jsonOptions
		) ?? [];
		List<UserSeedRow> users = JsonSerializer.Deserialize<List<UserSeedRow>>(usersJsonData, jsonOptions) ?? [];
		// 같은 JSON 의 계정 값 (asp_net_users, users 와 같은 Id)
		List<ApplicationUserSeedRow> accounts = JsonSerializer.Deserialize<List<ApplicationUserSeedRow>>(
			usersJsonData,
			jsonOptions
		) ?? [];
		List<RoleSeedRow> roles = JsonSerializer.Deserialize<List<RoleSeedRow>>(rolesJsonData, jsonOptions) ?? [];
		// 같은 JSON 의 계정 역할 (Role = roles.json 의 Name, 없으면 일반 사용자)
		List<UserRoleSeedRow> userRoles = JsonSerializer.Deserialize<List<UserRoleSeedRow>>(usersJsonData, jsonOptions)
			?? [];
		Dictionary<string, Guid> roleIds = roles.ToDictionary(role => role.Name, role => role.Id, StringComparer.OrdinalIgnoreCase);

		// Seed to countries
		modelBuilder.Entity<Country>().HasData(countries);
		// Seed to users
		modelBuilder.Entity<User>().HasData(users);
		modelBuilder.Entity<ApplicationUser>().HasData(accounts.Select(account => account.ToSeed()));
		// Seed to roles
		modelBuilder.Entity<ApplicationRole>().HasData(roles.Select(role => role.ToSeed()));
		modelBuilder
			.Entity<IdentityUserRole<Guid>>()
			.HasData(
				userRoles
					.Where(userRole => userRole.Role is not null)
					.Select(userRole => new IdentityUserRole<Guid>
					{
						UserId = userRole.Id,
						RoleId = roleIds[userRole.Role!],
					})
			);
	}
}
