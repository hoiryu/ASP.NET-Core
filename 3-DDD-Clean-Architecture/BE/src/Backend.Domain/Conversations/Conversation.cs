using Backend.Domain.Common;
using Backend.Domain.Users;

namespace Backend.Domain.Conversations;

/// <summary>
/// 두 사용자의 1:1 대화방. 메시지는 계속 늘어나므로 별도 Aggregate(Message)로 두고, 여기서는 순번만 관리한다
/// </summary>
public sealed class Conversation : AggregateRoot<ConversationId>
{
	private readonly List<ConversationParticipant> _participants = [];

	// EF Core 가 DB 에서 읽을 때 사용. 코드에서는 Start 로만 만든다
	private Conversation() { }

	/// <summary>
	/// 두 사용자를 나타내는 값 (순서와 무관). 같은 두 사람의 대화방이 하나만 있도록 DB 유니크 인덱스로 보호한다
	/// </summary>
	public string DirectKey { get; private set; } = null!;

	/// <summary>
	/// 마지막 메시지 순번 (0 = 메시지 없음)
	/// </summary>
	public long LastMessageSequence { get; private set; }

	public DateTimeOffset CreatedAt { get; private set; }

	/// <summary>
	/// 마지막 메시지 시각. 메시지가 없으면 CreatedAt 과 같다 (목록 정렬 기준)
	/// </summary>
	public DateTimeOffset LastActivityAt { get; private set; }

	/// <summary>
	/// 탈퇴한 사용자는 빠진다
	/// </summary>
	public IReadOnlyCollection<ConversationParticipant> Participants => _participants.AsReadOnly();

	public static Conversation Start(UserId starter, UserId peer, DateTimeOffset now)
	{
		if (starter == peer)
			throw new DomainException("[Conversations] Can't start a conversation with yourself");

		Conversation conversation = new()
		{
			Id = ConversationId.New(),
			DirectKey = CreateDirectKey(starter, peer),
			CreatedAt = now,
			LastActivityAt = now,
		};
		conversation._participants.Add(new ConversationParticipant(starter));
		conversation._participants.Add(new ConversationParticipant(peer));

		return conversation;
	}

	public static string CreateDirectKey(UserId first, UserId second) =>
		first.Value.CompareTo(second.Value) < 0 ? $"{first}:{second}" : $"{second}:{first}";

	/// <summary>
	/// 다음 순번의 메시지를 만든다 (저장은 호출한 쪽이 Message Repository 에 추가)
	/// </summary>
	/// <param name="clientMessageId">클라이언트가 만든 값. 재전송해도 한 번만 저장하는 데 쓴다</param>
	public Message Post(UserId sender, MessageContent content, Guid clientMessageId, DateTimeOffset now)
	{
		GetParticipant(sender);
		if (_participants.Count < 2)
			throw new DomainException("[Conversations] The other participant has left");

		LastMessageSequence++;
		LastActivityAt = now;

		return new Message(Id, sender, content, LastMessageSequence, clientMessageId, now);
	}

	/// <summary>
	/// sequence 까지 읽음 처리. 이미 더 뒤까지 읽었으면 바꾸지 않고 false
	/// </summary>
	public bool MarkRead(UserId reader, long sequence)
	{
		if (sequence < 0 || sequence > LastMessageSequence)
			throw new DomainException("[Conversations] Sequence is out of range");

		return GetParticipant(reader).ReadUpTo(sequence);
	}

	private ConversationParticipant GetParticipant(UserId userId) =>
		_participants.Find(p => p.Id == userId)
		?? throw new DomainException("[Conversations] User is not a participant");
}
