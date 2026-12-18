import DataTable from '@/components/DataTable';
import { Badge } from '@/components/ui/badge';
import { Button } from '@/components/ui/button';
import { GENDER_LABELS } from '@/features/users/consts';
import type { IUser } from '@/features/users/types';
import { formatDate } from '@/lib/date';
import type { TServerTableFeatures } from '@/lib/table';
import { createColumnHelper } from '@tanstack/react-table';
import { PencilIcon, Trash2Icon } from 'lucide-react';
import { useMemo, type ComponentProps } from 'react';

interface IProps extends Omit<
	ComponentProps<typeof DataTable<IUser>>,
	'columns' | 'getRowId' | 'emptyText'
> {
	/** 본인은 삭제할 수 없게 막는다 */
	myId: string;
	onEdit: (user: IUser) => void;
	onDelete: (user: IUser) => void;
}

const helper = createColumnHelper<TServerTableFeatures, IUser>();

// 컬럼 id = Gridify 정렬 필드명
const dataColumns = [
	helper.accessor('name', { header: '이름' }),
	helper.accessor('email', { header: '이메일' }),
	helper.accessor('gender', {
		header: '성별',
		cell: ({ getValue }) => {
			const gender = getValue();
			return gender && GENDER_LABELS[gender];
		},
	}),
	helper.accessor('dateOfBirth', {
		header: '생년월일',
		cell: ({ getValue }) => formatDate(getValue()),
	}),
	helper.accessor('address', { header: '주소', enableSorting: false }),
	helper.accessor('roles', {
		header: '역할',
		enableSorting: false,
		cell: ({ getValue }) => getValue().map(role => <Badge key={role}>{role}</Badge>),
	}),
];

const UserTable = ({ myId, onEdit, onDelete, ...tableProps }: IProps) => {
	// 표가 columns 의 참조로 다시 계산할지 정하므로 직접 memo 한다
	const columns = useMemo(
		() =>
			helper.columns([
				...dataColumns,
				helper.display({
					id: 'actions',
					header: '',
					cell: ({ row: { original: user } }) => (
						<div className='flex justify-end gap-1'>
							<Button
								variant='ghost'
								size='icon'
								aria-label={`${user.name} 수정`}
								onClick={() => onEdit(user)}
							>
								<PencilIcon />
							</Button>
							<Button
								variant='ghost'
								size='icon'
								aria-label={`${user.name} 삭제`}
								disabled={user.id === myId}
								onClick={() => onDelete(user)}
							>
								<Trash2Icon />
							</Button>
						</div>
					),
				}),
			]),
		[myId, onEdit, onDelete],
	);

	return (
		<DataTable
			columns={columns}
			getRowId={user => user.id}
			emptyText='조건에 맞는 사용자가 없습니다'
			{...tableProps}
		/>
	);
};

export default UserTable;
