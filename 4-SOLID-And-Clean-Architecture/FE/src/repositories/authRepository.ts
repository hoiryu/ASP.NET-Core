import { httpClient } from '@/network/httpClient';
import type { ILoginRequest, IRegisterRequest, ITokenResponse } from '@/types/auth';
import type { IUser } from '@/types/user';

/** 토큰 없이 보내는 계정 요청 */
export default class AuthRepository {
	public login = (data: ILoginRequest) =>
		httpClient.anonymous.post('users/login', { json: data }).json<ITokenResponse>();

	public refresh = (refreshToken: string) =>
		httpClient.anonymous
			.post('users/refresh', { json: { refreshToken } })
			.json<ITokenResponse>();

	public register = (data: IRegisterRequest) =>
		httpClient.anonymous.post('users/register', { json: data }).json<IUser>();
}

export const authRepository = new AuthRepository();
