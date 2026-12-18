import InitialAvatar from '@/components/InitialAvatar';
import { InputGroup, InputGroupAddon, InputGroupInput } from '@/components/ui/input-group';
import { Spinner } from '@/components/ui/spinner';
import { userSearchOptions } from '@/features/users/api/userQueries';
import { USER_NAME_MAX_LENGTH } from '@/features/users/consts';
import type { IUserSummary } from '@/features/users/types';
import useDebouncedValue from '@/hooks/useDebouncedValue';
import { useQuery } from '@tanstack/react-query';
import { SearchIcon } from 'lucide-react';
import { useState } from 'react';

interface IProps {
	disabled?: boolean;
	onSelect: (user: IUserSummary) => void;
}

/** 이름으로 다른 사용자를 찾아 한 명을 고른다 */
const UserSearch = ({ disabled, onSelect }: IProps) => {
	const [input, setInput] = useState('');
	const keyword = useDebouncedValue(input.trim());
	const { data: users, isFetching } = useQuery(userSearchOptions(keyword));

	const isEmpty = keyword !== '' && !isFetching && users?.length === 0;

	return (
		<div className='flex flex-col gap-3'>
			<InputGroup>
				<InputGroupAddon>{isFetching ? <Spinner /> : <SearchIcon />}</InputGroupAddon>
				<InputGroupInput
					autoFocus
					aria-label='이름으로 찾기'
					placeholder='이름으로 찾기'
					maxLength={USER_NAME_MAX_LENGTH}
					value={input}
					onChange={e => setInput(e.target.value)}
				/>
			</InputGroup>

			<ul className='h-72 overflow-y-auto' aria-busy={isFetching}>
				{keyword !== '' &&
					users?.map(user => (
						<li key={user.id}>
							<button
								type='button'
								disabled={disabled}
								className='hover:bg-accent focus-visible:bg-accent flex w-full items-center gap-3 rounded-lg p-2 text-left focus-visible:outline-none disabled:opacity-50'
								onClick={() => onSelect(user)}
							>
								<InitialAvatar name={user.name} />
								<span className='truncate'>{user.name}</span>
							</button>
						</li>
					))}
				{isEmpty && (
					<li className='text-muted-foreground py-10 text-center text-sm'>
						찾는 사용자가 없습니다
					</li>
				)}
			</ul>
		</div>
	);
};

export default UserSearch;
