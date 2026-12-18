import type { IOutgoingMessage } from '@/features/conversations/types';
import { create } from 'zustand';

interface IOutboxStore {
	/** 보낸 순서대로. 서버가 저장한 메시지를 받으면 지운다 */
	messages: IOutgoingMessage[];
	/** 새 메시지를 추가하거나 실패한 메시지를 다시 "보내는 중"으로 바꾼다 */
	markSending: (message: Omit<IOutgoingMessage, 'status'>) => void;
	markFailed: (clientMessageId: string) => void;
	remove: (clientMessageIds: string[]) => void;
	clear: () => void;
}

const useOutboxStore = create<IOutboxStore>()(set => ({
	messages: [],
	markSending: message =>
		set(({ messages }) => {
			const sending: IOutgoingMessage = { ...message, status: 'sending' };
			const isResend = messages.some(m => m.clientMessageId === message.clientMessageId);

			return {
				messages: isResend
					? messages.map(m =>
							m.clientMessageId === message.clientMessageId ? sending : m,
						)
					: [...messages, sending],
			};
		}),
	markFailed: clientMessageId =>
		set(({ messages }) => ({
			messages: messages.map(m =>
				m.clientMessageId === clientMessageId ? { ...m, status: 'failed' } : m,
			),
		})),
	remove: clientMessageIds =>
		set(state => {
			const messages = state.messages.filter(
				m => !clientMessageIds.includes(m.clientMessageId),
			);
			return messages.length === state.messages.length ? state : { messages };
		}),
	clear: () => set({ messages: [] }),
}));

export default useOutboxStore;
