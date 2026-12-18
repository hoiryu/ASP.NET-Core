import {
	toUserListRequest,
	userListSearchSchema,
} from '@/routes/_authenticated/admin/-userListSearch';
import { describe, expect, it } from 'vitest';

it('잘못된 URL 값은 기본값으로 바꾼다', () => {
	expect(userListSearchSchema.parse({ page: 0, gender: 'x', sortBy: 'address' })).toMatchObject({
		page: 1,
		gender: undefined,
		sortBy: undefined,
	});
});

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
