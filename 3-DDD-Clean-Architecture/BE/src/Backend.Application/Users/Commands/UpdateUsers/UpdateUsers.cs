using System.Text.Json.Serialization;
using Backend.Application.Common;
using Backend.Application.Common.Repositories;
using Backend.Domain.Users;

namespace Backend.Application.Users.Commands.UpdateUsers;

/// <summary>
/// filter 에 맞는 사용자 일괄 수정. body 는 바꿀 값(null 은 변경 안 함), filter 는 쿼리스트링 (엔드포인트가 채움)
/// </summary>
[Authorize(Roles = Roles.Admin)]
public record UpdateUsersCommand : IRequest<int>
{
	[JsonIgnore]
	public string? Filter { get; init; }

	public string? Name { get; init; }
	public string? Email { get; init; }
	public DateTime? DateOfBirth { get; init; }
	public Gender? Gender { get; init; }
	public string? Address { get; init; }
	public bool? ReceiveNewsLetters { get; init; }
}

public class UpdateUsersCommandHandler(IUserRepository _users, IUnitOfWork _unitOfWork)
	: IRequestHandler<UpdateUsersCommand, int>
{
	public async ValueTask<int> Handle(UpdateUsersCommand request, CancellationToken cancellationToken)
	{
		// 대상을 읽어 Entity 메서드로 변경 → SaveChanges 한 번 (트랜잭션 하나라서 하나라도 실패하면 전체 롤백)
		List<User> users = await _users.GetByFilterAsync(request.Filter!, cancellationToken);

		// email 이 바뀌면 UserEmailChangedEvent 핸들러가 로그인 계정도 같은 트랜잭션에서 맞춘다
		foreach (User user in users)
			request.ApplyTo(user);

		// email 을 여러 행에 같은 값으로 바꾸거나 이미 있는 값이면 유니크 인덱스 위반 (ConflictException → 409)
		await _unitOfWork.SaveChangesAsync(cancellationToken);

		return users.Count;
	}
}
