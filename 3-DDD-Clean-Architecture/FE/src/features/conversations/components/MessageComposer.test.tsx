import MessageComposer from '@/features/conversations/components/MessageComposer';
import { fireEvent, render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { expect, it, vi } from 'vitest';

const setup = () => {
	const onSend = vi.fn();
	render(<MessageComposer onSend={onSend} />);
	return { onSend, input: screen.getByLabelText('메시지 입력') };
};

it('Enter 로 앞뒤 공백을 뺀 내용을 보내고 입력란을 비운다', async () => {
	const { onSend, input } = setup();
	await userEvent.type(input, '  안녕{Enter}');
	expect(onSend).toHaveBeenCalledExactlyOnceWith('안녕');
	expect(input).toHaveValue('');
});

it('Shift+Enter 는 줄바꿈이고, 빈 내용은 보내지 않는다', async () => {
	const { onSend, input } = setup();
	await userEvent.type(input, '{Enter}a{Shift>}{Enter}{/Shift}b');
	expect(onSend).not.toHaveBeenCalled();
	expect(input).toHaveValue('a\nb');
});

it('한글 조합 중의 Enter 로는 보내지 않는다', () => {
	const { onSend, input } = setup();
	fireEvent.change(input, { target: { value: '안녕' } });
	fireEvent.keyDown(input, { key: 'Enter', isComposing: true });
	expect(onSend).not.toHaveBeenCalled();
});
