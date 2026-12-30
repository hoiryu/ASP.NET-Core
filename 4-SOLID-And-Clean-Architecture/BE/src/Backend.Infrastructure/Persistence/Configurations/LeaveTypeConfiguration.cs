using Backend.Domain.LeaveTypes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Infrastructure.Persistence.Configurations;

public class LeaveTypeConfiguration : IEntityTypeConfiguration<LeaveType>
{
	public void Configure(EntityTypeBuilder<LeaveType> builder)
	{
		builder.HasKey(t => t.Id);
		builder.Property(t => t.Id).ValueGeneratedNever(); // LeaveType.Create 가 생성
		builder.Ignore(t => t.DomainEvents);

		builder.Property(t => t.Name).HasMaxLength(LeaveType.NameMaxLength);

		builder.HasIndex(t => t.Name).IsUnique();
	}
}
