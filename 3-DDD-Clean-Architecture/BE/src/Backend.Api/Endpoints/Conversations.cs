using Backend.Api.Common;
using Backend.Application.Common.Dtos;
using Backend.Application.Conversations.Commands.MarkConversationRead;
using Backend.Application.Conversations.Commands.MarkConversationRead.Dtos;
using Backend.Application.Conversations.Commands.SendMessage;
using Backend.Application.Conversations.Commands.StartConversation;
using Backend.Application.Conversations.Queries.GetConversations;
using Backend.Application.Conversations.Queries.GetConversations.Dtos;
using Backend.Application.Conversations.Queries.GetMessages;
using Backend.Application.Conversations.Queries.GetMessages.Dtos;
using Mediator;

namespace Backend.Api.Endpoints;

/// <summary>
/// /api/conversations: 1:1 채팅. 실시간 수신은 ChatHub
/// </summary>
public class Conversations : IEndpointGroup
{
	public static void Map(RouteGroupBuilder groupBuilder)
	{
		groupBuilder.RequireAuthorization();

		groupBuilder.MapPost(StartConversation);
		groupBuilder.MapGet(GetConversations);
		groupBuilder.MapGet(GetMessages, "{id:guid}/messages");
		groupBuilder.MapPost(SendMessage, "{id:guid}/messages");
		groupBuilder.MapPut(MarkConversationRead, "{id:guid}/read");
	}

	public static async Task<ConversationResponseDto> StartConversation(
		ISender sender,
		StartConversationCommand command
	) => await sender.Send(command);

	public static async Task<PagedResponseDto<ConversationResponseDto>> GetConversations(
		ISender sender,
		int page = 1,
		int pageSize = 20
	) => await sender.Send(new GetConversationsQuery(page, pageSize));

	/// <summary>
	/// before: 이전 메시지 더 보기, after: 재연결 후 놓친 메시지, 둘 다 없으면 가장 최근 메시지
	/// </summary>
	public static async Task<MessagePageResponseDto> GetMessages(
		ISender sender,
		Guid id,
		long? before,
		long? after,
		int limit = 50
	) => await sender.Send(new GetMessagesQuery(id, before, after, limit));

	public static async Task<MessageResponseDto> SendMessage(ISender sender, Guid id, SendMessageCommand command) =>
		await sender.Send(command with { ConversationId = id });

	public static async Task<ReadReceiptResponseDto> MarkConversationRead(
		ISender sender,
		Guid id,
		MarkConversationReadCommand command
	) => await sender.Send(command with { ConversationId = id });
}
