using Mediator;
using PersonManager.Api.Common;
using PersonManager.Application.Common.Dtos;
using PersonManager.Application.Users.Commands.DeleteUsers;
using PersonManager.Application.Users.Commands.RegisterUser;
using PersonManager.Application.Users.Commands.UpdateUsers;
using PersonManager.Application.Users.Queries.GetCurrentUser;
using PersonManager.Application.Users.Queries.GetUsers;
using PersonManager.Application.Users.Queries.GetUsers.Dtos;
using PersonManager.Infrastructure.Identity;

namespace PersonManager.Api.Endpoints;

/// <summary>
/// /api/users: 계정 API(MapIdentityApi: login·refresh·manage 등)와 사용자 가입·조회·일괄 수정·일괄 삭제
/// </summary>
public class Users : IEndpointGroup
{
	public static void Map(RouteGroupBuilder groupBuilder)
	{
		// login(email)·refresh·confirmEmail·forgotPassword·manage/* 등 Identity 기본 API
		groupBuilder.MapIdentityApi<ApplicationUser>();

		// MapIdentityApi 의 register(계정만 생성) 대신 User 와 계정을 함께 만드는 가입 (Order 가 낮아 먼저 매칭)
		groupBuilder.MapPost(RegisterUser, "register").AllowAnonymous().WithOrder(-1);

		groupBuilder.MapGet(GetUsers).RequireAuthorization();
		groupBuilder.MapGet(GetCurrentUser, "me").RequireAuthorization();
		groupBuilder.MapPatch(UpdateUsers).RequireAuthorization();
		groupBuilder.MapDelete(DeleteUsers).RequireAuthorization();
	}

	public static async Task<UserResponseDto> RegisterUser(ISender sender, RegisterUserCommand command) =>
		await sender.Send(command);

	public static async Task<PagedResponseDto<UserResponseDto>> GetUsers(
		ISender sender,
		[AsParameters] ListQueryParameters query
	) => await sender.Send(new GetUsersQuery(query.ToListRequestDto()));

	/// <summary>
	/// 로그인한 사용자 본인 정보 + 역할
	/// </summary>
	public static async Task<UserResponseDto> GetCurrentUser(ISender sender) =>
		await sender.Send(new GetCurrentUserQuery());

	/// <summary>
	/// filter 에 맞는 사용자 일괄 수정 (orderBy·page·pageSize 는 무시)
	/// </summary>
	public static async Task<int> UpdateUsers(ISender sender, string? filter, UpdateUsersCommand command) =>
		await sender.Send(command with { Filter = filter });

	/// <summary>
	/// filter 에 맞는 사용자 일괄 삭제 (orderBy·page·pageSize 는 무시)
	/// </summary>
	public static async Task<int> DeleteUsers(ISender sender, string? filter) =>
		await sender.Send(new DeleteUsersCommand(filter));
}
