namespace PersonManager.Domain.Common;

/// <summary>
/// 계정 역할 이름 ([Authorize(Roles = ...)] 에 사용). Infrastructure/Persistence/Seeds/roles.json 의 Name 과 같아야 한다
/// 일반 사용자는 역할이 없다 ([Authorize] 로 로그인만 확인)
/// </summary>
public static class Roles
{
	/// <summary>
	/// 관리자
	/// </summary>
	public const string Admin = nameof(Admin);
}
