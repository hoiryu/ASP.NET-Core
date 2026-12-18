import type { TUserForm } from '@/features/users/schemas';
import { toUpdateRequest } from '@/features/users/utils';
import { expect, it } from 'vitest';

it('toUpdateRequest 는 바뀐 필드만 담는다', () => {
	const values: TUserForm = {
		name: '새 이름',
		email: 'a@mail.com',
		dateOfBirth: '',
		gender: null,
		address: '',
		receiveNewsLetters: false,
	};
	expect(toUpdateRequest(values, { name: true, address: true })).toEqual({
		name: '새 이름',
		address: '',
	});
});
