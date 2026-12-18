import {
	createConversation,
	createMessage,
	ME,
	PEER,
	ROOM,
} from '@/features/conversations/testFactory';
import {
	mergeMessages,
	sortConversations,
	toMessageRows,
	withMessage,
	withReceipt,
} from '@/features/conversations/utils';
import { describe, expect, it } from 'vitest';

const m = createMessage;

describe('mergeMessages', () => {
	it('id 로 중복을 없애고 순번으로 정렬한다', () => {
		const merged = mergeMessages([m(2), m(3)], [m(4), m(1), m(3), m(4)]);
		expect(merged.map(x => x.sequence)).toEqual([1, 2, 3, 4]);
	});

	it('새 메시지가 없으면 같은 배열을 돌려준다 (다시 그리지 않도록)', () => {
		const current = [m(1)];
		expect(mergeMessages(current, [m(1)])).toBe(current);
	});
});

describe('withMessage', () => {
	it('상대 메시지면 안 읽은 수를 올린다', () => {
		const result = withMessage(createConversation(), m(1), ME);
		expect(result).toMatchObject({ unreadCount: 1, lastMessage: { sequence: 1 } });
	});

	it('내 메시지면 안 읽은 수를 올리지 않는다', () => {
		const result = withMessage(createConversation(), m(1, { senderId: ME }), ME);
		expect(result).toMatchObject({ unreadCount: 0, lastMessage: { sequence: 1 } });
	});

	it('이미 반영한 메시지는 다시 세지 않는다', () => {
		const once = withMessage(createConversation(), m(1), ME);
		expect(withMessage(once, m(1), ME)).toBe(once);
	});
});

describe('withReceipt', () => {
	const conversation = createConversation({ lastMessage: m(5), unreadCount: 3 });

	it('내가 끝까지 읽으면 안 읽은 수가 0 이 된다', () => {
		const receipt = { conversationId: ROOM, userId: ME, lastReadSequence: 5 };
		expect(withReceipt(conversation, receipt, ME)).toMatchObject({
			unreadCount: 0,
			lastReadSequence: 5,
		});
	});

	it('상대의 읽음은 상대에만 반영하고 뒤로 가지 않는다', () => {
		const read = withReceipt(
			conversation,
			{ conversationId: ROOM, userId: PEER, lastReadSequence: 4 },
			ME,
		);
		expect(read).toMatchObject({ unreadCount: 3, peer: { lastReadSequence: 4 } });

		const older = { conversationId: ROOM, userId: PEER, lastReadSequence: 2 };
		expect(withReceipt(read, older, ME)).toBe(read);
	});
});

it('sortConversations 는 최근 활동순으로 놓고 페이지에 걸친 중복을 없앤다', () => {
	const a = createConversation({ id: 'a', lastActivityAt: '2026-01-01T00:00:00Z' });
	const b = createConversation({ id: 'b', lastActivityAt: '2026-01-01T00:00:00.5Z' });
	expect(sortConversations([a, b, a]).map(c => c.id)).toEqual(['b', 'a']);
});

it('toMessageRows 는 날짜가 바뀔 때만 구분선을 넣고, 저장된 메시지는 보내는 중에서 뺀다', () => {
	const rows = toMessageRows(
		[m(1), m(2), m(3, { sentAt: '2026-01-05T03:00:00Z' })],
		[
			{ conversationId: ROOM, content: '', clientMessageId: 'c3', status: 'sending' },
			{ conversationId: ROOM, content: '', clientMessageId: 'c4', status: 'failed' },
		],
	);
	expect(rows.map(row => row.type)).toEqual([
		'day',
		'message',
		'message',
		'day',
		'message',
		'outgoing',
	]);
	expect(new Set(rows.map(row => row.key)).size).toBe(rows.length);
});
