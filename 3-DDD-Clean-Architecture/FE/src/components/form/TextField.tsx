import { Field, FieldDescription, FieldError, FieldLabel } from '@/components/ui/field';
import { Input } from '@/components/ui/input';
import type { ComponentProps } from 'react';
import { useController, type Control, type FieldPath, type FieldValues } from 'react-hook-form';

interface IProps<T extends FieldValues> extends Pick<
	ComponentProps<typeof Input>,
	'type' | 'placeholder' | 'autoComplete' | 'autoFocus' | 'maxLength' | 'readOnly'
> {
	control: Control<T>;
	name: FieldPath<T>;
	label: string;
	description?: string;
}

const TextField = <T extends FieldValues>({
	control,
	name,
	label,
	description,
	...inputProps
}: IProps<T>) => {
	const { field, fieldState } = useController({ control, name });

	return (
		<Field data-invalid={fieldState.invalid}>
			<FieldLabel htmlFor={name}>{label}</FieldLabel>
			<Input id={name} aria-invalid={fieldState.invalid} {...inputProps} {...field} />
			{description && <FieldDescription>{description}</FieldDescription>}
			<FieldError errors={[fieldState.error]} />
		</Field>
	);
};

export default TextField;
