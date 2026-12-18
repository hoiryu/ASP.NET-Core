import { ENV_API_BASE_URL } from '@/config/env';
import ApiError from '@/lib/apiError';
import ky, { isHTTPError, type KyInstance, type Options } from 'ky';

export interface ISessionAuth {
	/**
	 * 유효한 access token. 만료가 가까우면 갱신한다. 로그인하지 않았거나 세션이 끝났으면 null
	 * @param rejectedToken 서버가 401 로 거절한 토큰. 이 토큰이면 만료 전이라도 갱신한다
	 */
	getAccessToken: (rejectedToken?: string) => Promise<string | null>;
	endSession: () => void;
}

type TRequestOptions = Pick<Options, 'signal' | 'searchParams'>;

const BEARER = 'Bearer ';

export class HttpClient {
	/** 토큰 없이 보내는 요청 (로그인·가입·토큰 갱신) */
	public readonly anonymous: KyInstance;
	private readonly authorized: KyInstance;
	private auth: ISessionAuth | null = null;

	constructor(baseURL = ENV_API_BASE_URL) {
		this.anonymous = ky.create({
			prefix: `${baseURL}/api`,
			timeout: 30_000,
			// 자동 재시도는 끈다(조회 재시도는 TanStack Query 가 한다). 한도 1 은 아래 401 재시도용이다
			retry: { limit: 1, methods: [] },
			hooks: {
				beforeError: [
					({ error }) => {
						if (error instanceof ApiError) return error;
						if (isHTTPError(error))
							return ApiError.fromProblem(error.response.status, error.data, error);

						// 화면 이동 등으로 취소한 요청은 TanStack Query 가 알아보도록 그대로 둔다
						if (error.name === 'AbortError') return error;

						return new ApiError(0, undefined, undefined, { cause: error });
					},
				],
			},
		});

		this.authorized = this.anonymous.extend({
			hooks: {
				beforeRequest: [
					async ({ request }) => {
						const token = await this.auth?.getAccessToken();
						if (!token) throw new ApiError(401);

						request.headers.set('Authorization', BEARER + token);
					},
				],
				afterResponse: [
					async ({ request, response, retryCount }) => {
						if (response.status !== 401) return;

						// 새 토큰도 거절됐다 (탈퇴한 계정 등)
						if (retryCount > 0) {
							this.auth?.endSession();
							return;
						}

						const rejected = request.headers.get('Authorization')?.slice(BEARER.length);
						const token = await this.auth?.getAccessToken(rejected);
						if (!token) return;

						const headers = new Headers(request.headers);
						headers.set('Authorization', BEARER + token);

						return ky.retry({ request: new Request(request, { headers }), delay: 0 });
					},
				],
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
