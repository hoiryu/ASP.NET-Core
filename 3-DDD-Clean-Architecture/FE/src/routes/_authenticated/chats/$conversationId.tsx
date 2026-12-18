import { buttonVariants } from '@/components/ui/button';
import { messagesOptions } from '@/features/conversations/api/conversationQueries';
import ChatRoom from '@/features/conversations/components/ChatRoom';
import { useMe } from '@/features/users/api/userQueries';
import ApiError from '@/lib/apiError';
import { createFileRoute, Link, notFound } from '@tanstack/react-router';
import { cn } from 'cn';
import { ArrowLeftIcon } from 'lucide-react';

const Component = () => {
	const { conversationId } = Route.useParams();
	const me = useMe();

	return (
		<ChatRoom
			key={conversationId}
			conversationId={conversationId}
			myId={me.id}
			leading={
				<Link
					to='/chats'
					aria-label='대화 목록으로'
					className={cn(buttonVariants({ variant: 'ghost', size: 'icon' }), 'md:hidden')}
				>
					<ArrowLeftIcon />
				</Link>
			}
		/>
	);
};

export const Route = createFileRoute('/_authenticated/chats/$conversationId')({
	loader: async ({ context, params }) => {
		try {
			await context.queryClient.query({
				...messagesOptions(params.conversationId),
				staleTime: 'static',
			});
		} catch (error) {
			// 없는 대화방과 참여하지 않은 대화방은 서버가 똑같이 404 로 답한다
			throw error instanceof ApiError && error.status === 404 ? notFound() : error;
		}
	},
	component: Component,
});
