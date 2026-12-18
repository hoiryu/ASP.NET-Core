import { conversationListOptions } from '@/features/conversations/api/conversationQueries';
import ConversationList from '@/features/conversations/components/ConversationList';
import NewChatDialog from '@/routes/_authenticated/chats/-components/NewChatDialog';
import { createFileRoute, Outlet, useParams } from '@tanstack/react-router';
import { cn } from 'cn';

const Component = () => {
	const isRoomOpen = useParams({ strict: false }).conversationId !== undefined;

	// 좁은 화면에서는 목록과 대화방 중 하나만 보여준다
	return (
		<div className='flex h-full'>
			<aside
				className={cn('w-full flex-col border-r md:flex md:w-80 md:shrink-0', {
					hidden: isRoomOpen,
					flex: !isRoomOpen,
				})}
			>
				<header className='flex h-14 shrink-0 items-center justify-between border-b px-4'>
					<h1 className='font-semibold'>대화</h1>
					<NewChatDialog />
				</header>
				<div className='min-h-0 flex-1 overflow-y-auto'>
					<ConversationList />
				</div>
			</aside>
			<div className={cn('min-w-0 flex-1 md:block', { hidden: !isRoomOpen })}>
				<Outlet />
			</div>
		</div>
	);
};

export const Route = createFileRoute('/_authenticated/chats')({
	loader: ({ context }) =>
		context.queryClient.infiniteQuery({ ...conversationListOptions(), staleTime: 'static' }),
	component: Component,
});
