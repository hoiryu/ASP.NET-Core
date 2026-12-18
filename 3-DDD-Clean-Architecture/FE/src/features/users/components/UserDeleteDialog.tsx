import {
	AlertDialog,
	AlertDialogAction,
	AlertDialogCancel,
	AlertDialogContent,
	AlertDialogDescription,
	AlertDialogFooter,
	AlertDialogHeader,
	AlertDialogTitle,
} from '@/components/ui/alert-dialog';
import { useDeleteUser } from '@/features/users/api/userMutations';
import type { IUser } from '@/features/users/types';
import { toast } from 'sonner';

interface IProps {
	user: IUser;
	onClose: () => void;
}

const UserDeleteDialog = ({ user, onClose }: IProps) => {
	const { mutate, isPending } = useDeleteUser();

	const onConfirm = () =>
		mutate(user.id, {
			onSuccess: () => toast.success(`${user.name} 님을 삭제했습니다`),
			onSettled: onClose,
		});

	return (
		<AlertDialog open onOpenChange={open => !open && onClose()}>
			<AlertDialogContent>
				<AlertDialogHeader>
					<AlertDialogTitle>{user.name} 님을 삭제할까요?</AlertDialogTitle>
					<AlertDialogDescription>
						{user.email} 계정이 삭제되며 되돌릴 수 없습니다. 주고받은 메시지는 대화방에
						남습니다.
					</AlertDialogDescription>
				</AlertDialogHeader>
				<AlertDialogFooter>
					<AlertDialogCancel disabled={isPending}>취소</AlertDialogCancel>
					<AlertDialogAction
						variant='destructive'
						disabled={isPending}
						onClick={onConfirm}
					>
						삭제
					</AlertDialogAction>
				</AlertDialogFooter>
			</AlertDialogContent>
		</AlertDialog>
	);
};

export default UserDeleteDialog;
