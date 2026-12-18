import { Button } from '@/components/ui/button';
import { Textarea } from '@/components/ui/textarea';
import { MESSAGE_MAX_LENGTH } from '@/features/conversations/consts';
import { SendHorizontalIcon } from 'lucide-react';
import { useState, type FormEvent, type KeyboardEvent } from 'react';

interface IProps {
	/** 있으면 입력을 막고 이유를 보여준다 */
	disabledReason?: string;
	onSend: (content: string) => void;
}

const MessageComposer = ({ disabledReason, onSend }: IProps) => {
	const [content, setContent] = useState('');
	const trimmed = content.trim();

	const send = () => {
		if (!trimmed) return;
		onSend(trimmed);
		setContent('');
	};

	const onSubmit = (e: FormEvent) => {
		e.preventDefault();
		send();
	};

	const onKeyDown = (e: KeyboardEvent) => {
		// 한글 조합 중의 Enter 는 글자를 확정하는 키라서 보내면 마지막 글자가 중복된다
		if (e.key !== 'Enter' || e.shiftKey || e.nativeEvent.isComposing) return;

		e.preventDefault();
		send();
	};

	return (
		<form onSubmit={onSubmit} className='flex items-end gap-2 border-t p-3'>
			<Textarea
				aria-label='메시지 입력'
				placeholder={disabledReason ?? '메시지를 입력하세요 (Shift+Enter 로 줄바꿈)'}
				disabled={!!disabledReason}
				maxLength={MESSAGE_MAX_LENGTH}
				rows={1}
				className='max-h-40 min-h-9 resize-none'
				value={content}
				onChange={e => setContent(e.target.value)}
				onKeyDown={onKeyDown}
			/>
			<Button type='submit' size='icon-lg' aria-label='보내기' disabled={!trimmed}>
				<SendHorizontalIcon />
			</Button>
		</form>
	);
};

export default MessageComposer;
