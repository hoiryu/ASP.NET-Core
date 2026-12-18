import { InputGroup, InputGroupAddon, InputGroupInput } from '@/components/ui/input-group';
import {
	Select,
	SelectContent,
	SelectItem,
	SelectTrigger,
	SelectValue,
} from '@/components/ui/select';
import { GENDER_LABELS, GENDERS } from '@/features/users/consts';
import type { TGender } from '@/features/users/types';
import useDebouncedValue from '@/hooks/useDebouncedValue';
import { SearchIcon } from 'lucide-react';
import { useEffect, useState } from 'react';

interface IProps {
	/** 첫 값으로만 쓴다. 이후에는 입력란이 값을 가진다 */
	defaultKeyword?: string;
	gender?: TGender;
	/** 입력을 멈추면 부른다. 같은 값으로 다시 부를 수 있다 */
	onKeywordChange: (keyword?: string) => void;
	onGenderChange: (gender?: TGender) => void;
}

const ALL_GENDERS = 'all';
const GENDER_ITEMS = { [ALL_GENDERS]: '전체 성별', ...GENDER_LABELS };

const UserListFilter = ({
	defaultKeyword = '',
	gender,
	onKeywordChange,
	onGenderChange,
}: IProps) => {
	const [input, setInput] = useState(defaultKeyword);
	const keyword = useDebouncedValue(input.trim()) || undefined;

	useEffect(() => onKeywordChange(keyword), [keyword, onKeywordChange]);

	return (
		<div className='flex gap-2'>
			<InputGroup className='max-w-xs'>
				<InputGroupAddon>
					<SearchIcon />
				</InputGroupAddon>
				<InputGroupInput
					aria-label='이름 또는 이메일로 찾기'
					placeholder='이름 또는 이메일'
					value={input}
					onChange={e => setInput(e.target.value)}
				/>
			</InputGroup>
			<Select
				items={GENDER_ITEMS}
				value={gender ?? ALL_GENDERS}
				onValueChange={value => onGenderChange(GENDERS.find(item => item === value))}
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
	);
};

export default UserListFilter;
