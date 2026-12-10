using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PersonManager.Domain.Entities;

namespace PersonManager.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
	public void Configure(EntityTypeBuilder<User> builder)
	{
		// IdentityDbContext.Users(계정) 와 이름이 겹쳐 DbSet 속성이 없으므로 테이블 이름을 지정 (계정은 asp_net_users, ApplicationUserConfiguration)
		builder.ToTable("users");

		builder.HasKey(u => u.Id);

		builder.Property(u => u.Name).HasMaxLength(User.NameMaxLength);
		builder.Property(u => u.Email).HasMaxLength(User.EmailMaxLength);
		builder.Property(u => u.Gender).HasConversion<string>().HasMaxLength(10); // enum 을 이름 문자열(Male 등)로 저장
		builder.Property(u => u.Address).HasMaxLength(User.AddressMaxLength);

		builder.HasIndex(u => u.Email).IsUnique();

		// Country 삭제 시 참조하는 User 의 CountryId 를 DB 가 null 로 변경
		builder.HasOne(u => u.Country).WithMany().HasForeignKey(u => u.CountryId).OnDelete(DeleteBehavior.SetNull);
	}
}
