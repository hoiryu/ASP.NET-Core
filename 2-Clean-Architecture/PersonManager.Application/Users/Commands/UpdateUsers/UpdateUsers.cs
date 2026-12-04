using System.Text.Json.Serialization;
using PersonManager.Application.Common.Interfaces;
using PersonManager.Application.Countries.Dtos;
using PersonManager.Domain.Entities;
using PersonManager.Domain.Enums;

namespace PersonManager.Application.Users.Commands.UpdateUsers;

/// <summary>
/// filter 에 맞는 사용자 일괄 수정. body 는 바꿀 값(null 은 변경 안 함), filter 는 쿼리스트링 (엔드포인트가 채움)
/// </summary>
public record UpdateUsersCommand : IRequest<int>
{
	[JsonIgnore]
	public string? Filter { get; init; }

	public string? Name { get; init; }
	public string? Email { get; init; }
	public DateTime? DateOfBirth { get; init; }
	public Gender? Gender { get; init; }
	public CountryReferenceDto? Country { get; init; }
	public string? Address { get; init; }
	public bool? ReceiveNewsLetters { get; init; }
}

public class UpdateUsersCommandHandler(
	IApplicationDbContext _context,
	IListQueryService _listQuery,
	IIdentityService _identityService
) : IRequestHandler<UpdateUsersCommand, int>
{
	public async ValueTask<int> Handle(UpdateUsersCommand request, CancellationToken cancellationToken)
	{
		// 대상을 읽어 Entity 메서드로 변경 → SaveChanges 한 번 (트랜잭션 하나라서 하나라도 실패하면 전체 롤백)
		List<User> users = await _listQuery.ApplyFilter(_context.Users, request.Filter!).ToListAsync(cancellationToken);

		foreach (User user in users)
		{
			request.ApplyTo(user);

			// 로그인 계정의 email·계정명도 함께 변경 (기존 토큰 무효화)
			if (request.Email is not null)
				await _identityService.ChangeEmailAsync(user.Id, user.Email);
		}

		// email 을 여러 행에 같은 값으로 바꾸거나 이미 있는 값이면 유니크 인덱스 위반 (ConflictException → 409)
		await _context.SaveChangesAsync(cancellationToken);

		return users.Count;
	}
}
