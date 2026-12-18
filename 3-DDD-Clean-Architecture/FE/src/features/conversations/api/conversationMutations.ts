import {
	postConversation,
	postMessage,
	putRead,
} from '@/features/conversations/api/conversationApi';
import {
	applyMessage,
	applyReceipt,
	fetchOlderMessages,
	invalidateConversationList,
} from '@/features/conversations/api/conversationCache';
import useOutboxStore from '@/features/conversations/stores/outboxStore';
import type { ISendMessageRequest } from '@/features/conversations/types';
import { useMutation } from '@tanstack/react-query';

export const useStartConversation = () =>
	useMutation({ mutationFn: postConversation, onSuccess: invalidateConversationList });

export const useSendMessage = (conversationId: string, myId: string) =>
	useMutation({
		mutationFn: (data: ISendMessageRequest) => postMessage(conversationId, data),
		// 같은 대화방의 메시지는 입력한 순서대로 하나씩 보낸다
		scope: { id: `send:${conversationId}` },
		// 오프라인이면 대기하지 않고 바로 실패로 표시한다
		networkMode: 'always',
		onMutate: data => useOutboxStore.getState().markSending({ conversationId, ...data }),
		onSuccess: message => {
			useOutboxStore.getState().remove([message.clientMessageId]);
			applyMessage(message, myId);
		},
		onError: (_error, { clientMessageId }) =>
			useOutboxStore.getState().markFailed(clientMessageId),
	});

export const useMarkRead = (conversationId: string, myId: string) =>
	useMutation({
		mutationFn: (sequence: number) => putRead(conversationId, sequence),
		onSuccess: receipt => applyReceipt(receipt, myId),
		meta: { silent: true },
	});

export const useLoadOlderMessages = (conversationId: string) =>
	useMutation({
		mutationFn: () => fetchOlderMessages(conversationId),
		meta: { silent: true },
	});
