using Backend.Application.Common.Dtos;
using Backend.Application.Common.Repositories;
using Backend.Application.Common.Repositories.Dtos;
using Backend.Domain.Conversations;
using Backend.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Backend.Infrastructure.Persistence.Repositories;

internal sealed class ConversationRepository(ApplicationDbContext _context) : IConversationRepository
{
	public Task<Conversation?> GetForParticipantAsync(
		ConversationId id,
		UserId userId,
		CancellationToken cancellationToken
	) =>
		_context
			.Conversations.Include(c => c.Participants)
			.FirstOrDefaultAsync(c => c.Id == id && c.Participants.Any(p => p.Id == userId), cancellationToken);

	public Task<ConversationId?> FindDirectIdAsync(UserId first, UserId second, CancellationToken cancellationToken)
	{
		string directKey = Conversation.CreateDirectKey(first, second);

		return _context
			.Conversations.Where(c => c.DirectKey == directKey)
			.Select(c => (ConversationId?)c.Id)
			.FirstOrDefaultAsync(cancellationToken);
	}

	public Task<bool> IsParticipantAsync(ConversationId id, UserId userId, CancellationToken cancellationToken) =>
		_context.Conversations.AnyAsync(c => c.Id == id && c.Participants.Any(p => p.Id == userId), cancellationToken);

	public async Task<PagedResponseDto<ConversationProjectionDto>> GetPagedAsync(
		UserId userId,
		int page,
		int pageSize,
		CancellationToken cancellationToken
	)
	{
		IQueryable<Conversation> mine = _context
			.Conversations.AsNoTracking()
			.Where(c => c.Participants.Any(p => p.Id == userId));

		int count = await mine.CountAsync(cancellationToken);

		IQueryable<Conversation> current = mine.OrderByDescending(c => c.LastActivityAt)
			.ThenBy(c => c.Id)
			.Skip((page - 1) * pageSize)
			.Take(pageSize);

		return new PagedResponseDto<ConversationProjectionDto>(
			count,
			await Project(current, userId).ToListAsync(cancellationToken)
		);
	}

	public Task<ConversationProjectionDto?> GetProjectionAsync(
		ConversationId id,
		UserId userId,
		CancellationToken cancellationToken
	)
	{
		IQueryable<Conversation> target = _context
			.Conversations.AsNoTracking()
			.Where(c => c.Id == id && c.Participants.Any(p => p.Id == userId));

		return Project(target, userId).FirstOrDefaultAsync(cancellationToken);
	}

	public void Add(Conversation conversation) => _context.Conversations.Add(conversation);

	// 상대방·마지막 메시지·안 읽은 수(상대가 보낸 것만)를 한 쿼리로 조회
	private IQueryable<ConversationProjectionDto> Project(IQueryable<Conversation> conversations, UserId userId) =>
		conversations.Select(c => new ConversationProjectionDto(
			c.Id,
			c.CreatedAt,
			c.LastActivityAt,
			c.Participants.Where(p => p.Id == userId).Select(p => p.LastReadSequence).FirstOrDefault(),
			_context.Messages.Count(m =>
				m.ConversationId == c.Id
				&& m.SenderId != userId
				&& m.Sequence
					> c.Participants.Where(p => p.Id == userId).Select(p => p.LastReadSequence).FirstOrDefault()
			),
			(
				from participant in c.Participants
				join user in _context.Set<User>() on participant.Id equals user.Id
				where participant.Id != userId
				select new ConversationPeerProjectionDto(user.Id, user.Name, participant.LastReadSequence)
			).FirstOrDefault(),
			_context.Messages.FirstOrDefault(m => m.ConversationId == c.Id && m.Sequence == c.LastMessageSequence)
		));
}
