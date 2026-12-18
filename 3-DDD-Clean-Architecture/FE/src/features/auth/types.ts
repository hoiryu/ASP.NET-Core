export interface ILoginRequest {
	email: string;
	password: string;
}

export interface ITokenResponse {
	tokenType: string;
	accessToken: string;
	/** 초 */
	expiresIn: number;
	refreshToken: string;
}

export interface IAuthTokens extends ITokenResponse {
	/** 받은 시각(ms). 만료 시점은 이 값 + expiresIn 으로 판단한다 */
	receivedAt: number;
	/** 로그인마다 새로 만들고 토큰 갱신에는 유지한다. 다른 탭에서 다시 로그인했는지 구분하는 데 쓴다 */
	sessionId: string;
}

export interface IRegisterRequest extends ILoginRequest {
	name: string;
	receiveNewsLetters: boolean;
}
