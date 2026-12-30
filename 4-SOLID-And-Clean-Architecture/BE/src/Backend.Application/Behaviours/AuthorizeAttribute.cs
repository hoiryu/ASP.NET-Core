namespace Backend.Application.Behaviours;

/// <summary>
/// 요청(Command·Query)에 붙여 AuthorizationBehaviour 가 로그인·역할·정책을 검사하게 한다
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
public class AuthorizeAttribute : Attribute
{
	/// <summary>
	/// 쉼표로 구분한 역할 중 하나라도 있으면 통과
	/// </summary>
	public string Roles { get; set; } = string.Empty;

	public string Policy { get; set; } = string.Empty;
}
