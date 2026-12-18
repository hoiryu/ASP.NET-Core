export interface ISessionAuth {
	/**
	 * 유효한 access token. 만료가 가까우면 갱신한다. 로그인하지 않았거나 세션이 끝났으면 null
	 * @param rejectedToken 서버가 401 로 거절한 토큰. 이 토큰이면 만료 전이라도 갱신한다
	 */
	getAccessToken: (rejectedToken?: string) => Promise<string | null>;
	endSession: () => void;
}

/** 인증은 클라이언트를 만든 뒤에 연결되므로 요청할 때마다 꺼내 쓴다 */
export type TGetAuth = () => ISessionAuth | null;
