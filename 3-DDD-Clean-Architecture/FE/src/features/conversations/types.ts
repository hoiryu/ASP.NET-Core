export interface IMessage {
	id: string;
	conversationId: string;
	/** 탈퇴한 사용자면 null */
	senderId: string | null;
	content: string;
	/** 대화방 안에서 1부터 빈 번호 없이 커진다 */
	sequence: number;
	clientMessageId: string;
	sentAt: string;
}

export interface IMessagePage {
	/** sequence 오름차순 */
	data: IMessage[];
	hasMore: boolean;
}

export interface IMessageRangeRequest {
	before?: number;
	after?: number;
	limit?: number;
}

export interface ISendMessageRequest {
	content: string;
	clientMessageId: string;
}

export interface IConversationPeer {
	id: string;
	name: string;
	lastReadSequence: number;
}

export interface IConversation {
	id: string;
	/** 탈퇴한 사용자면 null */
	peer: IConversationPeer | null;
	lastMessage: IMessage | null;
	lastReadSequence: number;
	unreadCount: number;
	createdAt: string;
	lastActivityAt: string;
}

export interface IReadReceipt {
	conversationId: string;
	userId: string;
	lastReadSequence: number;
}

/** Query 캐시에 두는 대화방 하나의 메시지 */
export interface IMessageHistory {
	/** sequence 오름차순, 중복 없음 */
	messages: IMessage[];
	/** 더 오래된 메시지가 있는지 */
	hasOlder: boolean;
}

/** 보내는 중이거나 실패한 메시지 */
export interface IOutgoingMessage extends ISendMessageRequest {
	conversationId: string;
	status: 'sending' | 'failed';
}

// SignalR 은 이벤트 이름 → 인자의 인덱스 시그니처를 요구하므로 interface 가 아닌 type 을 쓴다
export type TChatHubEvents = {
	MessageReceived: IMessage;
	ConversationRead: IReadReceipt;
};
