import { getMe, getUserList, getUserSearch } from '@/features/users/api/userApi';
import type { IListRequest } from '@/types/api';
import { keepPreviousData, queryOptions, useSuspenseQuery } from '@tanstack/react-query';

/** 로그인한 사용자. _authenticated 가드가 미리 채운다 */
export const meOptions = () =>
	queryOptions({
		queryKey: ['users', 'me'],
		queryFn: ({ signal }) => getMe(signal),
		staleTime: Infinity,
		gcTime: Infinity,
		meta: { silent: true },
	});

export const useMe = () => useSuspenseQuery(meOptions()).data;

export const userSearchOptions = (keyword: string) =>
	queryOptions({
		queryKey: ['users', 'search', keyword],
		queryFn: ({ signal }) => getUserSearch(keyword, signal),
		enabled: keyword !== '',
		placeholderData: keepPreviousData,
	});

export const userListOptions = (request: IListRequest) =>
	queryOptions({
		queryKey: ['users', 'list', request],
		queryFn: ({ signal }) => getUserList(request, signal),
		placeholderData: keepPreviousData,
	});
