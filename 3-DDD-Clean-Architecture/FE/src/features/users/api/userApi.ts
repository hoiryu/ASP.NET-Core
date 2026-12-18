import type {
	IUser,
	IUserSummary,
	TUpdateMeRequest,
	TUpdateUserRequest,
} from '@/features/users/types';
import { httpClient } from '@/lib/network/httpClient';
import type { IListRequest, IPagedResponse } from '@/types/api';

export const getMe = (signal?: AbortSignal) => httpClient.get<IUser>('users/me', { signal });

export const patchMe = (data: TUpdateMeRequest) => httpClient.patch<IUser>('users/me', data);

export const getUserSearch = (keyword: string, signal?: AbortSignal) =>
	httpClient.get<IUserSummary[]>('users/search', { searchParams: { keyword }, signal });

/** 관리자 전용 */
export const getUserList = (request: IListRequest, signal?: AbortSignal) =>
	httpClient.get<IPagedResponse<IUser>>('users', { searchParams: { ...request }, signal });

/** 관리자 전용. 반환 = 바뀐 행 수 */
export const patchUser = (id: string, data: TUpdateUserRequest) =>
	httpClient.patch<number>('users', data, { searchParams: { filter: `id=${id}` } });

/** 관리자 전용. 반환 = 지운 행 수 */
export const deleteUser = (id: string) =>
	httpClient.delete<number>('users', { searchParams: { filter: `id=${id}` } });
