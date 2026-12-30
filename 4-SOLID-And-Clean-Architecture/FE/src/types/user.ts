export type TGender = 'Male' | 'Female' | 'Other';

/** BE 의 UserResponseDto */
export interface IUser {
	id: string;
	name: string;
	email: string;
	dateOfBirth: string | null;
	gender: TGender | null;
	address: string | null;
	receiveNewsLetters: boolean;
	roles: string[];
}

/** null·undefined 필드는 변경하지 않는다 */
export type TUpdateMeRequest = Partial<
	Pick<IUser, 'name' | 'dateOfBirth' | 'gender' | 'address' | 'receiveNewsLetters'>
>;

export type TUpdateUserRequest = TUpdateMeRequest & Partial<Pick<IUser, 'email'>>;
