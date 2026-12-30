import { Button } from '@/components/ui/Button';
import { sessionService } from '@/services/sessionService';
import { userService } from '@/services/userService';
import { useSuspenseQuery } from '@tanstack/react-query';
import { createFileRoute } from '@tanstack/react-router';

// 임시 첫 화면. 메뉴와 화면을 만들면 바꾼다
const Component = () => {
	const { data: me } = useSuspenseQuery(userService.meOptions());

	return (
		<main className='flex flex-col items-start gap-4 p-6'>
			<h1 className='text-xl font-semibold'>{me.name}님, 안녕하세요</h1>
			<p className='text-muted-foreground text-sm'>{me.email}</p>
			<Button variant='outline' onClick={sessionService.logout}>
				로그아웃
			</Button>
		</main>
	);
};

export const Route = createFileRoute('/(authenticated)/')({
	component: Component,
});
