import { useUpdateMe } from '@/features/users/api/userMutations';
import { useMe } from '@/features/users/api/userQueries';
import UserForm from '@/features/users/components/UserForm';
import { createFileRoute } from '@tanstack/react-router';
import { toast } from 'sonner';

const Component = () => {
	const me = useMe();
	const { mutateAsync } = useUpdateMe();

	return (
		<div className='h-full overflow-y-auto p-4 md:p-8'>
			<div className='mx-auto flex max-w-md flex-col gap-6'>
				<h1 className='text-xl font-semibold'>내 프로필</h1>
				<UserForm
					user={me}
					onSubmit={async data => {
						await mutateAsync(data);
						toast.success('저장했습니다');
					}}
				/>
			</div>
		</div>
	);
};

export const Route = createFileRoute('/_authenticated/profile')({
	component: Component,
});
