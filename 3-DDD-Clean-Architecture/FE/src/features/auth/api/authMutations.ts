import { postLogin, postRegister } from '@/features/auth/api/authApi';
import session from '@/features/auth/session';
import type { ILoginRequest, IRegisterRequest } from '@/features/auth/types';
import { useMutation } from '@tanstack/react-query';

export const useLogin = () =>
	useMutation({
		mutationFn: async (data: ILoginRequest) => session.start(await postLogin(data)),
		meta: { silent: true },
	});

/** 가입하고 바로 로그인한다 */
export const useRegister = () =>
	useMutation({
		mutationFn: async (data: IRegisterRequest) => {
			await postRegister(data);
			session.start(await postLogin({ email: data.email, password: data.password }));
		},
		meta: { silent: true },
	});
