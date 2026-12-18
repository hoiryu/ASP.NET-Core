import { getConversationList, getMessages } from '@/features/conversations/api/conversationApi';
import { CONVERSATION_PAGE_SIZE, MESSAGE_PAGE_SIZE } from '@/features/conversations/consts';
import type { IMessageHistory } from '@/features/conversations/types';
import { sortConversations } from '@/features/conversations/utils';
import { infiniteQueryOptions, queryOptions } from '@tanstack/react-query';

export const conversationListOptions = () =>
	infiniteQueryOptions({
		queryKey: ['conversations'],
		queryFn: ({ pageParam, signal }) =>
			getConversationList({ page: pageParam, pageSize: CONVERSATION_PAGE_SIZE }, signal),
		initialPageParam: 1,
		getNextPageParam: (lastPage, _pages, page) =>
			page * CONVERSATION_PAGE_SIZE < lastPage.count ? page + 1 : undefined,
		select: ({ pages }) => sortConversations(pages.flatMap(page => page.data)),
		meta: { silent: true },
	});

export const MESSAGES_KEY = 'messages';

/**
 * 처음 한 번만 조회하고 그 뒤로는 conversationCache 가 Hub 이벤트로 최신을 유지한다.
 * 이전 메시지도 여기에 병합한다. useInfiniteQuery 는 조회를 시작한 시점의 페이지로 덮어써서
 * 조회 중에 온 메시지를 잃는다
 */
export const messagesOptions = (conversationId: string) =>
	queryOptions({
		queryKey: [MESSAGES_KEY, conversationId],
		queryFn: async ({ signal }): Promise<IMessageHistory> => {
			const { data, hasMore } = await getMessages(
				conversationId,
				{ limit: MESSAGE_PAGE_SIZE },
				signal,
			);
			return { messages: data, hasOlder: hasMore };
		},
		staleTime: Infinity,
		meta: { silent: true },
	});
