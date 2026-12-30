using System.ComponentModel.DataAnnotations;
using AppCore.Application.Behaviours;
using AppCore.Application.Contracts.Persistence;
using AppCore.Application.Contracts.Persistence.Repositories;
using AppCore.Domain.Users;

namespace AppCore.Application.Features.Users.Commands.DeleteUsers;

/// <summary>
/// filter 에 맞는 사용자 일괄 삭제
/// </summary>
[Authorize(Roles = Roles.Admin)]
public record DeleteUsersCommand(
	// 빈 filter 는 전체 행이 대상이 되므로 거부
	[property: Required(ErrorMessage = "Filter is required")] string? Filter
) : IRequest<int>;

public class DeleteUsersCommandHandler(IUserRepository _users, IUnitOfWork _unitOfWork)
	: IRequestHandler<DeleteUsersCommand, int>
{
	public async ValueTask<int> Handle(DeleteUsersCommand request, CancellationToken cancellationToken)
	{
		// 대상을 읽어 삭제 표시 → SaveChanges 한 번
		// 같은 Id 의 로그인 계정과 Identity 부가 테이블 행은 FK cascade 로 DB 가 함께 지운다
		List<User> users = await _users.GetByFilterAsync(request.Filter!, cancellationToken);

		_users.RemoveRange(users);
		await _unitOfWork.SaveChangesAsync(cancellationToken);

		return users.Count;
	}
}
