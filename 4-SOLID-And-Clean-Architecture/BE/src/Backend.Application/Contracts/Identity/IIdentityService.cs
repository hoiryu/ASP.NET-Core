using Backend.Domain.Users.ValueObjects;

namespace Backend.Application.Contracts.Identity;

/// <summary>
/// ASP.NET Core Identity 계정 작업 (Infrastructure 가 구현). 로그인·토큰 갱신은 MapIdentityApi 가 맡는다
/// </summary>
public interface IIdentityService
{
	Task<string?> GetUserNameAsync(string userId);

	Task<bool> IsInRoleAsync(string userId, string role);

	Task<bool> AuthorizeAsync(string userId, string policyName);

	/// <summary>
	/// 같은 Id 의 로그인 계정 생성 (계정명 = email). 같은 Scope 의 DbContext 로 저장하므로 추적 중인 User 도 함께 저장된다
	/// 이미 있는 email 이면 ConflictException, 비밀번호 등 규칙 위반이면 실패 Result
	/// </summary>
	Task<Result> CreateUserAsync(UserId userId, Email email, string password, string? phoneNumber);

	/// <summary>
	/// 계정의 email·계정명을 user 의 새 email 로 맞춘다 (추적만, 저장은 이 작업을 일으킨 SaveChangesAsync 가)
	/// security stamp 를 바꿔 기존 토큰을 무효화한다
	/// </summary>
	Task ChangeEmailAsync(UserId userId, Email email);
}
