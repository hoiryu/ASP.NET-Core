using Backend.Domain.Common;
using Backend.Domain.Users;

namespace Backend.Domain.Conversations;

/// <summary>
/// 대화방 참여자 (Conversation 내부 Entity, 대화방 안에서 UserId 로 구분). 변경은 Conversation 의 메서드로만 한다
/// </summary>
public sealed class ConversationParticipant : Entity<UserId>
{
	// EF Core 가 DB 에서 읽을 때 사용
	private ConversationParticipant() { }

	internal ConversationParticipant(UserId userId) => Id = userId;

	/// <summary>
	/// 이 참여자가 읽은 마지막 메시지 순번 (0 = 읽은 메시지 없음)
	/// </summary>
	public long LastReadSequence { get; private set; }

	internal bool ReadUpTo(long sequence)
	{
		if (sequence <= LastReadSequence)
			return false;

		LastReadSequence = sequence;
		return true;
	}
}
