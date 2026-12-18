import type { IConversation, IMessage } from '@/features/conversations/types';

export const ME = 'me';
export const PEER = 'peer';
export const ROOM = 'room';

export const createMessage = (sequence: number, overrides: Partial<IMessage> = {}): IMessage => ({
	id: `m${sequence}`,
	conversationId: ROOM,
	senderId: PEER,
	content: `메시지 ${sequence}`,
	sequence,
	clientMessageId: `c${sequence}`,
	sentAt: new Date(Date.UTC(2026, 0, 1, 0, sequence)).toISOString(),
	...overrides,
});

export const createConversation = (overrides: Partial<IConversation> = {}): IConversation => ({
	id: ROOM,
	peer: { id: PEER, name: '상대', lastReadSequence: 0 },
	lastMessage: null,
	lastReadSequence: 0,
	unreadCount: 0,
	createdAt: '2026-01-01T00:00:00Z',
	lastActivityAt: '2026-01-01T00:00:00Z',
	...overrides,
});
