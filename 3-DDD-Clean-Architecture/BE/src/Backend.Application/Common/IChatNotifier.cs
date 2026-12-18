using Backend.Application.Conversations.Commands.MarkConversationRead.Dtos;
using Backend.Application.Conversations.Queries.GetMessages.Dtos;
using Backend.Domain.Users;

namespace Backend.Application.Common;

/// <summary>
/// 접속 중인 사용자에게 실시간 전달 (Api 가 SignalR 로 구현). 반드시 저장이 끝난 뒤 호출한다
/// 전달에 실패해도 예외를 던지지 않는다 (이미 저장됐고, 클라이언트가 재연결할 때 조회로 보충)
/// </summary>
public interface IChatNotifier
{
	Task MessageReceivedAsync(IEnumerable<UserId> recipients, MessageResponseDto message);

	Task ConversationReadAsync(IEnumerable<UserId> recipients, ReadReceiptResponseDto receipt);
}
