import { Button } from '@/components/ui/button';
import { Spinner } from '@/components/ui/spinner';
import { useLoadOlderMessages } from '@/features/conversations/api/conversationMutations';
import MessageRow from '@/features/conversations/components/MessageRow';
import type { IMessageHistory, IOutgoingMessage } from '@/features/conversations/types';
import { toMessageRows } from '@/features/conversations/utils';
import { useVirtualizer } from '@tanstack/react-virtual';
import { ArrowDownIcon } from 'lucide-react';
import { useEffect, useLayoutEffect, useMemo, useRef, useState } from 'react';

interface IProps {
	conversationId: string;
	history: IMessageHistory;
	outgoing: IOutgoingMessage[];
	myId: string;
	peerReadSequence: number;
	onResend: (message: IOutgoingMessage) => void;
	onAtEndChange: (isAtEnd: boolean) => void;
}

/** 위쪽 끝에서 이만큼 남으면 이전 메시지를 미리 받는다 */
const LOAD_OLDER_THRESHOLD = 10;

const MessageList = ({
	conversationId,
	history,
	outgoing,
	myId,
	peerReadSequence,
	onResend,
	onAtEndChange,
}: IProps) => {
	'use no memo'; // useVirtualizer 는 같은 인스턴스를 돌려주므로 React Compiler 의 memo 를 끈다

	const scrollRef = useRef<HTMLDivElement>(null);
	const [isReady, setIsReady] = useState(false);
	const { mutate: loadOlder, isPending, isError } = useLoadOlderMessages(conversationId);

	const rows = useMemo(
		() => toMessageRows(history.messages, outgoing),
		[history.messages, outgoing],
	);

	// 위의 'use no memo' 로 대응했다
	// oxlint-disable-next-line react/incompatible-library
	const virtualizer = useVirtualizer({
		count: rows.length,
		getScrollElement: () => scrollRef.current,
		getItemKey: index => rows[index].key,
		estimateSize: () => 48,
		overscan: 10,
		gap: 6,
		paddingStart: 16,
		paddingEnd: 16,
		// 위에 이전 메시지가 붙어도 보던 위치를 유지하고, 맨 아래에 있으면 새 메시지를 따라간다
		anchorTo: 'end',
		followOnAppend: true,
		scrollEndThreshold: 40,
	});
	const items = virtualizer.getVirtualItems();
	const isAtEnd = virtualizer.isAtEnd();

	useLayoutEffect(() => {
		virtualizer.scrollToEnd({ onSettled: () => setIsReady(true) });
	}, [virtualizer]);

	// 이전 메시지를 보던 중이라도 내가 보내면 맨 아래로 간다
	const lastSentId = outgoing.at(-1)?.clientMessageId;
	useEffect(() => {
		if (lastSentId) virtualizer.scrollToEnd();
	}, [virtualizer, lastSentId]);

	useEffect(() => onAtEndChange(isAtEnd), [onAtEndChange, isAtEnd]);

	const isNearStart = (items[0]?.index ?? Infinity) < LOAD_OLDER_THRESHOLD;
	const shouldLoadOlder = isReady && history.hasOlder && isNearStart && !isPending && !isError;
	useEffect(() => {
		if (shouldLoadOlder) loadOlder();
	}, [shouldLoadOlder, loadOlder]);

	return (
		<div className='relative min-h-0 flex-1'>
			<div
				ref={scrollRef}
				role='log'
				aria-label='메시지'
				className='flex size-full flex-col overflow-y-auto overscroll-contain px-4'
			>
				{/* 메시지가 적으면 아래쪽에 붙인다 */}
				<div
					className='relative mt-auto w-full shrink-0'
					style={{ height: virtualizer.getTotalSize() }}
				>
					{items.map(item => (
						<div
							key={item.key}
							ref={virtualizer.measureElement}
							data-index={item.index}
							className='absolute top-0 left-0 w-full'
							style={{ transform: `translateY(${item.start}px)` }}
						>
							<MessageRow
								row={rows[item.index]}
								myId={myId}
								peerReadSequence={peerReadSequence}
								onResend={onResend}
							/>
						</div>
					))}
				</div>
			</div>

			{(isPending || isError) && (
				<div className='absolute inset-x-0 top-2 flex justify-center'>
					{isPending ? (
						<Spinner aria-label='이전 메시지 불러오는 중' />
					) : (
						<Button size='sm' variant='secondary' onClick={() => loadOlder()}>
							이전 메시지 다시 불러오기
						</Button>
					)}
				</div>
			)}
			{!isAtEnd && (
				<Button
					size='icon'
					variant='secondary'
					aria-label='맨 아래로'
					className='absolute right-4 bottom-4 rounded-full shadow-md'
					onClick={() => virtualizer.scrollToEnd({ behavior: 'smooth' })}
				>
					<ArrowDownIcon />
				</Button>
			)}
		</div>
	);
};

export default MessageList;
