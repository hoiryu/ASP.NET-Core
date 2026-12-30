import { z } from 'zod';

export const loginSchema = z.object({
	email: z.string().min(1, '이메일을 입력해 주세요'),
	password: z.string().min(1, '비밀번호를 입력해 주세요'),
});

export type TLoginForm = z.infer<typeof loginSchema>;

// 비밀번호 규칙은 BE 의 Identity 설정과 같다
export const registerSchema = z.object({
	name: z.string().trim().min(1, '이름을 입력해 주세요').max(40, '40자까지 쓸 수 있습니다'),
	email: z.email('이메일 형식이 아닙니다'),
	password: z
		.string()
		.min(8, '8자 이상이어야 합니다')
		.regex(/[a-z]/, '영문 소문자를 넣어 주세요')
		.regex(/\d/, '숫자를 넣어 주세요'),
	receiveNewsLetters: z.boolean(),
});

export type TRegisterForm = z.infer<typeof registerSchema>;
