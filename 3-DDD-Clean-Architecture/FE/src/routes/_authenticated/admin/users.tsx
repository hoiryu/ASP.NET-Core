import { useMe, userListOptions } from '@/features/users/api/userQueries';
import UserDeleteDialog from '@/features/users/components/UserDeleteDialog';
import UserEditDialog from '@/features/users/components/UserEditDialog';
import UserListFilter from '@/features/users/components/UserListFilter';
import UserTable from '@/features/users/components/UserTable';
import type { IUser } from '@/features/users/types';
import {
	toUserListRequest,
	USER_LIST_PAGE_SIZE,
	userListSearchSchema,
	type TUserListSearch,
} from '@/routes/_authenticated/admin/-userListSearch';
import { useQuery } from '@tanstack/react-query';
import { createFileRoute } from '@tanstack/react-router';
import type { PaginationState, SortingState, Updater } from '@tanstack/react-table';
import { noop } from 'es-toolkit';
import { useCallback, useState } from 'react';

const EMPTY_USERS: IUser[] = [];

const resolve = <T,>(updater: Updater<T>, current: T) =>
	updater instanceof Function ? updater(current) : updater;

const Component = () => {
	const me = useMe();
	const search = Route.useSearch();
	const navigate = Route.useNavigate();
	const { data, isFetching } = useQuery(userListOptions(toUserListRequest(search)));

	const [editing, setEditing] = useState<IUser | null>(null);
	const [deleting, setDeleting] = useState<IUser | null>(null);

	// 조건이 바뀌면 첫 페이지로 간다
	const updateSearch = (patch: Partial<TUserListSearch>) =>
		void navigate({ search: prev => ({ ...prev, page: 1, ...patch }), replace: true });

	// 새로 열거나 뒤로 왔을 때 같은 검색어로 불려도 페이지를 유지한다
	const onKeywordChange = useCallback(
		(keyword?: string) =>
			void navigate({
				search: prev => (prev.keyword === keyword ? prev : { ...prev, page: 1, keyword }),
				replace: true,
			}),
		[navigate],
	);

	const pagination: PaginationState = {
		pageIndex: search.page - 1,
		pageSize: USER_LIST_PAGE_SIZE,
	};
	const sorting: SortingState = search.sortBy
		? [{ id: search.sortBy, desc: search.desc ?? false }]
		: [];

	return (
		<div className='flex h-full flex-col gap-4 p-4 md:p-6'>
			<h1 className='text-xl font-semibold'>사용자 관리</h1>

			<UserListFilter
				defaultKeyword={search.keyword}
				gender={search.gender}
				onKeywordChange={onKeywordChange}
				onGenderChange={gender => updateSearch({ gender })}
			/>

			<UserTable
				myId={me.id}
				data={data?.data ?? EMPTY_USERS}
				rowCount={data?.count ?? 0}
				isFetching={isFetching}
				pagination={pagination}
				onPaginationChange={updater =>
					updateSearch({ page: resolve(updater, pagination).pageIndex + 1 })
				}
				sorting={sorting}
				onSortingChange={updater => {
					const [sort] = resolve(updater, sorting);
					updateSearch({
						sortBy: sort?.id as TUserListSearch['sortBy'],
						desc: sort?.desc || undefined,
					});
				}}
				onEdit={setEditing}
				onDelete={setDeleting}
			/>

			{editing && <UserEditDialog user={editing} onClose={() => setEditing(null)} />}
			{deleting && <UserDeleteDialog user={deleting} onClose={() => setDeleting(null)} />}
		</div>
	);
};

export const Route = createFileRoute('/_authenticated/admin/users')({
	validateSearch: userListSearchSchema,
	loaderDeps: ({ search }) => search,
	// 미리 조회만 시작한다. 조건을 바꿀 때 이전 표를 보여주며 기다리도록 이동을 막지 않는다
	loader: ({ context, deps }) => {
		void context.queryClient.query(userListOptions(toUserListRequest(deps))).catch(noop);
	},
	component: Component,
});
