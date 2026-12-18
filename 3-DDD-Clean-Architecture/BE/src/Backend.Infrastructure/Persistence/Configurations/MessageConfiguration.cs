using Backend.Domain.Conversations;
using Backend.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Infrastructure.Persistence.Configurations;

public class MessageConfiguration : IEntityTypeConfiguration<Message>
{
	public void Configure(EntityTypeBuilder<Message> builder)
	{
		// 조회가 항상 대화방 + 순번 범위라서 PK 대신 그 순서로 저장한다 (clustered)
		builder.HasKey(m => m.Id).IsClustered(false);
		builder.HasIndex(m => new { m.ConversationId, m.Sequence }).IsUnique().IsClustered();

		builder.Property(m => m.Id).ValueGeneratedNever(); // Conversation.Post 가 생성
		builder.Ignore(m => m.DomainEvents);

		// 재전송해도 한 번만 저장
		builder
			.HasIndex(m => new
			{
				m.ConversationId,
				m.SenderId,
				m.ClientMessageId,
			})
			.IsUnique();

		builder.HasOne<Conversation>().WithMany().HasForeignKey(m => m.ConversationId).OnDelete(DeleteBehavior.Cascade);

		// 탈퇴해도 메시지는 남기고 보낸 사람만 비운다
		builder.HasOne<User>().WithMany().HasForeignKey(m => m.SenderId).OnDelete(DeleteBehavior.SetNull);
	}
}
