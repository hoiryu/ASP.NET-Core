using Backend.Application.Common.Dtos;
using Backend.Application.Common.Repositories.Dtos;
using Backend.Domain.Conversations;
using Backend.Domain.Users;

namespace Backend.Application.Common.Repositories;

/// <summary>
/// Conversation 조회·추가 (Infrastructure 가 구현). 저장은 IUnitOfWork
/// </summary>
public interface IConversationRepository
{
	/// <summary>
	/// userId 가 참여 중인 대화방 (변경 추적). 없거나 참여자가 아니면 null
	/// </summary>
	Task<Conversation?> GetForParticipantAsync(ConversationId id, UserId userId, CancellationToken cancellationToken);

	/// <summary>
	/// 두 사용자의 대화방 ID. 없으면 null
	/// </summary>
	Task<ConversationId?> FindDirectIdAsync(UserId first, UserId second, CancellationToken cancellationToken);

	Task<bool> IsParticipantAsync(ConversationId id, UserId userId, CancellationToken cancellationToken);

	/// <summary>
	/// userId 의 대화방 목록, 최근 활동순 (조회 전용)
	/// </summary>
	Task<PagedResponseDto<ConversationProjectionDto>> GetPagedAsync(
		UserId userId,
		int page,
		int pageSize,
		CancellationToken cancellationToken
	);

	/// <summary>
	/// userId 가 본 대화방 하나 (조회 전용). 없거나 참여자가 아니면 null
	/// </summary>
	Task<ConversationProjectionDto?> GetProjectionAsync(
		ConversationId id,
		UserId userId,
		CancellationToken cancellationToken
	);

	void Add(Conversation conversation);
}
