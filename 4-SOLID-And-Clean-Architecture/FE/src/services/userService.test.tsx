import { httpClient } from '@/network/httpClient';
import queryClient from '@/network/queryClient';
import { userService } from '@/services/userService';
import server from '@/test/server';
import type { IPagedResponse } from '@/types/api';
import type { IUser } from '@/types/user';
import { QueryClientProvider, useMutation, useQuery } from '@tanstack/react-query';
import { act, renderHook, waitFor } from '@testing-library/react';
import { http, HttpResponse } from 'msw';
import type { ReactNode } from 'react';
import { beforeEach, describe, expect, expectTypeOf, it } from 'vitest';

const user: IUser = {
	id: 'u1',
	name: 'Kim',
	email: 'kim@mail.com',
	dateOfBirth: null,
	gender: null,
	address: null,
	receiveNewsLetters: false,
	roles: [],
};

const wrapper = ({ children }: { children: ReactNode }) => (
	<QueryClientProvider client={queryClient}>{children}</QueryClientProvider>
);

beforeEach(() =>
	httpClient.loadAuth({
		getAccessToken: () => Promise.resolve('token'),
		endSession: () => undefined,
	}),
);

describe('userService', () => {
	it('물려받은 목록 옵션으로 조회하고 타입이 컴포넌트까지 이어진다', async () => {
		let search = '';
		server.use(
			http.get('/api/users', ({ request }) => {
				search = new URL(request.url).search;
				return HttpResponse.json({ count: 1, data: [user] });
			}),
		);

		const { result } = renderHook(
			() => useQuery(userService.listOptions({ page: 2, pageSize: 10 })),
			{ wrapper },
		);

		await waitFor(() => expect(result.current.data).toEqual({ count: 1, data: [user] }));
		expect(search).toBe('?page=2&pageSize=10');
		expectTypeOf(result.current.data).toEqualTypeOf<IPagedResponse<IUser> | undefined>();
	});

	it('수정은 id 를 filter 로 보내고 목록을 다시 조회한다', async () => {
		let listCount = 0;
		let filter: string | null = null;
		server.use(
			http.get('/api/users', () => {
				listCount++;
				return HttpResponse.json({ count: 1, data: [user] });
			}),
			http.patch('/api/users', ({ request }) => {
				filter = new URL(request.url).searchParams.get('filter');
				return HttpResponse.json(1);
			}),
		);

		const { result } = renderHook(
			() => ({
				list: useQuery(userService.listOptions({})),
				update: useMutation(userService.updateOptions()),
			}),
			{ wrapper },
		);
		await waitFor(() => expect(result.current.list.isSuccess).toBe(true));

		await act(() => result.current.update.mutateAsync({ id: 'u1', data: { name: 'Lee' } }));

		expect(filter).toBe('id=u1');
		await waitFor(() => expect(listCount).toBe(2));
	});

	it('내 정보를 수정하면 응답을 캐시에 넣는다', async () => {
		server.use(
			http.patch('/api/users/me', async ({ request }) =>
				HttpResponse.json({ ...user, ...((await request.json()) as object) }),
			),
		);

		const { result } = renderHook(() => useMutation(userService.updateMeOptions()), {
			wrapper,
		});
		await act(() => result.current.mutateAsync({ name: 'Lee' }));

		expect(queryClient.getQueryData(userService.meOptions().queryKey)?.name).toBe('Lee');
	});
});
