export type TGender = 'Male' | 'Female' | 'Other';

export interface IUser {
	id: string;
	name: string;
	email: string;
	dateOfBirth: string | null;
	gender: TGender | null;
	address: string | null;
	receiveNewsLetters: boolean;
	age: number | null;
	roles: string[];
}

/** 다른 사용자에게 공개되는 정보 */
export type IUserSummary = Pick<IUser, 'id' | 'name'>;

/** null·undefined 필드는 변경하지 않는다 */
export type TUpdateMeRequest = Partial<
	Pick<IUser, 'name' | 'dateOfBirth' | 'gender' | 'address' | 'receiveNewsLetters'>
>;

export type TUpdateUserRequest = TUpdateMeRequest & Partial<Pick<IUser, 'email'>>;
