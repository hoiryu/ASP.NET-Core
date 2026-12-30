import ApiError from '@/network/apiError';
import type { ISessionAuth } from '@/network/sessionAuth';
import type AuthRepository from '@/repositories/authRepository';
import { authRepository } from '@/repositories/authRepository';
import useTokenStore from '@/stores/tokenStore';
import type { IAuthTokens, ITokenResponse } from '@/types/auth';
import { toast } from 'sonner';

const REFRESH_MARGIN_MS = 60_000;

/** 만료 1분 전부터 true (유효 시간이 짧으면 절반이 지났을 때부터) */
const shouldRefreshToken = ({ receivedAt, expiresIn }: IAuthTokens) => {
	const lifetime = expiresIn * 1000;
	return Date.now() >= receivedAt + lifetime - Math.min(REFRESH_MARGIN_MS, lifetime / 2);
};

/** 로그인 세션. React 밖(HttpClient·라우트 가드)에서 쓰므로 옵션이 아니라 값을 바로 돌려준다 */
export default class SessionService implements ISessionAuth {
	private refreshing: Promise<string | null> | null = null;

	constructor(private readonly authRepository: AuthRepository) {}

	public isActive = () => this.tokens !== null;

	public start = (response: ITokenResponse) => this.save(response, crypto.randomUUID());

	/** 로그인 화면으로 보내는 일은 (authenticated) 레이아웃이 한다 */
	public logout = () => useTokenStore.getState().setTokens(null);

	// 서버가 세션을 끝냈을 때. 여러 요청이 동시에 실패해도 안내는 한 번만 한다
	public endSession = () => {
		if (!this.isActive()) return;

		this.logout();
		toast.error('로그인이 만료되었습니다. 다시 로그인해 주세요', { id: 'session-ended' });
	};

	public getAccessToken = async (rejectedToken?: string) => {
		const { tokens } = this;
		if (!tokens) return null;
		if (tokens.accessToken !== rejectedToken && !shouldRefreshToken(tokens))
			return tokens.accessToken;

		// 동시에 온 요청은 갱신 한 번을 함께 기다린다
		this.refreshing ??= this.refresh(tokens).finally(() => {
			this.refreshing = null;
		});

		return this.refreshing;
	};

	private get tokens() {
		return useTokenStore.getState().tokens;
	}

	private save = (response: ITokenResponse, sessionId: string) =>
		useTokenStore.getState().setTokens({ ...response, receivedAt: Date.now(), sessionId });

	private refresh = async ({ refreshToken, sessionId }: IAuthTokens) => {
		try {
			const response = await this.authRepository.refresh(refreshToken);

			// 갱신하는 사이 로그아웃했거나 다시 로그인했으면 받은 토큰을 버린다.
			// 새 세션의 토큰도 주지 않는다 (이전 사용자의 요청이 새 사용자로 나가게 된다)
			if (this.tokens?.sessionId !== sessionId) return null;

			this.save(response, sessionId);
			return response.accessToken;
		} catch (error) {
			// 연결 실패 등은 세션이 끝난 것이 아니므로 요청만 실패시킨다
			if (!(error instanceof ApiError) || error.status !== 401) throw error;

			if (this.tokens?.sessionId === sessionId) this.endSession();
			return null;
		}
	};
}

export const sessionService = new SessionService(authRepository);
