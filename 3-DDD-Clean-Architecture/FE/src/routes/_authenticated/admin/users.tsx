import { InputGroup, InputGroupAddon, InputGroupInput } from '@/components/ui/input-group';
import {
	Select,
	SelectContent,
	SelectItem,
	SelectTrigger,
	SelectValue,
} from '@/components/ui/select';
import { useMe, userListOptions } from '@/features/users/api/userQueries';
import UserDeleteDialog from '@/features/users/components/UserDeleteDialog';
import UserEditDialog from '@/features/users/components/UserEditDialog';
import UserTable from '@/features/users/components/UserTable';
import { GENDER_LABELS, GENDERS, USER_LIST_PAGE_SIZE } from '@/features/users/consts';
import { userListSearchSchema, type TUserListSearch } from '@/features/users/schemas';
import type { IUser } from '@/features/users/types';
import { toUserListRequest } from '@/features/users/utils';
import useDebouncedValue from '@/hooks/useDebouncedValue';
import { useQuery } from '@tanstack/react-query';
import { createFileRoute } from '@tanstack/react-router';
import type { PaginationState, SortingState, Updater } from '@tanstack/react-table';
import { noop } from 'es-toolkit';
import { SearchIcon } from 'lucide-react';
import { useEffect, useState } from 'react';

const ALL_GENDERS = 'all';
const GENDER_ITEMS = { [ALL_GENDERS]: '전체 성별', ...GENDER_LABELS };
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

	const [keywordInput, setKeywordInput] = useState(search.keyword ?? '');
	const keyword = useDebouncedValue(keywordInput.trim()) || undefined;
	useEffect(() => {
		void navigate({
			search: prev => (prev.keyword === keyword ? prev : { ...prev, page: 1, keyword }),
			replace: true,
		});
	}, [keyword, navigate]);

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

			<div className='flex gap-2'>
				<InputGroup className='max-w-xs'>
					<InputGroupAddon>
						<SearchIcon />
					</InputGroupAddon>
					<InputGroupInput
						aria-label='이름 또는 이메일로 찾기'
						placeholder='이름 또는 이메일'
						value={keywordInput}
						onChange={e => setKeywordInput(e.target.value)}
					/>
				</InputGroup>
				<Select
					items={GENDER_ITEMS}
					value={search.gender ?? ALL_GENDERS}
					onValueChange={value =>
						updateSearch({ gender: GENDERS.find(gender => gender === value) })
					}
				>
					<SelectTrigger aria-label='성별'>
						<SelectValue />
					</SelectTrigger>
					<SelectContent>
						{Object.entries(GENDER_ITEMS).map(([value, label]) => (
							<SelectItem key={value} value={value}>
								{label}
							</SelectItem>
						))}
					</SelectContent>
				</Select>
			</div>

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
