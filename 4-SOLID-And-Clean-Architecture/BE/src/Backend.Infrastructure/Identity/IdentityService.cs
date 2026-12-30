using System.Security.Cryptography;
using Backend.Application.Contracts.Identity;
using Backend.Application.Exceptions;
using Backend.Domain.Users.ValueObjects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace Backend.Infrastructure.Identity;

/// <summary>
/// UserManager 로 계정을 다룬다. 같은 Scope 의 ApplicationDbContext 를 쓰므로 핸들러가 추적 중인 변경과 함께 저장된다
/// </summary>
public class IdentityService(
	UserManager<ApplicationUser> _userManager,
	IUserClaimsPrincipalFactory<ApplicationUser> _userClaimsPrincipalFactory,
	IAuthorizationService _authorizationService
) : IIdentityService
{
	public async Task<string?> GetUserNameAsync(string userId)
	{
		ApplicationUser? account = await _userManager.FindByIdAsync(userId);

		return account?.UserName;
	}

	public async Task<bool> IsInRoleAsync(string userId, string role)
	{
		ApplicationUser? account = await _userManager.FindByIdAsync(userId);

		return account is not null && await _userManager.IsInRoleAsync(account, role);
	}

	public async Task<bool> AuthorizeAsync(string userId, string policyName)
	{
		ApplicationUser? account = await _userManager.FindByIdAsync(userId);

		if (account is null)
			return false;

		var principal = await _userClaimsPrincipalFactory.CreateAsync(account);
		var result = await _authorizationService.AuthorizeAsync(principal, policyName);

		return result.Succeeded;
	}

	/// <summary>
	/// UserManager.CreateAsync 가 검증(계정명·email 중복, 비밀번호 규칙)·해시 후 SaveChanges 로 저장한다
	/// 이미 있는 email(=계정명)이면 ConflictException (→ 409)
	/// </summary>
	public async Task<Result> CreateUserAsync(UserId userId, Email email, string password, string? phoneNumber)
	{
		ApplicationUser account = new()
		{
			Id = userId.Value,
			UserId = userId,
			UserName = email.Value,
			Email = email.Value,
			PhoneNumber = phoneNumber,
		};

		IdentityResult result = await _userManager.CreateAsync(account, password);

		IdentityError? duplicate = result.Errors.FirstOrDefault(e =>
			e.Code is nameof(IdentityErrorDescriber.DuplicateUserName) or nameof(IdentityErrorDescriber.DuplicateEmail)
		);
		if (duplicate is not null)
			throw new ConflictException(duplicate.Description);

		return result.ToApplicationResult();
	}

	/// <summary>
	/// UserManager.SetEmailAsync·SetUserNameAsync 와 같은 변경을 저장 없이 한다 (인증 상태 초기화, stamp 갱신으로 기존 토큰 무효화)
	/// </summary>
	public async Task ChangeEmailAsync(UserId userId, Email email)
	{
		ApplicationUser account = await _userManager.FindByIdAsync(userId.ToString())
			?? throw new InvalidOperationException($"User {userId} has no account");

		account.UserName = email.Value;
		account.NormalizedUserName = _userManager.NormalizeName(email.Value);
		account.Email = email.Value;
		account.NormalizedEmail = _userManager.NormalizeEmail(email.Value);
		account.EmailConfirmed = false;
		account.SecurityStamp = Convert.ToHexString(RandomNumberGenerator.GetBytes(20));
		account.ConcurrencyStamp = Guid.NewGuid().ToString();
	}
}
