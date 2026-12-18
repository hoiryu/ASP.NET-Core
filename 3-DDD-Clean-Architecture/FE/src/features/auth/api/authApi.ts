import type { ILoginRequest, IRegisterRequest, ITokenResponse } from '@/features/auth/types';
import { httpClient } from '@/lib/network/httpClient';

export const postLogin = (data: ILoginRequest) =>
	httpClient.anonymous.post('users/login', { json: data }).json<ITokenResponse>();

export const postRefresh = (refreshToken: string) =>
	httpClient.anonymous.post('users/refresh', { json: { refreshToken } }).json<ITokenResponse>();

export const postRegister = (data: IRegisterRequest) =>
	httpClient.anonymous.post('users/register', { json: data }).json<{ id: string }>();
