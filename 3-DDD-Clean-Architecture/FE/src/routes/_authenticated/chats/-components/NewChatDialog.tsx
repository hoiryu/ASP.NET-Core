import { Button } from '@/components/ui/button';
import {
	Dialog,
	DialogContent,
	DialogHeader,
	DialogTitle,
	DialogTrigger,
} from '@/components/ui/dialog';
import { useStartConversation } from '@/features/conversations/api/conversationMutations';
import UserSearch from '@/features/users/components/UserSearch';
import { useNavigate } from '@tanstack/react-router';
import { SquarePenIcon } from 'lucide-react';
import { useState } from 'react';

/** 사용자를 찾아 대화를 시작한다. 이미 대화방이 있으면 그 방이 열린다 */
const NewChatDialog = () => {
	const [isOpen, setIsOpen] = useState(false);
	const navigate = useNavigate();
	const { mutate, isPending } = useStartConversation();

	const onSelect = ({ id }: { id: string }) =>
		mutate(id, {
			onSuccess: conversation => {
				setIsOpen(false);
				void navigate({
					to: '/chats/$conversationId',
					params: { conversationId: conversation.id },
				});
			},
		});

	return (
		<Dialog open={isOpen} onOpenChange={setIsOpen}>
			<DialogTrigger render={<Button variant='ghost' size='icon' aria-label='새 대화' />}>
				<SquarePenIcon />
			</DialogTrigger>
			<DialogContent>
				<DialogHeader>
					<DialogTitle>새 대화</DialogTitle>
				</DialogHeader>
				<UserSearch disabled={isPending} onSelect={onSelect} />
			</DialogContent>
		</Dialog>
	);
};

export default NewChatDialog;
