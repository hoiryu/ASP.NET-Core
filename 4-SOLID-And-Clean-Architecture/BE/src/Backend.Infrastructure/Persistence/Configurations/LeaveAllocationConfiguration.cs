using Backend.Domain.LeaveAllocations;
using Backend.Domain.LeaveTypes;
using Backend.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Infrastructure.Persistence.Configurations;

public class LeaveAllocationConfiguration : IEntityTypeConfiguration<LeaveAllocation>
{
	public void Configure(EntityTypeBuilder<LeaveAllocation> builder)
	{
		builder.HasKey(e => e.Id);
		builder.Property(e => e.Id).ValueGeneratedNever(); // LeaveAllocation.Create 가 생성
		builder.Ignore(e => e.DomainEvents);

		// 다른 Aggregate 는 ID 로만 참조하므로 내비게이션 없이 FK 만 설정
		// 휴가 기록이 있는 휴가 유형·사용자는 삭제를 막는다 (→ 409)
		builder.HasOne<LeaveType>().WithMany().HasForeignKey(e => e.LeaveTypeId).OnDelete(DeleteBehavior.Restrict);
		builder.HasOne<User>().WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
	}
}
