import LoginForm from '@/features/auth/components/LoginForm';
import { createFileRoute, Link, useRouter } from '@tanstack/react-router';

const Component = () => {
	const router = useRouter();
	const search = Route.useSearch();

	return (
		<>
			<h1 className='text-center text-xl font-semibold'>로그인</h1>
			<LoginForm onSuccess={() => router.history.push(search.redirect ?? '/')} />
			<p className='text-muted-foreground text-center text-sm'>
				처음이신가요?{' '}
				<Link to='/register' search={search} className='text-foreground underline'>
					가입하기
				</Link>
			</p>
		</>
	);
};

export const Route = createFileRoute('/(unauthenticated)/login/')({
	component: Component,
});
