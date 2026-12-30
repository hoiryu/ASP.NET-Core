import ApiError from '@/network/apiError';
import { HttpClient } from '@/network/httpClient';
import { sessionService } from '@/services/sessionService';
import useTokenStore from '@/stores/tokenStore';
import server from '@/test/server';
import { delay, http, HttpResponse } from 'msw';
import { beforeEach, describe, expect, it } from 'vitest';

const client = new HttpClient();
client.loadAuth(sessionService);

const tokenResponse = (accessToken: string) => ({
	tokenType: 'Bearer',
	accessToken,
	expiresIn: 3600,
	refreshToken: `refresh-${accessToken}`,
});

const bearer = (request: Request) => request.headers.get('Authorization');

let refreshCount = 0;
/** 갱신하면 new 를 준다 */
const refreshHandler = http.post('/api/users/refresh', async () => {
	refreshCount++;
	await delay(20);
	return HttpResponse.json(tokenResponse('new'));
});

/** new 토큰만 받는 API. 본문을 그대로 돌려준다 */
const echoHandler = http.post('/api/echo', async ({ request }) =>
	bearer(request) === 'Bearer new'
		? HttpResponse.json(await request.json())
		: new HttpResponse(null, { status: 401 }),
);

beforeEach(() => {
	refreshCount = 0;
	sessionService.start(tokenResponse('old'));
});

describe('HttpClient + sessionService', () => {
	it('401 이면 토큰을 갱신하고 같은 본문으로 한 번 재시도한다', async () => {
		server.use(refreshHandler, echoHandler);

		await expect(client.post('echo', { a: 1 })).resolves.toEqual({ a: 1 });
		expect(refreshCount).toBe(1);
		expect(useTokenStore.getState().tokens?.accessToken).toBe('new');
	});

	it('동시에 실패한 요청은 갱신 한 번을 함께 쓴다', async () => {
		server.use(refreshHandler, echoHandler);

		const results = await Promise.all([1, 2, 3].map(n => client.post('echo', { n })));

		expect(results).toEqual([{ n: 1 }, { n: 2 }, { n: 3 }]);
		expect(refreshCount).toBe(1);
	});

	it('만료가 가까우면 요청하기 전에 갱신한다', async () => {
		const { tokens, setTokens } = useTokenStore.getState();
		setTokens({ ...tokens!, receivedAt: Date.now() - 3_590_000 });
		const seen: (string | null)[] = [];
		server.use(
			refreshHandler,
			http.get('/api/ping', ({ request }) => {
				seen.push(bearer(request));
				return HttpResponse.json(true);
			}),
		);

		await client.get('ping');

		expect(seen).toEqual(['Bearer new']);
	});

	it('갱신이 거절되면 세션을 끝낸다', async () => {
		server.use(
			echoHandler,
			http.post('/api/users/refresh', () => new HttpResponse(null, { status: 401 })),
		);

		await expect(client.post('echo', {})).rejects.toMatchObject({ status: 401 });
		expect(sessionService.isActive()).toBe(false);
	});

	it('갱신 서버에 연결하지 못하면 세션은 유지한다', async () => {
		server.use(
			echoHandler,
			http.post('/api/users/refresh', () => HttpResponse.error()),
		);

		await expect(client.post('echo', {})).rejects.toMatchObject({ status: 0 });
		expect(sessionService.isActive()).toBe(true);
	});

	it('새 토큰도 거절되면 더 재시도하지 않고 세션을 끝낸다', async () => {
		let count = 0;
		server.use(
			refreshHandler,
			http.get('/api/me', () => {
				count++;
				return new HttpResponse(null, { status: 401 });
			}),
		);

		await expect(client.get('me')).rejects.toMatchObject({ status: 401 });
		expect(count).toBe(2);
		expect(sessionService.isActive()).toBe(false);
	});

	it.each([
		['로그아웃하면', () => sessionService.logout(), undefined],
		['다른 계정으로 로그인하면', () => sessionService.start(tokenResponse('other')), 'other'],
	])(
		'갱신하는 사이 %s 받은 토큰을 버리고 요청도 다시 보내지 않는다',
		async (_, act, expected) => {
			let echoCount = 0;
			server.use(
				http.post('/api/users/refresh', () => {
					act();
					return HttpResponse.json(tokenResponse('new'));
				}),
				http.post('/api/echo', () => {
					echoCount++;
					return new HttpResponse(null, { status: 401 });
				}),
			);

			await expect(client.post('echo', {})).rejects.toMatchObject({ status: 401 });
			expect(echoCount).toBe(1);
			expect(useTokenStore.getState().tokens?.accessToken).toBe(expected);
		},
	);

	it('ProblemDetails 를 ApiError 로 바꾼다', async () => {
		server.use(
			http.get('/api/invalid', () =>
				HttpResponse.json(
					{ errors: { Name: ['필수입니다', '짧습니다'] } },
					{ status: 400 },
				),
			),
			http.get('/api/conflict', () => HttpResponse.json({ detail: '중복' }, { status: 409 })),
			http.get('/api/down', () => new HttpResponse('<html>', { status: 502 })),
		);

		await expect(client.get('invalid')).rejects.toMatchObject({
			status: 400,
			message: '필수입니다',
			fieldErrors: { name: '필수입니다' },
		});
		await expect(client.get('conflict')).rejects.toMatchObject({
			status: 409,
			message: '중복',
		});
		await expect(client.get('down')).rejects.toBeInstanceOf(ApiError);
	});

	it('취소한 요청은 ApiError 로 바꾸지 않는다', async () => {
		server.use(http.get('/api/slow', () => delay('infinite')));
		const controller = new AbortController();

		const request = client.get('slow', { signal: controller.signal });
		setTimeout(() => controller.abort(), 20);

		await expect(request).rejects.toMatchObject({ name: 'AbortError' });
	});
});
