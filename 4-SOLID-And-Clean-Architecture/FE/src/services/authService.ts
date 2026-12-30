import type AuthRepository from '@/repositories/authRepository';
import { authRepository } from '@/repositories/authRepository';
import type SessionService from '@/services/sessionService';
import { sessionService } from '@/services/sessionService';
import type { ILoginRequest, IRegisterRequest } from '@/types/auth';
import { mutationOptions } from '@tanstack/react-query';

/** 오류는 모두 폼이 표시한다 */
export default class AuthService {
	constructor(
		private readonly authRepository: AuthRepository,
		private readonly sessionService: SessionService,
	) {}

	public loginOptions = () =>
		mutationOptions({
			mutationFn: (data: ILoginRequest) => this.login(data),
			meta: { silent: true },
		});

	/** 가입하고 바로 로그인한다 */
	public registerOptions = () =>
		mutationOptions({
			mutationFn: async (data: IRegisterRequest) => {
				await this.authRepository.register(data);
				await this.login({ email: data.email, password: data.password });
			},
			meta: { silent: true },
		});

	private login = async (data: ILoginRequest) =>
		this.sessionService.start(await this.authRepository.login(data));
}

export const authService = new AuthService(authRepository, sessionService);
