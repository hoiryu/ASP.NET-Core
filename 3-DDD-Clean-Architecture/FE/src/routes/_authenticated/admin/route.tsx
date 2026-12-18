import { ROLE_ADMIN } from '@/features/users/consts';
import { createFileRoute, redirect } from '@tanstack/react-router';

// 화면 이동만 막는다. 데이터는 BE 가 역할로 지킨다
export const Route = createFileRoute('/_authenticated/admin')({
	beforeLoad: ({ context }) => {
		if (!context.me.roles.includes(ROLE_ADMIN)) throw redirect({ to: '/chats', replace: true });
	},
});
