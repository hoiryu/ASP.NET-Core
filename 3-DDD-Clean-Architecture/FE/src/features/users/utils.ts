import { USER_LIST_PAGE_SIZE } from '@/features/users/consts';
import type { TUserForm, TUserListSearch } from '@/features/users/schemas';
import type { IUser, TUpdateUserRequest } from '@/features/users/types';
import { formatDate } from '@/lib/date';
import type { IListRequest } from '@/types/api';
import { ConditionalOperator, GridifyQueryBuilder } from 'gridify-client';

export const toUserForm = (user: IUser): TUserForm => ({
	name: user.name,
	email: user.email,
	dateOfBirth: formatDate(user.dateOfBirth),
	gender: user.gender,
	address: user.address ?? '',
	receiveNewsLetters: user.receiveNewsLetters,
});

/** 바뀐 필드만 담는다 (BE 는 보내지 않은 필드를 그대로 둔다) */
export const toUpdateRequest = (
	values: TUserForm,
	dirtyFields: Partial<Record<keyof TUserForm, unknown>>,
): TUpdateUserRequest =>
	Object.fromEntries(
		Object.entries(values).filter(([field]) => dirtyFields[field as keyof TUserForm]),
	);

/** URL search → Gridify 쿼리 */
export const toUserListRequest = (search: TUserListSearch): IListRequest => {
	const { page, keyword, gender, sortBy, desc } = search;
	const builder = new GridifyQueryBuilder().setPage(page).setPageSize(USER_LIST_PAGE_SIZE);

	if (keyword)
		builder
			.startGroup()
			.addCondition('name', ConditionalOperator.Contains, keyword)
			.or()
			.addCondition('email', ConditionalOperator.Contains, keyword)
			.endGroup();
	if (gender) {
		if (keyword) builder.and();
		builder.addCondition('gender', ConditionalOperator.Equal, gender);
	}
	if (sortBy) builder.addOrderBy(sortBy, desc);

	// 빈 값은 빼서 쿼리스트링과 queryKey 에 넣지 않는다
	const { filter, orderBy, ...paging } = builder.build();
	return { ...paging, ...(filter && { filter }), ...(orderBy && { orderBy }) };
};
