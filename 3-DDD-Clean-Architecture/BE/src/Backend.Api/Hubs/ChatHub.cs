using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Backend.Api.Hubs;

/// <summary>
/// 서버 → 클라이언트 실시간 전달 전용. 전송·읽음 처리는 REST(/api/conversations)로 해서 인증·검증·오류 응답을 공유한다
/// 사용자 구분은 기본 IUserIdProvider (NameIdentifier claim = users.id)
/// </summary>
[Authorize]
public sealed class ChatHub : Hub<IChatClient>
{
	public const string Path = "/hubs/chat";
}
