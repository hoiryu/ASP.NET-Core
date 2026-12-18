import { buttonVariants } from '@/components/ui/button';
import {
	Empty,
	EmptyContent,
	EmptyDescription,
	EmptyHeader,
	EmptyTitle,
} from '@/components/ui/empty';
import { Link } from '@tanstack/react-router';

const NotFound = () => (
	<Empty>
		<EmptyHeader>
			<EmptyTitle>찾을 수 없습니다</EmptyTitle>
			<EmptyDescription>주소가 잘못되었거나 볼 수 없는 화면입니다</EmptyDescription>
		</EmptyHeader>
		<EmptyContent>
			<Link to='/chats' className={buttonVariants()}>
				대화 목록으로
			</Link>
		</EmptyContent>
	</Empty>
);

export default NotFound;
