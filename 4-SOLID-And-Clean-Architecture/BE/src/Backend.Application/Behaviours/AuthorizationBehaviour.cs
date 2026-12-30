using System.Reflection;
using Backend.Application.Contracts.Identity;
using Backend.Application.Exceptions;

namespace Backend.Application.Behaviours;

/// <summary>
/// 요청에 [Authorize] 가 있으면 로그인(401)·역할·정책(403)을 검사
/// </summary>
public class AuthorizationBehaviour<TMessage, TResponse>(IUser _user, IIdentityService _identityService)
	: IPipelineBehavior<TMessage, TResponse>
	where TMessage : IMessage
{
	public async ValueTask<TResponse> Handle(
		TMessage message,
		MessageHandlerDelegate<TMessage, TResponse> next,
		CancellationToken cancellationToken
	)
	{
		var authorizeAttributes = message.GetType().GetCustomAttributes<AuthorizeAttribute>().ToList();

		if (authorizeAttributes.Count == 0)
			return await next(message, cancellationToken);

		if (_user.Id is not string userId)
			throw new UnauthorizedAccessException();

		// 역할: 지정된 역할 중 하나라도 있으면 통과
		var roleGroups = authorizeAttributes
			.Where(a => !string.IsNullOrWhiteSpace(a.Roles))
			.Select(a => a.Roles.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
			.ToList();

		if (roleGroups.Count > 0)
		{
			bool authorized = false;
			foreach (string role in roleGroups.SelectMany(roles => roles))
			{
				if (await _identityService.IsInRoleAsync(userId, role))
				{
					authorized = true;
					break;
				}
			}

			if (!authorized)
				throw new ForbiddenAccessException();
		}

		// 정책: 모두 만족해야 통과
		foreach (string policy in authorizeAttributes.Select(a => a.Policy).Where(p => !string.IsNullOrWhiteSpace(p)))
		{
			if (!await _identityService.AuthorizeAsync(userId, policy))
				throw new ForbiddenAccessException();
		}

		return await next(message, cancellationToken);
	}
}
