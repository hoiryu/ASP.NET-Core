import InitialAvatar from '@/components/InitialAvatar';
import { Badge } from '@/components/ui/badge';
import { UNKNOWN_PEER_NAME } from '@/features/conversations/consts';
import type { IConversation } from '@/features/conversations/types';
import { formatRecent } from '@/lib/date';
import { Link } from '@tanstack/react-router';

const ConversationListItem = ({ conversation }: { conversation: IConversation }) => {
	const { id, peer, lastMessage, lastActivityAt, unreadCount } = conversation;

	return (
		<Link
			to='/chats/$conversationId'
			params={{ conversationId: id }}
			className='hover:bg-accent focus-visible:bg-accent data-[status=active]:bg-accent flex items-center gap-3 rounded-lg p-3 focus-visible:outline-none'
		>
			<InitialAvatar name={peer?.name} />
			<div className='min-w-0 flex-1'>
				<div className='flex items-baseline justify-between gap-2'>
					<span className='truncate font-medium'>{peer?.name ?? UNKNOWN_PEER_NAME}</span>
					<time className='text-muted-foreground shrink-0 text-xs'>
						{formatRecent(lastActivityAt)}
					</time>
				</div>
				<div className='flex items-center justify-between gap-2'>
					<span className='text-muted-foreground truncate text-sm'>
						{lastMessage?.content ?? '아직 메시지가 없습니다'}
					</span>
					{unreadCount > 0 && (
						<Badge aria-label={`읽지 않은 메시지 ${unreadCount}개`}>
							{unreadCount > 99 ? '99+' : unreadCount}
						</Badge>
					)}
				</div>
			</div>
		</Link>
	);
};

export default ConversationListItem;
