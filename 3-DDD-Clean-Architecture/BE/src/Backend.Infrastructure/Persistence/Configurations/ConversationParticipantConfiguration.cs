using Backend.Domain.Conversations;
using Backend.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Backend.Infrastructure.Persistence.Configurations;

public class ConversationParticipantConfiguration : IEntityTypeConfiguration<ConversationParticipant>
{
	public void Configure(EntityTypeBuilder<ConversationParticipant> builder)
	{
		builder.ToTable("conversation_participants");

		builder.Property<ConversationId>("ConversationId");
		builder.Property(p => p.Id).HasColumnName("user_id").ValueGeneratedNever();
		builder.HasKey("ConversationId", nameof(ConversationParticipant.Id));

		// 동시에 읽음 처리해도 순번이 뒤로 가지 않게 한다
		builder.Property(p => p.LastReadSequence).IsConcurrencyToken();

		// 탈퇴하면 참여자에서 빠진다 (대화방과 메시지는 상대를 위해 유지)
		builder.HasOne<User>().WithMany().HasForeignKey(p => p.Id).OnDelete(DeleteBehavior.Cascade);
	}
}
