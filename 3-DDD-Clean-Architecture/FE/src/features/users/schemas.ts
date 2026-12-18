import { GENDERS, USER_ADDRESS_MAX_LENGTH, USER_NAME_MAX_LENGTH } from '@/features/users/consts';
import { isFutureDate } from '@/lib/date';
import { z } from 'zod';

export const userSchema = z.object({
	name: z
		.string()
		.trim()
		.min(1, '이름을 입력해 주세요')
		.max(USER_NAME_MAX_LENGTH, `${USER_NAME_MAX_LENGTH}자까지 쓸 수 있습니다`),
	email: z.email('이메일 형식이 아닙니다'),
	// 빈 문자열 = 입력 안 함 (<input type="date"> 의 값)
	dateOfBirth: z.string().refine(v => !v || !isFutureDate(v), '미래 날짜는 쓸 수 없습니다'),
	gender: z.enum(GENDERS).nullable(),
	address: z
		.string()
		.trim()
		.max(USER_ADDRESS_MAX_LENGTH, `${USER_ADDRESS_MAX_LENGTH}자까지 쓸 수 있습니다`),
	receiveNewsLetters: z.boolean(),
});

export type TUserForm = z.infer<typeof userSchema>;
