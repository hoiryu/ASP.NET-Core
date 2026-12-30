import { httpClient } from '@/network/httpClient';
import BaseRepository from '@/repositories/baseRepository';
import type { IUser, TUpdateMeRequest, TUpdateUserRequest } from '@/types/user';

/** 물려받은 목록·수정·삭제는 관리자 전용 */
export default class UserRepository extends BaseRepository<IUser, TUpdateUserRequest> {
	constructor() {
		super('users');
	}

	public getMe = (signal?: AbortSignal) => httpClient.get<IUser>(`${this.path}/me`, { signal });

	public patchMe = (data: TUpdateMeRequest) => httpClient.patch<IUser>(`${this.path}/me`, data);
}

export const userRepository = new UserRepository();
