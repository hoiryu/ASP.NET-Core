import type { TUserForm } from '@/features/users/schemas';
import type { IUser, TUpdateUserRequest } from '@/features/users/types';
import { formatDate } from '@/lib/date';

export const toUserForm = (user: IUser): TUserForm => ({
	name: user.name,
	email: user.email,
	dateOfBirth: formatDate(user.dateOfBirth),
	gender: user.gender,
	address: user.address ?? '',
	receiveNewsLetters: user.receiveNewsLetters,
});

/** 바뀐 필드만 담는다 (BE 는 보내지 않은 필드를 그대로 둔다) */
export const toUpdateRequest = (
	values: TUserForm,
	dirtyFields: Partial<Record<keyof TUserForm, unknown>>,
): TUpdateUserRequest =>
	Object.fromEntries(
		Object.entries(values).filter(([field]) => dirtyFields[field as keyof TUserForm]),
	);
