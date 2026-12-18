import { getMessages } from '@/features/conversations/api/conversationApi';
import {
	conversationListOptions,
	MESSAGES_KEY,
	messagesOptions,
} from '@/features/conversations/api/conversationQueries';
import { CATCH_UP_PAGE_SIZE, MESSAGE_PAGE_SIZE } from '@/features/conversations/consts';
import useOutboxStore from '@/features/conversations/stores/outboxStore';
import type {
	IConversation,
	IMessage,
	IMessageHistory,
	IReadReceipt,
} from '@/features/conversations/types';
import {
	hasGapBefore,
	lastSequenceOf,
	mergeMessages,
	withMessage,
	withReceipt,
} from '@/features/conversations/utils';
import queryClient from '@/lib/queryClient';
import { noop } from 'es-toolkit';

// 실시간 이벤트와 쓰기 응답을 Query 캐시에 반영한다. 대화방·메시지 캐시를 바꾸는 코드는 이 파일에만 둔다

const catchingUp = new Map<string, Promise<void>>();

export const invalidateConversationList = () =>
	queryClient.invalidateQueries({ queryKey: conversationListOptions().queryKey });

const updateConversation = (
	conversationId: string,
	update: (conversation: IConversation) => IConversation,
) => {
	const { queryKey } = conversationListOptions();
	const state = queryClient.getQueryState(queryKey);
	if (!state) return;

	const isLoaded = state.data?.pages.some(({ data }) => data.some(c => c.id === conversationId));

	// 새 대화방이거나, 조회 중이라 여기서 바꿔도 응답에 덮이는 경우에는 다시 조회한다
	if (!isLoaded || state.fetchStatus === 'fetching') void invalidateConversationList();
	if (!isLoaded) return;

	queryClient.setQueryData(
		queryKey,
		data =>
			data && {
				...data,
				pages: data.pages.map(page => ({
					...page,
					data: page.data.map(c => (c.id === conversationId ? update(c) : c)),
				})),
			},
	);
};

const getHistory = (conversationId: string) =>
	queryClient.getQueryData(messagesOptions(conversationId).queryKey);

const mergeHistory = (conversationId: string, incoming: IMessage[], hasOlder?: boolean) => {
	queryClient.setQueryData(
		messagesOptions(conversationId).queryKey,
		history =>
			history && {
				messages: mergeMessages(history.messages, incoming),
				hasOlder: hasOlder ?? history.hasOlder,
			},
	);
	// 응답을 받지 못해 실패로 표시됐지만 서버에는 저장된 메시지도 여기서 정리된다
	useOutboxStore.getState().remove(incoming.map(m => m.clientMessageId));
};

const fetchMissed = async (conversationId: string) => {
	for (;;) {
		const history = getHistory(conversationId);
		if (!history) return;

		const { data, hasMore } = await getMessages(conversationId, {
			after: lastSequenceOf(history.messages),
			limit: CATCH_UP_PAGE_SIZE,
		});
		mergeHistory(conversationId, data);

		if (!hasMore || data.length === 0) return;
	}
};

/** 마지막으로 받은 순번 뒤의 메시지를 모두 받는다. 같은 대화방의 동시 호출은 하나로 합친다 */
const catchUp = (conversationId: string) => {
	const running = catchingUp.get(conversationId);
	if (running) return running;

	const task = fetchMissed(conversationId)
		// 실패해도 마지막 순번이 그대로라서 다음 메시지나 재연결 때 다시 시도한다
		.catch(noop)
		.finally(() => catchingUp.delete(conversationId));
	catchingUp.set(conversationId, task);

	return task;
};

const applyToHistory = (message: IMessage) => {
	const options = messagesOptions(message.conversationId);
	const state = queryClient.getQueryState(options.queryKey);

	if (!state?.data) {
		// 첫 조회가 끝난 뒤 반영한다. 조회하고 있지 않으면 열어 볼 때 함께 받는다
		if (state?.fetchStatus === 'fetching')
			void queryClient
				.query({ ...options, staleTime: 'static' })
				.then(() => applyToHistory(message), noop);
		return;
	}

	if (!hasGapBefore(state.data, message)) {
		mergeHistory(message.conversationId, [message]);
		return;
	}

	// 이미 진행 중인 조회는 이 메시지가 저장되기 전에 응답을 받았을 수 있으므로, 끝난 뒤 다시 확인한다
	const isJoining = catchingUp.has(message.conversationId);
	void catchUp(message.conversationId).then(() => {
		if (isJoining) applyToHistory(message);
	});
};

/** 새 메시지를 대화방 목록과 메시지 캐시에 반영한다 (Hub 이벤트, 전송 응답 공용) */
export const applyMessage = (message: IMessage, myId: string) => {
	updateConversation(message.conversationId, c => withMessage(c, message, myId));
	applyToHistory(message);
};

export const applyReceipt = (receipt: IReadReceipt, myId: string) =>
	updateConversation(receipt.conversationId, c => withReceipt(c, receipt, myId));

/** 가장 오래된 메시지 앞의 한 페이지를 더 받는다 */
export const fetchOlderMessages = async (conversationId: string) => {
	const history = getHistory(conversationId);
	const before = history?.messages[0]?.sequence;
	if (!history?.hasOlder || !before) return;

	const { data, hasMore } = await getMessages(conversationId, {
		before,
		limit: MESSAGE_PAGE_SIZE,
	});
	mergeHistory(conversationId, data, hasMore);
};

/** Hub 에 연결·재연결한 직후: 끊긴 사이 놓친 것을 채운다 */
export const syncAfterConnect = () => {
	void invalidateConversationList();

	const histories = queryClient.getQueriesData<IMessageHistory>({ queryKey: [MESSAGES_KEY] });
	for (const [[, conversationId], history] of histories)
		if (history) void catchUp(conversationId as string);
};
