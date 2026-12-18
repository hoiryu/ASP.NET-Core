import { subscribeChatHub } from '@/features/conversations/api/conversationApi';
import {
	applyMessage,
	applyReceipt,
	syncAfterConnect,
} from '@/features/conversations/api/conversationCache';
import useConnectionStore from '@/features/conversations/stores/connectionStore';
import { useEffect } from 'react';

/** 로그인해 있는 동안 Hub 에 연결한다. _authenticated 레이아웃에서 한 번만 쓴다 */
const useChatHub = (myId: string) => {
	useEffect(() => {
		const { setConnected } = useConnectionStore.getState();

		const unsubscribe = subscribeChatHub(
			{
				MessageReceived: message => applyMessage(message, myId),
				ConversationRead: receipt => applyReceipt(receipt, myId),
			},
			{
				onConnected: () => {
					setConnected(true);
					syncAfterConnect();
				},
				onDisconnected: () => setConnected(false),
			},
		);

		return () => {
			unsubscribe();
			setConnected(null);
		};
	}, [myId]);
};

export default useChatHub;
