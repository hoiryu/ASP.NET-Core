import RegisterForm from '@/features/auth/components/RegisterForm';
import { createFileRoute, Link, useRouter } from '@tanstack/react-router';

const Component = () => {
	const router = useRouter();
	const search = Route.useSearch();

	return (
		<>
			<h1 className='text-center text-xl font-semibold'>가입</h1>
			<RegisterForm onSuccess={() => router.history.push(search.redirect ?? '/')} />
			<p className='text-muted-foreground text-center text-sm'>
				이미 계정이 있나요?{' '}
				<Link to='/login' search={search} className='text-foreground underline'>
					로그인
				</Link>
			</p>
		</>
	);
};

export const Route = createFileRoute('/(unauthenticated)/register/')({
	component: Component,
});
