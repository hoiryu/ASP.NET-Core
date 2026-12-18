using Backend.Application.Common.Repositories;
using Backend.Domain.Conversations;
using Backend.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Backend.Infrastructure.Persistence.Repositories;

internal sealed class MessageRepository(ApplicationDbContext _context) : IMessageRepository
{
	public Task<Message?> FindByClientMessageIdAsync(
		ConversationId conversationId,
		UserId senderId,
		Guid clientMessageId,
		CancellationToken cancellationToken
	) =>
		_context
			.Messages.AsNoTracking()
			.FirstOrDefaultAsync(
				m =>
					m.ConversationId == conversationId
					&& m.SenderId == senderId
					&& m.ClientMessageId == clientMessageId,
				cancellationToken
			);

	public async Task<List<Message>> GetRangeAsync(
		ConversationId conversationId,
		long? before,
		long? after,
		int limit,
		CancellationToken cancellationToken
	)
	{
		IQueryable<Message> messages = _context.Messages.AsNoTracking().Where(m => m.ConversationId == conversationId);

		if (after is not null)
			return await messages
				.Where(m => m.Sequence > after)
				.OrderBy(m => m.Sequence)
				.Take(limit)
				.ToListAsync(cancellationToken);

		if (before is not null)
			messages = messages.Where(m => m.Sequence < before);

		// 가장 최근 limit 건을 읽은 뒤 오름차순으로 뒤집는다
		List<Message> latest = await messages
			.OrderByDescending(m => m.Sequence)
			.Take(limit)
			.ToListAsync(cancellationToken);
		latest.Reverse();

		return latest;
	}

	public void Add(Message message) => _context.Messages.Add(message);
}
