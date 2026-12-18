import type { TGender } from '@/features/users/types';

export const ROLE_ADMIN = 'Admin';

export const GENDER_LABELS: Record<TGender, string> = {
	Male: '남성',
	Female: '여성',
	Other: '기타',
};

export const GENDERS = ['Male', 'Female', 'Other'] as const satisfies readonly TGender[];

export const USER_NAME_MAX_LENGTH = 40;
export const USER_ADDRESS_MAX_LENGTH = 200;

export const USER_LIST_PAGE_SIZE = 20;
