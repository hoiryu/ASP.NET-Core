import SubmitButton from '@/components/form/SubmitButton';
import SwitchField from '@/components/form/SwitchField';
import TextField from '@/components/form/TextField';
import { FieldError, FieldGroup } from '@/components/ui/Field';
import { registerSchema, type TRegisterForm } from '@/features/auth/schemas';
import ApiError from '@/network/apiError';
import { authService } from '@/services/authService';
import { applyApiError } from '@/utils/formError';
import { zodResolver } from '@hookform/resolvers/zod';
import { useMutation } from '@tanstack/react-query';
import { useForm } from 'react-hook-form';

const RegisterForm = ({ onSuccess }: { onSuccess: () => void }) => {
	const { mutate, isPending } = useMutation(authService.registerOptions());
	const { control, handleSubmit, setError, formState } = useForm<TRegisterForm>({
		resolver: zodResolver(registerSchema),
		defaultValues: { name: '', email: '', password: '', receiveNewsLetters: false },
	});

	const onSubmit = handleSubmit(values =>
		mutate(values, {
			onSuccess,
			onError: error => {
				if (error instanceof ApiError && error.status === 409)
					setError('email', { message: '이미 가입한 이메일입니다' });
				else applyApiError(error, setError, ['name', 'email', 'password']);
			},
		}),
	);

	return (
		<form noValidate onSubmit={onSubmit}>
			<FieldGroup>
				<TextField
					control={control}
					name='name'
					label='이름'
					autoComplete='name'
					autoFocus
				/>
				<TextField
					control={control}
					name='email'
					label='이메일'
					type='email'
					autoComplete='username'
				/>
				<TextField
					control={control}
					name='password'
					label='비밀번호'
					description='8자 이상, 영문 소문자와 숫자 포함'
					type='password'
					autoComplete='new-password'
				/>
				<SwitchField control={control} name='receiveNewsLetters' label='소식 메일 받기' />
				<FieldError>{formState.errors.root?.message}</FieldError>
				<SubmitButton isPending={isPending}>가입하기</SubmitButton>
			</FieldGroup>
		</form>
	);
};

export default RegisterForm;
