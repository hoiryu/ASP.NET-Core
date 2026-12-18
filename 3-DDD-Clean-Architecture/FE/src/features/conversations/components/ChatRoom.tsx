import InitialAvatar from '@/components/InitialAvatar';
import { useSendMessage } from '@/features/conversations/api/conversationMutations';
import { messagesOptions } from '@/features/conversations/api/conversationQueries';
import MessageComposer from '@/features/conversations/components/MessageComposer';
import MessageList from '@/features/conversations/components/MessageList';
import { UNKNOWN_PEER_NAME } from '@/features/conversations/consts';
import useConversation from '@/features/conversations/hooks/useConversation';
import useMarkAsRead from '@/features/conversations/hooks/useMarkAsRead';
import useOutboxStore from '@/features/conversations/stores/outboxStore';
import { useSuspenseQuery } from '@tanstack/react-query';
import { useMemo, useState, type ReactNode } from 'react';

interface IProps {
	conversationId: string;
	myId: string;
	/** 머리글 왼쪽 (모바일의 뒤로 가기) */
	leading?: ReactNode;
}

/** 대화방 하나. 대화방이 바뀌면 key 로 새로 만든다 */
const ChatRoom = ({ conversationId, myId, leading }: IProps) => {
	const { data: history } = useSuspenseQuery(messagesOptions(conversationId));
	const conversation = useConversation(conversationId);
	const { mutate: send } = useSendMessage(conversationId, myId);
	const [isAtEnd, setIsAtEnd] = useState(false);

	const outbox = useOutboxStore(state => state.messages);
	const outgoing = useMemo(
		() => outbox.filter(m => m.conversationId === conversationId),
		[outbox, conversationId],
	);

	useMarkAsRead({ conversation, conversationId, messages: history.messages, myId, isAtEnd });

	const isPeerGone = conversation?.peer === null;

	return (
		<section className='flex size-full min-w-0 flex-col'>
			<header className='flex h-14 shrink-0 items-center gap-3 border-b px-4'>
				{leading}
				{conversation && (
					<>
						<InitialAvatar name={conversation.peer?.name} />
						<h2 className='truncate font-medium'>
							{conversation.peer?.name ?? UNKNOWN_PEER_NAME}
						</h2>
					</>
				)}
			</header>

			<MessageList
				conversationId={conversationId}
				history={history}
				outgoing={outgoing}
				myId={myId}
				peerReadSequence={conversation?.peer?.lastReadSequence ?? 0}
				onResend={({ content, clientMessageId }) => send({ content, clientMessageId })}
				onAtEndChange={setIsAtEnd}
			/>

			<MessageComposer
				disabledReason={isPeerGone ? '탈퇴한 사용자에게는 보낼 수 없습니다' : undefined}
				onSend={content => send({ content, clientMessageId: crypto.randomUUID() })}
			/>
		</section>
	);
};

export default ChatRoom;
