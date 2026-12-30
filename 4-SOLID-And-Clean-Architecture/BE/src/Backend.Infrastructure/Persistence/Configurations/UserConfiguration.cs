using Backend.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
	public void Configure(EntityTypeBuilder<User> builder)
	{
		// IdentityDbContext.Users(계정) 와 이름이 겹쳐 DbSet 속성이 없으므로 테이블 이름을 지정 (계정은 asp_net_users, ApplicationUserConfiguration)
		builder.ToTable("users");

		builder.HasKey(u => u.Id);
		builder.Property(u => u.Id).ValueGeneratedNever(); // User.Create 가 생성
		builder.Ignore(u => u.DomainEvents);

		builder.Property(u => u.Name).HasMaxLength(User.NameMaxLength);
		builder.Property(u => u.Gender).HasConversion<string>().HasMaxLength(10); // enum 을 이름 문자열(Male 등)로 저장
		builder.Property(u => u.Address).HasMaxLength(User.AddressMaxLength);

		builder.HasIndex(u => u.Email).IsUnique();
	}
}
