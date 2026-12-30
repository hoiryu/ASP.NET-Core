using AppCore.Domain.Users.ValueObjects;

namespace AppCore.Application.Contracts.Identity;

public static class UserExtensions
{
	extension(IUser user)
	{
		/// <summary>
		/// 로그인한 사용자의 UserId. 익명이면 UnauthorizedAccessException (→ 401)
		/// </summary>
		public UserId RequiredId =>
			user.Id is string id ? new UserId(Guid.Parse(id)) : throw new UnauthorizedAccessException();
	}
}
