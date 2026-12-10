using System.Security.Claims;
using PersonManager.Application.Common;

namespace PersonManager.Api.Common;

/// <summary>
/// Bearer 토큰의 claim 으로 현재 사용자를 알려준다 (Id = NameIdentifier = users.id)
/// </summary>
public sealed class CurrentUser(IHttpContextAccessor _httpContextAccessor) : IUser
{
	public string? Id => _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);

	public List<string>? Roles =>
		_httpContextAccessor.HttpContext?.User.FindAll(ClaimTypes.Role).Select(claim => claim.Value).ToList();
}
