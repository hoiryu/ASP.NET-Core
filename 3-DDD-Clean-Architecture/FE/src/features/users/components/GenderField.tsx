import { Field, FieldLabel } from '@/components/ui/field';
import {
	Select,
	SelectContent,
	SelectItem,
	SelectTrigger,
	SelectValue,
} from '@/components/ui/select';
import { GENDER_LABELS, GENDERS } from '@/features/users/consts';
import type { TUserForm } from '@/features/users/schemas';
import { useController, type Control } from 'react-hook-form';

const GenderField = ({ control }: { control: Control<TUserForm> }) => {
	const { field } = useController({ control, name: 'gender' });

	return (
		<Field>
			<FieldLabel htmlFor='gender'>성별</FieldLabel>
			<Select items={GENDER_LABELS} value={field.value} onValueChange={field.onChange}>
				<SelectTrigger id='gender'>
					<SelectValue placeholder='선택 안 함' />
				</SelectTrigger>
				<SelectContent>
					{GENDERS.map(gender => (
						<SelectItem key={gender} value={gender}>
							{GENDER_LABELS[gender]}
						</SelectItem>
					))}
				</SelectContent>
			</Select>
		</Field>
	);
};

export default GenderField;
