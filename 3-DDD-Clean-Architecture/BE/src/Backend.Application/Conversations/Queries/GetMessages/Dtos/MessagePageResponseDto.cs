namespace Backend.Application.Conversations.Queries.GetMessages.Dtos;

/// <param name="Data">순번 오름차순</param>
/// <param name="HasMore">같은 방향(after 는 이후, 그 외는 이전)으로 메시지가 더 있는지</param>
public sealed record MessagePageResponseDto(IReadOnlyList<MessageResponseDto> Data, bool HasMore);
