import { ENV_API_BASE_URL } from '@/config/env';
import { attachToken } from '@/lib/network/interceptors/attachToken';
import { refreshOn401 } from '@/lib/network/interceptors/refreshOn401';
import { toApiError } from '@/lib/network/interceptors/toApiError';
import type { ISessionAuth } from '@/lib/network/sessionAuth';
import ky, { type KyInstance, type Options } from 'ky';

type TRequestOptions = Pick<Options, 'signal' | 'searchParams'>;

export class HttpClient {
	/** 토큰 없이 보내는 요청 (로그인·가입·토큰 갱신) */
	public readonly anonymous: KyInstance;
	private readonly authorized: KyInstance;
	private auth: ISessionAuth | null = null;

	constructor(baseURL = ENV_API_BASE_URL) {
		this.anonymous = ky.create({
			prefix: `${baseURL}/api`,
			timeout: 30_000,
			// 자동 재시도는 끈다(조회 재시도는 TanStack Query 가 한다). 한도 1 은 refreshOn401 의 재시도용이다
			retry: { limit: 1, methods: [] },
			hooks: { beforeError: [toApiError] },
		});

		const getAuth = () => this.auth;
		this.authorized = this.anonymous.extend({
			hooks: {
				beforeRequest: [attachToken(getAuth)],
				afterResponse: [refreshOn401(getAuth)],
			},
		});
	}

	// 세션 갱신이 HttpClient 를 쓰므로 생성자가 아니라 나중에 연결한다 (main.tsx)
	public loadAuth = (auth: ISessionAuth) => {
		this.auth = auth;
	};

	public get = <T>(url: string, options?: TRequestOptions) =>
		this.authorized.get(url, options).json<T>();

	public post = <T>(url: string, json: unknown, options?: TRequestOptions) =>
		this.authorized.post(url, { ...options, json }).json<T>();

	public put = <T>(url: string, json: unknown, options?: TRequestOptions) =>
		this.authorized.put(url, { ...options, json }).json<T>();

	public patch = <T>(url: string, json: unknown, options?: TRequestOptions) =>
		this.authorized.patch(url, { ...options, json }).json<T>();

	public delete = <T>(url: string, options?: TRequestOptions) =>
		this.authorized.delete(url, options).json<T>();
}

/** 앱 전체가 함께 쓰는 인스턴스. 인증은 main.tsx 에서 연결한다 */
export const httpClient = new HttpClient();
