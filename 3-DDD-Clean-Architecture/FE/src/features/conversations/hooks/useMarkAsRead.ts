import { useMarkRead } from '@/features/conversations/api/conversationMutations';
import type { IConversation, IMessage } from '@/features/conversations/types';
import useWindowActive from '@/hooks/useWindowActive';
import { useEffect } from 'react';

interface IParams {
	conversation: IConversation | undefined;
	conversationId: string;
	messages: IMessage[];
	myId: string;
	/** 마지막 메시지가 화면에 보이는지 */
	isAtEnd: boolean;
}

/** 창이 활성 상태이고 마지막 메시지를 보고 있을 때만 읽음을 보낸다 */
const useMarkAsRead = ({ conversation, conversationId, messages, myId, isAtEnd }: IParams) => {
	const isWindowActive = useWindowActive();
	const { mutate } = useMarkRead(conversationId, myId);

	const lastPeerSequence = messages.findLast(m => m.senderId !== myId)?.sequence ?? 0;
	const isUnread = !!conversation && lastPeerSequence > conversation.lastReadSequence;
	const shouldMark = isUnread && isWindowActive && isAtEnd;

	useEffect(() => {
		if (shouldMark) mutate(lastPeerSequence);
	}, [shouldMark, lastPeerSequence, mutate]);
};

export default useMarkAsRead;
