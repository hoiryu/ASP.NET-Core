using Backend.Application.Conversations.Commands.MarkConversationRead.Dtos;
using Backend.Application.Conversations.Queries.GetMessages.Dtos;

namespace Backend.Api.Hubs;

/// <summary>
/// 클라이언트가 받는 이벤트 (메서드 이름 = SignalR 이벤트 이름)
/// </summary>
public interface IChatClient
{
	Task MessageReceived(MessageResponseDto message);

	Task ConversationRead(ReadReceiptResponseDto receipt);
}
