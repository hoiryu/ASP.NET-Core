import SubmitButton from '@/components/form/SubmitButton';
import SwitchField from '@/components/form/SwitchField';
import TextField from '@/components/form/TextField';
import { FieldError, FieldGroup } from '@/components/ui/field';
import GenderField from '@/features/users/components/GenderField';
import { userSchema, type TUserForm } from '@/features/users/schemas';
import type { IUser, TUpdateUserRequest } from '@/features/users/types';
import { toUpdateRequest, toUserForm } from '@/features/users/utils';
import ApiError from '@/lib/apiError';
import { applyApiError } from '@/lib/formError';
import { zodResolver } from '@hookform/resolvers/zod';
import { useForm } from 'react-hook-form';

interface IProps {
	user: IUser;
	/** 이메일은 관리자만 바꿀 수 있다 */
	canEditEmail?: boolean;
	onSubmit: (data: TUpdateUserRequest) => Promise<unknown>;
}

/** 사용자 정보 수정 (내 프로필, 관리자 화면 공용). 바뀐 필드만 보낸다 */
const UserForm = ({ user, canEditEmail = false, onSubmit }: IProps) => {
	const { control, handleSubmit, setError, formState } = useForm<TUserForm>({
		resolver: zodResolver(userSchema),
		values: toUserForm(user),
	});
	const { dirtyFields, isDirty, isSubmitting, errors } = formState;

	const submit = handleSubmit(async values => {
		if (dirtyFields.dateOfBirth && !values.dateOfBirth) {
			setError('dateOfBirth', { message: '생년월일은 바꿀 수만 있고 지울 수는 없습니다' });
			return;
		}

		try {
			await onSubmit(toUpdateRequest(values, dirtyFields));
		} catch (error) {
			if (error instanceof ApiError && error.status === 409)
				setError('email', { message: '이미 쓰고 있는 이메일입니다' });
			else applyApiError(error, setError, ['name', 'email', 'dateOfBirth', 'address']);
		}
	});

	return (
		<form noValidate onSubmit={submit}>
			<FieldGroup>
				<TextField control={control} name='name' label='이름' />
				<TextField
					control={control}
					name='email'
					label='이메일'
					type='email'
					readOnly={!canEditEmail}
					description={canEditEmail ? undefined : '이메일은 관리자만 바꿀 수 있습니다'}
				/>
				<TextField control={control} name='dateOfBirth' label='생년월일' type='date' />
				<GenderField control={control} />
				<TextField control={control} name='address' label='주소' />
				<SwitchField control={control} name='receiveNewsLetters' label='소식 메일 받기' />
				<FieldError>{errors.root?.message}</FieldError>
				<SubmitButton isPending={isSubmitting} disabled={!isDirty}>
					저장
				</SubmitButton>
			</FieldGroup>
		</form>
	);
};

export default UserForm;
