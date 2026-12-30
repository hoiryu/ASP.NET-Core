import ApiError from '@/network/apiError';
import { sessionService } from '@/services/sessionService';
import { userService } from '@/services/userService';
import useTokenStore from '@/stores/tokenStore';
import { createFileRoute, Outlet, redirect } from '@tanstack/react-router';
import { useEffect } from 'react';

const Component = () => {
	const navigate = Route.useNavigate();
	const isLoggedIn = useTokenStore(state => state.tokens !== null);

	// 로그아웃, 세션 만료, 다른 탭의 로그아웃이 모두 여기로 온다
	useEffect(() => {
		if (!isLoggedIn) void navigate({ to: '/login', replace: true });
	}, [isLoggedIn, navigate]);

	return <Outlet />;
};

export const Route = createFileRoute('/(authenticated)')({
	// 로그인하지 않았으면 로그인 화면으로. me 는 하위 라우트의 가드도 쓴다
	beforeLoad: async ({ context, location }) => {
		const toLogin = redirect({ to: '/login', search: { redirect: location.href } });
		if (!sessionService.isActive()) throw toLogin;

		try {
			const me = await context.queryClient.query({
				...userService.meOptions(),
				staleTime: 'static',
			});
			return { me };
		} catch (error) {
			throw error instanceof ApiError && error.status === 401 ? toLogin : error;
		}
	},
	component: Component,
});
