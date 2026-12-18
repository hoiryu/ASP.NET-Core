using Backend.Domain.Conversations;
using Backend.Domain.Users;

namespace Backend.Application.Common.Repositories;

/// <summary>
/// Message 조회·추가 (Infrastructure 가 구현). 저장은 IUnitOfWork
/// </summary>
public interface IMessageRepository
{
	/// <summary>
	/// 같은 clientMessageId 로 이미 저장된 메시지 (조회 전용). 없으면 null
	/// </summary>
	Task<Message?> FindByClientMessageIdAsync(
		ConversationId conversationId,
		UserId senderId,
		Guid clientMessageId,
		CancellationToken cancellationToken
	);

	/// <summary>
	/// 순번 오름차순 메시지 (조회 전용). after 가 있으면 그 다음부터, 아니면 before 앞(없으면 끝)의 가장 최근 limit 건
	/// </summary>
	Task<List<Message>> GetRangeAsync(
		ConversationId conversationId,
		long? before,
		long? after,
		int limit,
		CancellationToken cancellationToken
	);

	void Add(Message message);
}
