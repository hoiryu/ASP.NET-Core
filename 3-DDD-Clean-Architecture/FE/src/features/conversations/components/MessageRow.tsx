import { Button } from '@/components/ui/button';
import { Spinner } from '@/components/ui/spinner';
import MessageBubble from '@/features/conversations/components/MessageBubble';
import type { IOutgoingMessage } from '@/features/conversations/types';
import type { TMessageRow } from '@/features/conversations/utils';
import { formatDay, formatTime } from '@/lib/date';

interface IProps {
	row: TMessageRow;
	myId: string;
	/** 상대가 읽은 마지막 순번 */
	peerReadSequence: number;
	onResend: (message: IOutgoingMessage) => void;
}

const MessageRow = ({ row, myId, peerReadSequence, onResend }: IProps) => {
	if (row.type === 'day')
		return (
			<p className='text-muted-foreground py-3 text-center text-xs'>{formatDay(row.date)}</p>
		);

	if (row.type === 'outgoing')
		return (
			<MessageBubble
				isMine
				content={row.message.content}
				aside={
					row.message.status === 'sending' ? (
						<Spinner aria-label='보내는 중' className='size-3.5' />
					) : (
						<>
							<span className='text-destructive'>보내지 못함</span>
							<Button
								variant='link'
								size='sm'
								className='h-auto p-0 text-xs'
								onClick={() => onResend(row.message)}
							>
								다시 보내기
							</Button>
						</>
					)
				}
			/>
		);

	const { senderId, content, sequence, sentAt } = row.message;
	const isMine = senderId === myId;

	return (
		<MessageBubble
			isMine={isMine}
			content={content}
			aside={
				<>
					{isMine && sequence <= peerReadSequence && <span>읽음</span>}
					<time dateTime={sentAt}>{formatTime(sentAt)}</time>
				</>
			}
		/>
	);
};

export default MessageRow;
