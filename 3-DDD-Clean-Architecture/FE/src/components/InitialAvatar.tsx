import { Avatar, AvatarFallback } from '@/components/ui/avatar';

/** 프로필 사진이 없으므로 이름 첫 글자를 보여준다. 탈퇴한 사용자면 name 이 없다 */
const InitialAvatar = ({ name }: { name?: string }) => (
	<Avatar aria-hidden>
		<AvatarFallback>{name ? [...name][0] : '?'}</AvatarFallback>
	</Avatar>
);

export default InitialAvatar;
