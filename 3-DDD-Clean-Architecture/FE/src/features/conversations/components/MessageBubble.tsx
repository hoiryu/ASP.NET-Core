import { cn } from 'cn';
import type { ReactNode } from 'react';

interface IProps {
	isMine: boolean;
	content: string;
	/** 말풍선 옆: 시각, 읽음, 전송 상태 */
	aside: ReactNode;
}

const MessageBubble = ({ isMine, content, aside }: IProps) => (
	<div className={cn('flex items-end gap-2', { 'flex-row-reverse': isMine })}>
		<p
			className={cn('max-w-[75%] rounded-2xl px-3.5 py-2 wrap-anywhere whitespace-pre-wrap', {
				'bg-primary text-primary-foreground rounded-br-sm': isMine,
				'bg-muted rounded-bl-sm': !isMine,
			})}
		>
			{content}
		</p>
		<div
			className={cn('text-muted-foreground flex shrink-0 flex-col text-xs', {
				'items-end': isMine,
			})}
		>
			{aside}
		</div>
	</div>
);

export default MessageBubble;
