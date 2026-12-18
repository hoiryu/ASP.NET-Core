import { Card, CardContent } from '@/components/ui/card';
import session from '@/features/auth/session';
import useOutboxStore from '@/features/conversations/stores/outboxStore';
import { createFileRoute, Outlet, redirect } from '@tanstack/react-router';
import { useEffect } from 'react';
import { z } from 'zod';

// 로그인 뒤 돌아갈 주소. 다른 사이트로 보내는 데 쓰이지 않도록 이 앱 안의 경로만 받는다
const searchSchema = z.object({
	redirect: z
		.string()
		.regex(/^\/(?![/\\])/)
		.optional()
		.catch(undefined),
});

const Component = () => {
	const { queryClient } = Route.useRouteContext();

	// 로그아웃하면 이 화면으로 온다. 다음 사용자에게 이전 사용자의 데이터가 보이지 않게 비운다
	useEffect(() => {
		queryClient.clear();
		useOutboxStore.getState().clear();
	}, [queryClient]);

	return (
		<main className='bg-muted/40 flex min-h-dvh items-center justify-center p-4'>
			<Card className='w-full max-w-sm'>
				<CardContent className='flex flex-col gap-6'>
					<Outlet />
				</CardContent>
			</Card>
		</main>
	);
};

export const Route = createFileRoute('/_guest')({
	validateSearch: searchSchema,
	beforeLoad: () => {
		if (session.isActive()) throw redirect({ to: '/chats', replace: true });
	},
	component: Component,
});
