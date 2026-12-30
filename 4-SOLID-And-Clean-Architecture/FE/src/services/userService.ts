import type UserRepository from '@/repositories/userRepository';
import { userRepository } from '@/repositories/userRepository';
import BaseService from '@/services/baseService';
import type { IUser, TUpdateMeRequest, TUpdateUserRequest } from '@/types/user';
import { mutationOptions, queryOptions } from '@tanstack/react-query';

export default class UserService extends BaseService<IUser, TUpdateUserRequest> {
	constructor(private readonly userRepository: UserRepository) {
		super('users', userRepository);
	}

	/** 로그인한 사용자. 로그아웃하거나 수정할 때까지 다시 조회하지 않는다 */
	public meOptions = () =>
		queryOptions({
			queryKey: [this.key, 'me'],
			queryFn: ({ signal }) => this.userRepository.getMe(signal),
			staleTime: Infinity,
			gcTime: Infinity,
			meta: { silent: true },
		});

	/** 오류는 폼이 표시한다 */
	public updateMeOptions = () =>
		mutationOptions({
			mutationFn: (data: TUpdateMeRequest) => this.userRepository.patchMe(data),
			onSuccess: (me, _variables, _result, { client }) =>
				client.setQueryData(this.meOptions().queryKey, me),
			meta: { silent: true },
		});
}

export const userService = new UserService(userRepository);
