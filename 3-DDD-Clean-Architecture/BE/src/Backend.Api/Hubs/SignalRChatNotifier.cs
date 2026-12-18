using Backend.Application.Common;
using Backend.Application.Conversations.Commands.MarkConversationRead.Dtos;
using Backend.Application.Conversations.Queries.GetMessages.Dtos;
using Backend.Domain.Users;
using Microsoft.AspNetCore.SignalR;

namespace Backend.Api.Hubs;

/// <summary>
/// IChatNotifier 의 SignalR 구현. 이미 저장된 뒤라 실패해도 요청은 성공으로 두고 경고만 남긴다
/// </summary>
public sealed class SignalRChatNotifier(IHubContext<ChatHub, IChatClient> _hub, ILogger<SignalRChatNotifier> _logger)
	: IChatNotifier
{
	public Task MessageReceivedAsync(IEnumerable<UserId> recipients, MessageResponseDto message) =>
		SendAsync(recipients, client => client.MessageReceived(message));

	public Task ConversationReadAsync(IEnumerable<UserId> recipients, ReadReceiptResponseDto receipt) =>
		SendAsync(recipients, client => client.ConversationRead(receipt));

	private async Task SendAsync(IEnumerable<UserId> recipients, Func<IChatClient, Task> send)
	{
		try
		{
			await send(_hub.Clients.Users(recipients.Select(id => id.ToString())));
		}
		catch (Exception ex)
		{
			_logger.LogWarning(ex, "Failed to deliver a realtime chat event");
		}
	}
}
