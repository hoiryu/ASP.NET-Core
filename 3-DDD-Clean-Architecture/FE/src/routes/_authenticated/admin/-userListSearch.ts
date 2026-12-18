import { GENDERS } from '@/features/users/consts';
import type { IListRequest } from '@/types/api';
import { ConditionalOperator, GridifyQueryBuilder } from 'gridify-client';
import { z } from 'zod';

export const USER_LIST_PAGE_SIZE = 20;

/** 사용자 목록의 URL search. 잘못된 값은 기본값으로 바꾼다 */
export const userListSearchSchema = z.object({
	page: z.int().min(1).default(1).catch(1),
	keyword: z.string().optional().catch(undefined),
	gender: z.enum(GENDERS).optional().catch(undefined),
	sortBy: z.enum(['name', 'email', 'gender', 'dateOfBirth']).optional().catch(undefined),
	desc: z.boolean().optional().catch(undefined),
});

export type TUserListSearch = z.infer<typeof userListSearchSchema>;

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
