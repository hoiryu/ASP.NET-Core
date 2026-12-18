import { ENV_API_BASE_URL } from '@/config/env';
import type { ISessionAuth } from '@/lib/network/sessionAuth';
import { HubConnectionBuilder, LogLevel } from '@microsoft/signalr';

export interface IHubLifecycle {
	/** 최초 연결과 재연결 직후. 끊긴 사이 놓친 이벤트가 있을 수 있으니 다시 조회한다 */
	onConnected: () => void;
	/** 연결이 끊겼다. 자동으로 다시 연결한다 */
	onDisconnected: () => void;
}

const RETRY_DELAYS_MS = [0, 1000, 3000, 5000];
const MAX_RETRY_DELAY_MS = 10_000;

/** 서버 → 클라이언트 푸시 구독 전용. 조회·쓰기는 REST(HttpClient)로 한다 */
export class SignalRClient {
	private auth: Pick<ISessionAuth, 'getAccessToken'> | null = null;

	constructor(private readonly baseURL = ENV_API_BASE_URL) {}

	public loadAuth = (auth: Pick<ISessionAuth, 'getAccessToken'>) => {
		this.auth = auth;
	};

	/** Hub 에 연결하고 이벤트를 구독한다. 반환 = 해제 함수 */
	public subscribe = <T extends Record<string, unknown>>(
		hubPath: string,
		events: { [K in keyof T]: (payload: T[K]) => void },
		lifecycle: IHubLifecycle,
	): (() => void) => {
		let disposed = false;
		let timer: ReturnType<typeof setTimeout>;

		const connection = new HubConnectionBuilder()
			.withUrl(this.baseURL + hubPath, {
				// 연결·재연결할 때마다 부른다. 토큰 만료로 서버가 끊어도 새 토큰으로 다시 연결된다
				accessTokenFactory: async () => (await this.auth?.getAccessToken()) ?? '',
			})
			.withAutomaticReconnect({
				nextRetryDelayInMilliseconds: ({ previousRetryCount }) =>
					RETRY_DELAYS_MS[previousRetryCount] ?? MAX_RETRY_DELAY_MS,
			})
			// 연결 실패는 화면의 연결 상태로 보여주므로 콘솔에는 남기지 않는다
			.configureLogging(LogLevel.None)
			.build();

		for (const [event, handler] of Object.entries(events)) connection.on(event, handler);

		const start = async () => {
			try {
				await connection.start();
				if (!disposed) lifecycle.onConnected();
			} catch {
				// 최초 연결 실패와 서버의 연결 거부는 자동 재연결 대상이 아니라 직접 다시 시도한다
				scheduleStart(MAX_RETRY_DELAY_MS / 2);
			}
		};
		const scheduleStart = (delay: number) => {
			if (disposed) return;
			timer = setTimeout(() => void start(), delay);
		};

		connection.onreconnecting(() => lifecycle.onDisconnected());
		connection.onreconnected(() => lifecycle.onConnected());
		connection.onclose(() => {
			if (disposed) return;
			lifecycle.onDisconnected();
			scheduleStart(MAX_RETRY_DELAY_MS / 2);
		});

		// StrictMode 의 구독 → 해제 → 재구독에서 연결을 두 번 맺지 않도록 한 박자 늦춘다
		scheduleStart(0);

		return () => {
			disposed = true;
			clearTimeout(timer);
			void connection.stop();
		};
	};
}

/** 앱 전체가 함께 쓰는 인스턴스. 인증은 main.tsx 에서 연결한다 */
export const signalRClient = new SignalRClient();
