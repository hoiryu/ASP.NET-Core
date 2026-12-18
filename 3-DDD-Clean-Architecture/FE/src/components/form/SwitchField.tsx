import { Field, FieldLabel } from '@/components/ui/field';
import { Switch } from '@/components/ui/switch';
import { useController, type Control, type FieldPath, type FieldValues } from 'react-hook-form';

interface IProps<T extends FieldValues> {
	control: Control<T>;
	name: FieldPath<T>;
	label: string;
}

const SwitchField = <T extends FieldValues>({ control, name, label }: IProps<T>) => {
	const { field } = useController({ control, name });

	return (
		<Field orientation='horizontal'>
			<FieldLabel htmlFor={name}>{label}</FieldLabel>
			<Switch id={name} checked={field.value} onCheckedChange={field.onChange} />
		</Field>
	);
};

export default SwitchField;
