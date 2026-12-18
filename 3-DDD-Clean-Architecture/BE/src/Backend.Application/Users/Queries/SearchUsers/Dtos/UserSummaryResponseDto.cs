namespace Backend.Application.Users.Queries.SearchUsers.Dtos;

/// <summary>
/// 다른 사용자에게 공개하는 정보 (이메일·주소·생년월일은 넣지 않는다)
/// </summary>
public sealed record UserSummaryResponseDto(Guid Id, string Name);
