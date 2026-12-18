namespace Backend.Application.Conversations.Commands.MarkConversationRead.Dtos;

/// <summary>
/// UserId 가 LastReadSequence 까지 읽음
/// </summary>
public sealed record ReadReceiptResponseDto(Guid ConversationId, Guid UserId, long LastReadSequence);
