using Backend.Domain.Users;

namespace Backend.Application.Common.Repositories.Dtos;

/// <summary>
/// 대화 상대 (ConversationProjectionDto 의 일부)
/// </summary>
public sealed record ConversationPeerProjectionDto(UserId Id, string Name, long LastReadSequence);
