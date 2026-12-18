import session from '@/features/auth/session';
import useTokenStore from '@/features/auth/stores/tokenStore';
import ConnectionNotice from '@/features/conversations/components/ConnectionNotice';
import useChatHub from '@/features/conversations/hooks/useChatHub';
import { meOptions, useMe } from '@/features/users/api/userQueries';
import ApiError from '@/lib/apiError';
import AppNavigation from '@/routes/_authenticated/-components/AppNavigation';
import { createFileRoute, Outlet, redirect } from '@tanstack/react-router';
import { useEffect } from 'react';

const Component = () => {
	const me = useMe();
	const navigate = Route.useNavigate();
	const isLoggedIn = useTokenStore(state => state.tokens !== null);

	useChatHub(me.id);

	// 로그아웃, 세션 만료, 다른 탭의 로그아웃이 모두 여기로 온다
	useEffect(() => {
		if (!isLoggedIn) void navigate({ to: '/login', replace: true });
	}, [isLoggedIn, navigate]);

	return (
		<div className='flex h-dvh flex-col-reverse md:flex-row'>
			<AppNavigation />
			<main className='flex min-h-0 min-w-0 flex-1 flex-col'>
				<ConnectionNotice />
				<div className='min-h-0 flex-1'>
					<Outlet />
				</div>
			</main>
		</div>
	);
};

export const Route = createFileRoute('/_authenticated')({
	// 로그인하지 않았으면 로그인 화면으로. me 는 하위 라우트의 가드도 쓴다
	beforeLoad: async ({ context, location }) => {
		const toLogin = redirect({ to: '/login', search: { redirect: location.href } });
		if (!session.isActive()) throw toLogin;

		try {
			const me = await context.queryClient.query({ ...meOptions(), staleTime: 'static' });
			return { me };
		} catch (error) {
			throw error instanceof ApiError && error.status === 401 ? toLogin : error;
		}
	},
	component: Component,
});
