import { Dialog, DialogContent, DialogHeader, DialogTitle } from '@/components/ui/dialog';
import { useUpdateUser } from '@/features/users/api/userMutations';
import UserForm from '@/features/users/components/UserForm';
import type { IUser } from '@/features/users/types';
import { toast } from 'sonner';

interface IProps {
	user: IUser;
	onClose: () => void;
}

const UserEditDialog = ({ user, onClose }: IProps) => {
	const { mutateAsync } = useUpdateUser();

	return (
		<Dialog open onOpenChange={open => !open && onClose()}>
			<DialogContent>
				<DialogHeader>
					<DialogTitle>사용자 수정</DialogTitle>
				</DialogHeader>
				<UserForm
					user={user}
					canEditEmail
					onSubmit={async data => {
						await mutateAsync({ id: user.id, data });
						toast.success('저장했습니다');
						onClose();
					}}
				/>
			</DialogContent>
		</Dialog>
	);
};

export default UserEditDialog;
