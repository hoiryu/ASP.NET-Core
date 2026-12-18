import type { TUserForm } from '@/features/users/schemas';
import { toUpdateRequest, toUserListRequest } from '@/features/users/utils';
import { describe, expect, it } from 'vitest';

describe('toUserListRequest', () => {
	it('조건이 없으면 페이지만 보낸다', () => {
		expect(toUserListRequest({ page: 2 })).toEqual({ page: 2, pageSize: 20 });
	});

	it('검색어는 이름·이메일에서 찾고 성별과 함께 건다', () => {
		const request = toUserListRequest({
			page: 1,
			keyword: 'kim',
			gender: 'Male',
			sortBy: 'name',
			desc: true,
		});
		expect(request.filter).toBe('(name=*kim|email=*kim),gender=Male');
		expect(request.orderBy).toBe('name desc');
	});

	it('Gridify 연산자로 쓰이는 문자는 이스케이프한다', () => {
		expect(toUserListRequest({ page: 1, keyword: 'a,b|(c)' }).filter).toBe(
			String.raw`(name=*a\,b\|\(c\)|email=*a\,b\|\(c\))`,
		);
	});
});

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
