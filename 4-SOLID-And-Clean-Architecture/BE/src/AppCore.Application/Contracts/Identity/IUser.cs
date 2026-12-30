namespace AppCore.Application.Contracts.Identity;

/// <summary>
/// 현재 요청의 로그인 사용자 (Api 가 인증 정보로 구현)
/// </summary>
public interface IUser
{
	/// <summary>
	/// 로그인한 사용자 Id (= users.id). 익명 요청이면 null
	/// </summary>
	string? Id { get; }

	List<string>? Roles { get; }
}
