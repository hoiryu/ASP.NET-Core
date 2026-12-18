using Backend.Domain.Common;
using Backend.Domain.Users;

namespace Backend.Domain.Conversations;

/// <summary>
/// 대화방의 메시지. 순번이 필요하므로 Conversation.Post 로만 만든다
/// </summary>
public sealed class Message : AggregateRoot<MessageId>
{
	// EF Core 가 DB 에서 읽을 때 사용
	private Message() { }

	internal Message(
		ConversationId conversationId,
		UserId senderId,
		MessageContent content,
		long sequence,
		Guid clientMessageId,
		DateTimeOffset sentAt
	)
	{
		Id = MessageId.New();
		ConversationId = conversationId;
		SenderId = senderId;
		Content = content;
		Sequence = sequence;
		ClientMessageId = clientMessageId;
		SentAt = sentAt;
	}

	public ConversationId ConversationId { get; private set; }

	/// <summary>
	/// 보낸 사람. 탈퇴하면 null
	/// </summary>
	public UserId? SenderId { get; private set; }

	public MessageContent Content { get; private set; } = null!;

	/// <summary>
	/// 대화방 안에서 1부터 빈틈없이 늘어나는 순번 (정렬·조회 기준)
	/// </summary>
	public long Sequence { get; private set; }

	public Guid ClientMessageId { get; private set; }

	public DateTimeOffset SentAt { get; private set; }
}
