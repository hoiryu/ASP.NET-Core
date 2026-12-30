using AppCore.Domain.Users;
using AppCore.Domain.Users.ValueObjects;
using AppCore.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppCore.Infrastructure.Persistence.Configurations;

/// <summary>
/// Identity 계정 테이블(asp_net_users). Domain User(users) 와 1:1
/// IdentityDbContext 의 기본 설정(길이 256 등) 뒤에 적용되어 덮어쓴다
/// </summary>
public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
	public void Configure(EntityTypeBuilder<ApplicationUser> builder)
	{
		// users.id 를 가리키는 유니크 FK (Domain User 에는 내비게이션을 두지 않음)
		// users 행을 지우면 DB 가 계정과 Identity 부가 테이블 행을 함께 지운다
		builder
			.HasOne<User>()
			.WithOne()
			.HasForeignKey<ApplicationUser>(a => a.UserId)
			.OnDelete(DeleteBehavior.Cascade);

		// 계정명 = email (MapIdentityApi 의 email 로그인). users.email 과 같은 값 (가입·변경 시 IdentityService 가 맞춘다)
		builder.Property(a => a.UserName).HasMaxLength(Email.MaxLength);
		builder.Property(a => a.NormalizedUserName).HasMaxLength(Email.MaxLength);

		builder.Property(a => a.Email).HasMaxLength(Email.MaxLength).IsRequired();
		builder.Property(a => a.NormalizedEmail).HasMaxLength(Email.MaxLength);
	}
}
