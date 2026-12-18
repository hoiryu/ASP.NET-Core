import useOutboxStore from '@/features/conversations/stores/outboxStore';
import type { QueryClient } from '@tanstack/react-query';

/** 이전 사용자의 데이터를 비운다. 사용자별 상태를 새로 만들면 여기에 더한다 */
export const resetUserData = (queryClient: QueryClient) => {
	queryClient.clear();
	useOutboxStore.getState().clear();
};
