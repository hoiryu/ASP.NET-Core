import { conversationListOptions } from '@/features/conversations/api/conversationQueries';
import { useSuspenseInfiniteQuery } from '@tanstack/react-query';
import { useEffect } from 'react';

/**
 * 대화방 하나 (상대 이름, 읽음 순번). 단건 조회 API 가 없어 목록에서 찾고, 없으면 다음 페이지를 받는다.
 * 찾는 중이거나 없으면 undefined
 */
const useConversation = (conversationId: string) => {
	const { data, hasNextPage, isFetching, isError, fetchNextPage } =
		useSuspenseInfiniteQuery(conversationListOptions());
	const conversation = data.find(c => c.id === conversationId);
	const shouldFetchMore = !conversation && hasNextPage && !isFetching && !isError;

	useEffect(() => {
		if (shouldFetchMore) void fetchNextPage();
	}, [shouldFetchMore, fetchNextPage]);

	return conversation;
};

export default useConversation;
