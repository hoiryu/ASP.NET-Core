import {
	applyMessage,
	fetchOlderMessages,
	syncAfterConnect,
} from '@/features/conversations/api/conversationCache';
import {
	conversationListOptions,
	messagesOptions,
} from '@/features/conversations/api/conversationQueries';
import useOutboxStore from '@/features/conversations/stores/outboxStore';
import {
	createConversation,
	createMessage as m,
	ME,
	ROOM,
} from '@/features/conversations/testFactory';
import type { IMessage } from '@/features/conversations/types';
import { httpClient } from '@/lib/network/httpClient';
import queryClient from '@/lib/queryClient';
import server from '@/test/server';
import { delay, http, HttpResponse } from 'msw';
import { beforeEach, describe, expect, it } from 'vitest';

httpClient.loadAuth({ getAccessToken: async () => 'token', endSession: () => {} });

const options = messagesOptions(ROOM);
const sequences = () => queryClient.getQueryData(options.queryKey)?.messages.map(x => x.sequence);

/** BE 의 조회 규칙대로 답하는 서버 */
let saved: IMessage[] = [];
let requests: string[] = [];
const messagesHandler = (wait = 0) =>
	http.get(`/api/conversations/${ROOM}/messages`, async ({ request }) => {
		const { searchParams } = new URL(request.url);
		requests.push(searchParams.toString());
		const limit = Number(searchParams.get('limit'));
		const before = Number(searchParams.get('before') ?? Infinity);
		const after = searchParams.get('after');

		const range = saved.filter(x => x.sequence < before && x.sequence > Number(after ?? 0));
		const data = after === null ? range.slice(-limit) : range.slice(0, limit);
		const response = { data, hasMore: range.length > limit };
		await delay(wait);
		return HttpResponse.json(response);
	});

const range = (from: number, to: number) =>
	Array.from({ length: to - from + 1 }, (_, i) => m(from + i));

beforeEach(() => {
	requests = [];
	saved = range(1, 3);
	useOutboxStore.getState().clear();
});

describe('메시지 캐시', () => {
	it('이어지는 메시지는 조회 없이 붙이고, 두 번 와도 한 번만 들어간다', async () => {
		server.use(messagesHandler());
		await queryClient.query(options);

		applyMessage(m(4), ME);
		applyMessage(m(4), ME);

		expect(sequences()).toEqual([1, 2, 3, 4]);
		expect(requests).toHaveLength(1);
	});

	it('순번이 비면 빠진 메시지를 조회해 채운다', async () => {
		server.use(messagesHandler());
		await queryClient.query(options);

		saved = range(1, 6);
		applyMessage(m(6), ME);

		await expect.poll(sequences).toEqual([1, 2, 3, 4, 5, 6]);
		expect(requests.at(-1)).toContain('after=3');
	});

	it('빠진 메시지를 조회하는 동안 온 메시지도 잃지 않는다', async () => {
		server.use(messagesHandler(30));
		await queryClient.query(options);

		saved = range(1, 5);
		applyMessage(m(5), ME);
		await expect.poll(() => requests.length).toBe(2);
		saved = range(1, 7);
		applyMessage(m(7), ME);

		await expect.poll(sequences).toEqual([1, 2, 3, 4, 5, 6, 7]);
	});

	it('첫 조회가 끝나기 전에 온 메시지를 잃지 않는다', async () => {
		server.use(messagesHandler(30));
		const loading = queryClient.query(options);
		await expect.poll(() => requests.length).toBe(1);

		applyMessage(m(4), ME);
		await loading;

		await expect.poll(sequences).toEqual([1, 2, 3, 4]);
	});

	it('이전 메시지를 조회하는 동안 온 메시지를 잃지 않는다', async () => {
		saved = range(1, 80);
		server.use(messagesHandler(30));
		await queryClient.query(options);
		expect(sequences()).toEqual(range(31, 80).map(x => x.sequence));

		const loading = fetchOlderMessages(ROOM);
		applyMessage(m(81), ME);
		await loading;

		expect(sequences()).toEqual(range(1, 81).map(x => x.sequence));
		expect(queryClient.getQueryData(options.queryKey)?.hasOlder).toBe(false);
	});

	it('재연결하면 100건이 넘게 밀렸어도 모두 채우고, 저장된 실패 메시지를 정리한다', async () => {
		server.use(
			messagesHandler(),
			http.get('/api/conversations', () => HttpResponse.json({ count: 0, data: [] })),
		);
		await queryClient.query(options);
		useOutboxStore
			.getState()
			.markSending({ conversationId: ROOM, content: '', clientMessageId: 'c200' });
		useOutboxStore.getState().markFailed('c200');

		saved = range(1, 250);
		syncAfterConnect();

		await expect.poll(() => sequences()?.length).toBe(250);
		expect(useOutboxStore.getState().messages).toEqual([]);
	});
});

describe('대화방 목록 캐시', () => {
	const list = conversationListOptions();
	const getPage = () => queryClient.getQueryData(list.queryKey)?.pages[0].data;

	it('목록에 있는 대화방은 조회 없이 갱신한다', async () => {
		let count = 0;
		server.use(
			http.get('/api/conversations', () => {
				count++;
				return HttpResponse.json({ count: 1, data: [createConversation()] });
			}),
		);
		await queryClient.infiniteQuery(list);

		applyMessage(m(1), ME);

		expect(getPage()).toMatchObject([{ unreadCount: 1, lastMessage: { sequence: 1 } }]);
		expect(count).toBe(1);
	});

	it('목록에 없는 대화방의 메시지가 오면 목록을 다시 조회하게 한다', async () => {
		server.use(http.get('/api/conversations', () => HttpResponse.json({ count: 0, data: [] })));
		await queryClient.infiniteQuery(list);

		applyMessage(m(1), ME);

		expect(queryClient.getQueryState(list.queryKey)?.isInvalidated).toBe(true);
	});
});
