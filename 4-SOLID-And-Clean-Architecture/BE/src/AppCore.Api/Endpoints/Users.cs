using AppCore.Api.Common;
using AppCore.Application.Features.Common.Dtos;
using AppCore.Application.Features.Users.Commands.DeleteUsers;
using AppCore.Application.Features.Users.Commands.RegisterUser;
using AppCore.Application.Features.Users.Commands.UpdateCurrentUser;
using AppCore.Application.Features.Users.Commands.UpdateUsers;
using AppCore.Application.Features.Users.Dtos;
using AppCore.Application.Features.Users.Queries.GetCurrentUser;
using AppCore.Application.Features.Users.Queries.GetUsers;
using AppCore.Infrastructure.Identity;
using Mediator;

namespace AppCore.Api.Endpoints;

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
		groupBuilder.MapPatch(UpdateCurrentUser, "me").RequireAuthorization();
		groupBuilder.MapPatch(UpdateUsers).RequireAuthorization();
		groupBuilder.MapDelete(DeleteUsers).RequireAuthorization();
	}

	public static async Task<UserResponseDto> RegisterUser(ISender sender, RegisterUserCommand command) =>
		await sender.Send(command);

	/// <summary>
	/// 사용자 목록, 관리자 전용
	/// </summary>
	public static async Task<PagedResponseDto<UserResponseDto>> GetUsers(
		ISender sender,
		[AsParameters] PagedQueryParameters query
	) =>
		await sender.Send(
			new GetUsersQuery(
				query.Filter,
				query.OrderBy,
				query.Page ?? PagedRequestDto.DefaultPage,
				query.PageSize ?? PagedRequestDto.DefaultPageSize
			)
		);

	/// <summary>
	/// 로그인한 사용자 본인 정보 + 역할
	/// </summary>
	public static async Task<UserResponseDto> GetCurrentUser(ISender sender) =>
		await sender.Send(new GetCurrentUserQuery());

	/// <summary>
	/// 본인 정보 수정 (email 제외)
	/// </summary>
	public static async Task<UserResponseDto> UpdateCurrentUser(ISender sender, UpdateCurrentUserCommand command) =>
		await sender.Send(command);

	/// <summary>
	/// filter 에 맞는 사용자 일괄 수정, 관리자 전용 (orderBy·page·pageSize 는 무시)
	/// </summary>
	public static async Task<int> UpdateUsers(ISender sender, string? filter, UpdateUsersCommand command) =>
		await sender.Send(command with { Filter = filter });

	/// <summary>
	/// filter 에 맞는 사용자 일괄 삭제, 관리자 전용 (orderBy·page·pageSize 는 무시)
	/// </summary>
	public static async Task<int> DeleteUsers(ISender sender, string? filter) =>
		await sender.Send(new DeleteUsersCommand(filter));
}
