import { deleteUser, patchMe, patchUser } from '@/features/users/api/userApi';
import { meOptions } from '@/features/users/api/userQueries';
import type { TUpdateMeRequest, TUpdateUserRequest } from '@/features/users/types';
import queryClient from '@/lib/queryClient';
import { useMutation } from '@tanstack/react-query';

export const useUpdateMe = () =>
	useMutation({
		mutationFn: (data: TUpdateMeRequest) => patchMe(data),
		onSuccess: me => queryClient.setQueryData(meOptions().queryKey, me),
		meta: { silent: true },
	});

// 본인을 바꿨을 수도 있으므로 me 를 포함한 users 전체를 다시 조회한다
const invalidateUsers = () => queryClient.invalidateQueries({ queryKey: ['users'] });

export const useUpdateUser = () =>
	useMutation({
		mutationFn: ({ id, data }: { id: string; data: TUpdateUserRequest }) => patchUser(id, data),
		onSuccess: invalidateUsers,
		meta: { silent: true },
	});

export const useDeleteUser = () =>
	useMutation({ mutationFn: deleteUser, onSuccess: invalidateUsers });
