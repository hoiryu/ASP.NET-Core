using System.ComponentModel.DataAnnotations;
using Backend.Application.Behaviours;
using Backend.Application.Contracts.Persistence.Repositories;
using Backend.Application.Contracts.Persistence.Repositories.Dtos;
using Backend.Application.Features.Common.Dtos;
using Backend.Application.Features.Users.Dtos;
using Backend.Domain.Users;

namespace Backend.Application.Features.Users.Queries.GetUsers;

/// <summary>
/// 사용자 목록. 이메일·주소 등 개인정보가 들어 있어 관리자 전용
/// </summary>
[Authorize(Roles = Roles.Admin)]
public record GetUsersQuery(
	string? Filter,
	string? OrderBy,
	[property: Range(1, int.MaxValue)] int Page = PagedRequestDto.DefaultPage,
	[property: Range(1, PagedRequestDto.MaxPageSize)] int PageSize = PagedRequestDto.DefaultPageSize
) : IRequest<PagedResponseDto<UserResponseDto>>;

public class GetUsersQueryHandler(IUserRepository _users)
	: IRequestHandler<GetUsersQuery, PagedResponseDto<UserResponseDto>>
{
	public async ValueTask<PagedResponseDto<UserResponseDto>> Handle(
		GetUsersQuery request,
		CancellationToken cancellationToken
	)
	{
		// COUNT 쿼리 + (사용자 + 역할 JOIN + WHERE + ORDER BY + OFFSET/FETCH) 쿼리
		PagedResponseDto<UserWithRolesProjectionDto> users = await _users.GetPagedAsync(
			new PagedRequestDto(request.Filter, request.OrderBy, request.Page, request.PageSize),
			cancellationToken
		);

		return new PagedResponseDto<UserResponseDto>(
			users.Count,
			users.Data.Select(item => item.User.ToDto(item.Roles))
		);
	}
}
