import SubmitButton from '@/components/form/SubmitButton';
import TextField from '@/components/form/TextField';
import { FieldError, FieldGroup } from '@/components/ui/Field';
import { loginSchema, type TLoginForm } from '@/features/auth/schemas';
import ApiError from '@/network/apiError';
import { authService } from '@/services/authService';
import { zodResolver } from '@hookform/resolvers/zod';
import { useMutation } from '@tanstack/react-query';
import { useForm } from 'react-hook-form';

const LoginForm = ({ onSuccess }: { onSuccess: () => void }) => {
	const { mutate, isPending, error } = useMutation(authService.loginOptions());
	const { control, handleSubmit } = useForm<TLoginForm>({
		resolver: zodResolver(loginSchema),
		defaultValues: { email: '', password: '' },
	});

	// 어느 쪽이 틀렸는지는 서버도 알려주지 않는다
	const message =
		error instanceof ApiError && error.status === 401
			? '이메일 또는 비밀번호가 맞지 않습니다'
			: error?.message;

	return (
		<form noValidate onSubmit={handleSubmit(values => mutate(values, { onSuccess }))}>
			<FieldGroup>
				<TextField
					control={control}
					name='email'
					label='이메일'
					type='email'
					autoComplete='username'
					autoFocus
				/>
				<TextField
					control={control}
					name='password'
					label='비밀번호'
					type='password'
					autoComplete='current-password'
				/>
				<FieldError>{message}</FieldError>
				<SubmitButton isPending={isPending}>로그인</SubmitButton>
			</FieldGroup>
		</form>
	);
};

export default LoginForm;
