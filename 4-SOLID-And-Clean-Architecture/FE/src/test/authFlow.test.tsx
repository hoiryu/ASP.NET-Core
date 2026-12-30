import { httpClient } from '@/network/httpClient';
import queryClient from '@/network/queryClient';
import { routeTree } from '@/routeTree.gen';
import { sessionService } from '@/services/sessionService';
import useTokenStore from '@/stores/tokenStore';
import server from '@/test/server';
import { QueryClientProvider } from '@tanstack/react-query';
import { createMemoryHistory, createRouter, RouterProvider } from '@tanstack/react-router';
import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { http, HttpResponse } from 'msw';
import { beforeEach, describe, expect, it } from 'vitest';

const EMAIL = 'kim@mail.com';
const PASSWORD = 'abcd1234';

const loginHandler = http.post('/api/users/login', async ({ request }) => {
	const { email, password } = (await request.json()) as { email: string; password: string };
	return email === EMAIL && password === PASSWORD
		? HttpResponse.json({
				tokenType: 'Bearer',
				accessToken: 'token',
				expiresIn: 3600,
				refreshToken: 'refresh',
			})
		: new HttpResponse(null, { status: 401 });
});

const meHandler = http.get('/api/users/me', ({ request }) =>
	request.headers.get('Authorization') === 'Bearer token'
		? HttpResponse.json({ id: 'u1', name: 'Kim', email: EMAIL, roles: [] })
		: new HttpResponse(null, { status: 401 }),
);

const renderApp = (path: string) => {
	const router = createRouter({
		routeTree,
		context: { queryClient },
		history: createMemoryHistory({ initialEntries: [path] }),
	});
	render(
		<QueryClientProvider client={queryClient}>
			<RouterProvider router={router} />
		</QueryClientProvider>,
	);
	return router;
};

const fillLogin = async (password: string) => {
	await userEvent.type(await screen.findByLabelText('이메일'), EMAIL);
	await userEvent.type(screen.getByLabelText('비밀번호'), password);
	await userEvent.click(screen.getByRole('button', { name: '로그인' }));
};

beforeEach(() => {
	httpClient.loadAuth(sessionService);
	useTokenStore.setState({ tokens: null });
});

describe('로그인 흐름', () => {
	it('로그인하면 첫 화면으로 가고, 로그아웃하면 캐시를 비우고 로그인 화면으로 간다', async () => {
		server.use(loginHandler, meHandler);
		const router = renderApp('/');

		await fillLogin(PASSWORD);
		expect(await screen.findByText('Kim님, 안녕하세요')).toBeInTheDocument();

		await userEvent.click(screen.getByRole('button', { name: '로그아웃' }));
		await waitFor(() => expect(router.state.location.pathname).toBe('/login'));
		expect(await screen.findByLabelText('이메일')).toBeInTheDocument();
		await waitFor(() => expect(queryClient.getQueryCache().getAll()).toEqual([]));
	});

	it('비밀번호가 틀리면 폼에 안내한다', async () => {
		server.use(loginHandler);
		renderApp('/login');

		await fillLogin('wrong');

		expect(await screen.findByText('이메일 또는 비밀번호가 맞지 않습니다')).toBeInTheDocument();
		expect(sessionService.isActive()).toBe(false);
	});

	it.each([
		['가입하면 바로 로그인한다', 200, 'Kim님, 안녕하세요'],
		['이미 가입한 이메일이면 필드에 표시한다', 409, '이미 가입한 이메일입니다'],
	])('%s', async (_, status, expected) => {
		server.use(
			loginHandler,
			meHandler,
			http.post('/api/users/register', () => HttpResponse.json({}, { status })),
		);
		renderApp('/register');

		await userEvent.type(await screen.findByLabelText('이름'), 'Kim');
		await userEvent.type(screen.getByLabelText('이메일'), EMAIL);
		await userEvent.type(screen.getByLabelText('비밀번호'), PASSWORD);
		await userEvent.click(screen.getByRole('button', { name: '가입하기' }));

		expect(await screen.findByText(expected)).toBeInTheDocument();
	});

	it('다른 사이트로 보내는 redirect 는 버린다', async () => {
		const router = renderApp('/login?redirect=//evil.com');

		await screen.findByLabelText('이메일');
		expect(router.state.location.search).toEqual({});
	});
});
