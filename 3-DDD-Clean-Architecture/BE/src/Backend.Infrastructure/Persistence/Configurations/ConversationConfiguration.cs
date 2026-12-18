using Backend.Domain.Conversations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Infrastructure.Persistence.Configurations;

public class ConversationConfiguration : IEntityTypeConfiguration<Conversation>
{
	public void Configure(EntityTypeBuilder<Conversation> builder)
	{
		builder.HasKey(c => c.Id);
		builder.Property(c => c.Id).ValueGeneratedNever(); // Conversation.Start 가 생성
		builder.Ignore(c => c.DomainEvents);

		// Guid 두 개 + 구분자. 같은 두 사람의 대화방은 하나
		builder.Property(c => c.DirectKey).HasMaxLength(73).IsUnicode(false);
		builder.HasIndex(c => c.DirectKey).IsUnique();

		// 동시에 전송하면 한쪽만 저장되고 나머지는 충돌 → 재시도 (UnitOfWorkExtensions)
		builder.Property(c => c.LastMessageSequence).IsConcurrencyToken();

		builder.HasMany(c => c.Participants).WithOne().HasForeignKey("ConversationId").OnDelete(DeleteBehavior.Cascade);
	}
}
