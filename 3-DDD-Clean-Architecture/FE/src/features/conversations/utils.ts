import type {
	IConversation,
	IMessage,
	IMessageHistory,
	IOutgoingMessage,
	IReadReceipt,
} from '@/features/conversations/types';
import { isSameDay, toMs } from '@/lib/date';
import { orderBy, uniqBy } from 'es-toolkit';

/** id 로 중복을 없애고 순번으로 정렬한다 (같은 메시지가 REST 응답과 Hub 로 모두 온다) */
export const mergeMessages = (current: IMessage[], incoming: IMessage[]): IMessage[] => {
	const ids = new Set(current.map(m => m.id));
	const added = uniqBy(
		incoming.filter(m => !ids.has(m.id)),
		m => m.id,
	);
	if (added.length === 0) return current;

	return orderBy([...current, ...added], [m => m.sequence], ['asc']);
};

export const lastSequenceOf = (messages: IMessage[]) => messages.at(-1)?.sequence ?? 0;

/** message 앞에 아직 받지 못한 메시지가 있는지 */
export const hasGapBefore = ({ messages }: IMessageHistory, message: IMessage) =>
	message.sequence > lastSequenceOf(messages) + 1;

/** 최근 활동순. 조회 사이에 순서가 바뀌면 같은 대화방이 두 페이지에 나올 수 있어 중복도 없앤다 */
export const sortConversations = (conversations: IConversation[]) =>
	orderBy(
		uniqBy(conversations, c => c.id),
		[c => toMs(c.lastActivityAt)],
		['desc'],
	);

export const withMessage = (
	conversation: IConversation,
	message: IMessage,
	myId: string,
): IConversation => {
	if (message.sequence <= (conversation.lastMessage?.sequence ?? 0)) return conversation;

	const isUnread = message.senderId !== myId && message.sequence > conversation.lastReadSequence;

	return {
		...conversation,
		lastMessage: message,
		lastActivityAt: message.sentAt,
		unreadCount: conversation.unreadCount + (isUnread ? 1 : 0),
	};
};

export const withReceipt = (
	conversation: IConversation,
	{ userId, lastReadSequence }: IReadReceipt,
	myId: string,
): IConversation => {
	if (userId === myId) {
		if (lastReadSequence <= conversation.lastReadSequence) return conversation;

		const isAllRead = lastReadSequence >= (conversation.lastMessage?.sequence ?? 0);
		return {
			...conversation,
			lastReadSequence,
			unreadCount: isAllRead ? 0 : conversation.unreadCount,
		};
	}

	const { peer } = conversation;
	if (peer?.id !== userId || lastReadSequence <= peer.lastReadSequence) return conversation;

	return { ...conversation, peer: { ...peer, lastReadSequence } };
};

export type TMessageRow =
	| { type: 'day'; key: string; date: string }
	| { type: 'message'; key: string; message: IMessage }
	| { type: 'outgoing'; key: string; message: IOutgoingMessage };

/** 화면에 그릴 행: 날짜 구분선 + 저장된 메시지 + 보내는 중인 메시지 */
export const toMessageRows = (
	messages: IMessage[],
	outgoing: IOutgoingMessage[],
): TMessageRow[] => {
	const rows: TMessageRow[] = [];

	messages.forEach((message, i) => {
		const previous = messages[i - 1];
		if (!previous || !isSameDay(previous.sentAt, message.sentAt))
			rows.push({
				type: 'day',
				key: `day:${message.sentAt.slice(0, 10)}:${message.id}`,
				date: message.sentAt,
			});

		// 보내는 중 → 저장됨으로 바뀌어도 같은 행이 되도록 clientMessageId 를 key 로 쓴다
		rows.push({ type: 'message', key: message.clientMessageId, message });
	});

	const savedIds = new Set(messages.map(m => m.clientMessageId));
	for (const message of outgoing) {
		if (savedIds.has(message.clientMessageId)) continue;
		rows.push({ type: 'outgoing', key: message.clientMessageId, message });
	}

	return rows;
};
