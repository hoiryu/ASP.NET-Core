import {
	Empty,
	EmptyDescription,
	EmptyHeader,
	EmptyMedia,
	EmptyTitle,
} from '@/components/ui/empty';
import { createFileRoute } from '@tanstack/react-router';
import { MessagesSquareIcon } from 'lucide-react';

const Component = () => (
	<Empty className='h-full'>
		<EmptyHeader>
			<EmptyMedia variant='icon'>
				<MessagesSquareIcon />
			</EmptyMedia>
			<EmptyTitle>대화방을 선택하세요</EmptyTitle>
			<EmptyDescription>왼쪽 목록에서 고르거나 새 대화를 시작할 수 있습니다</EmptyDescription>
		</EmptyHeader>
	</Empty>
);

export const Route = createFileRoute('/_authenticated/chats/')({
	component: Component,
});
