import { CHAT_HUB_PATH } from '@/features/conversations/consts';
import type {
	IConversation,
	IMessage,
	IMessagePage,
	IMessageRangeRequest,
	IReadReceipt,
	ISendMessageRequest,
	TChatHubEvents,
} from '@/features/conversations/types';
import { httpClient } from '@/lib/network/httpClient';
import { signalRClient, type IHubLifecycle } from '@/lib/network/signalRClient';
import type { IListRequest, IPagedResponse } from '@/types/api';

export const getConversationList = (
	request: Pick<IListRequest, 'page' | 'pageSize'>,
	signal?: AbortSignal,
) =>
	httpClient.get<IPagedResponse<IConversation>>('conversations', {
		searchParams: { ...request },
		signal,
	});

/** 이미 있는 상대면 기존 대화방이 온다 */
export const postConversation = (peerId: string) =>
	httpClient.post<IConversation>('conversations', { peerId });

export const getMessages = (
	conversationId: string,
	request: IMessageRangeRequest,
	signal?: AbortSignal,
) =>
	httpClient.get<IMessagePage>(`conversations/${conversationId}/messages`, {
		searchParams: { ...request },
		signal,
	});

export const postMessage = (conversationId: string, data: ISendMessageRequest) =>
	httpClient.post<IMessage>(`conversations/${conversationId}/messages`, data);

export const putRead = (conversationId: string, sequence: number) =>
	httpClient.put<IReadReceipt>(`conversations/${conversationId}/read`, { sequence });

/** 반환 = 구독 해제 함수 */
export const subscribeChatHub = (
	events: { [K in keyof TChatHubEvents]: (payload: TChatHubEvents[K]) => void },
	lifecycle: IHubLifecycle,
) => signalRClient.subscribe<TChatHubEvents>(CHAT_HUB_PATH, events, lifecycle);
