import { postRefresh } from '@/features/auth/api/authApi';
import useTokenStore from '@/features/auth/stores/tokenStore';
import type { IAuthTokens, ITokenResponse } from '@/features/auth/types';
import { shouldRefreshToken } from '@/features/auth/utils';
import ApiError from '@/lib/apiError';
import type { ISessionAuth } from '@/lib/network/sessionAuth';
import { toast } from 'sonner';

let refreshing: Promise<string | null> | null = null;

const save = (response: ITokenResponse, sessionId: string) =>
	useTokenStore.getState().setTokens({ ...response, receivedAt: Date.now(), sessionId });

const refresh = async ({ refreshToken, sessionId }: IAuthTokens) => {
	try {
		const response = await postRefresh(refreshToken);

		// 갱신하는 사이 로그아웃했거나 다시 로그인했으면 받은 토큰을 버린다.
		// 새 세션의 토큰도 주지 않는다 (이전 사용자의 요청이 새 사용자로 나가게 된다)
		if (useTokenStore.getState().tokens?.sessionId !== sessionId) return null;

		save(response, sessionId);
		return response.accessToken;
	} catch (error) {
		// 연결 실패 등은 세션이 끝난 것이 아니므로 요청만 실패시킨다
		if (!(error instanceof ApiError) || error.status !== 401) throw error;

		if (useTokenStore.getState().tokens?.sessionId === sessionId) session.endSession();
		return null;
	}
};

/** 로그인 세션. React 밖(HttpClient·SignalRClient·라우트 가드)에서도 쓴다 */
const session = {
	isActive: () => useTokenStore.getState().tokens !== null,

	start: (response: ITokenResponse) => save(response, crypto.randomUUID()),

	/** 로그인 화면으로 보내는 일은 _authenticated 레이아웃이 한다 */
	logout: () => useTokenStore.getState().setTokens(null),

	// 서버가 세션을 끝냈을 때. 여러 요청이 동시에 실패해도 안내는 한 번만 한다
	endSession: () => {
		if (!session.isActive()) return;

		session.logout();
		toast.error('로그인이 만료되었습니다. 다시 로그인해 주세요', { id: 'session-ended' });
	},

	getAccessToken: async (rejectedToken?: string) => {
		const { tokens } = useTokenStore.getState();
		if (!tokens) return null;
		if (tokens.accessToken !== rejectedToken && !shouldRefreshToken(tokens))
			return tokens.accessToken;

		// 동시에 온 요청은 갱신 한 번을 함께 기다린다
		refreshing ??= refresh(tokens).finally(() => {
			refreshing = null;
		});

		return refreshing;
	},
} satisfies ISessionAuth & Record<string, unknown>;

export default session;
